using OpenScct.Core;
using OpenScct.Editor.Core.Analysis;
using OpenScct.Editor.Core.Gameplay;
using OpenScct.Editor.Core.Model;
using OpenScct.Editor.Core.Services;
using OpenScct.Physics.Collision;

namespace OpenScct.Editor.Core.Validation.Rules;

/// <summary>
/// Crawlspaces (<c>Svm.CrawlSpace</c>, OpenSCCT <c>docs/CRAWLSPACES.md</c>): spaces too small for the crawling body,
/// geometry in its way, ends no crouched spy can get in or out by, and spaces a crouched spy walks through anyway. The
/// deep check traces the compiled world (baked maps, static meshes). Without it a brush map's own CSG answers.
/// </summary>
internal sealed class CrawlSpaceRules : MapRule
{
    public const string Size = "crawl.size";
    public const string Blocked = "crawl.blocked";
    public const string FloorCode = "crawl.floor";
    public const string Mouth = "crawl.mouth";
    public const string Unreachable = "crawl.unreachable";
    public const string Needless = "crawl.needless";
    public const string OriginalGame = "crawl.original";

    /// <summary>How far apart the body is tried along the space.</summary>
    private const double Step = 16;

    /// <summary>How far the body floats above the floor.</summary>
    private const double Lift = 2.4;

    private const ETraceFlags WallFlags = ETraceFlags.TRACE_Level | ETraceFlags.TRACE_LevelGeometry;

    public override IReadOnlyList<RuleInfo> Rules { get; } =
    [
        new(Size, Severity.Error, "A crawlspace too short, too narrow or too low for the crawling body"),
        new(Blocked, Severity.Error, "A crawlspace with something solid in the crawling body's way"),
        new(FloorCode, Severity.Warning, "A crawlspace whose floor is not at the actor (the actor stands on the space's floor)"),
        new(Mouth, Severity.Warning, "An end of a crawlspace a crouched spy cannot get in or out by, and that no other crawlspace carries on from"),
        new(Unreachable, Severity.Error, "A crawlspace none of whose ends a spy can get in by"),
        new(Needless, Severity.Info, "A crawlspace a crouched spy walks through: it does nothing there"),
        new(OriginalGame, Severity.Warning, "Crawlspaces in a map for the original game, which has no crawl and is exported without them"),
    ];

    public override void Run(CheckContext c)
    {
        var spaces = c.Project.Actors.Where(CrawlSpaceDesign.Is).Select(a => (Actor: a, Space: CrawlSpaceDesign.Read(a))).ToList();
        if (spaces.Count == 0)
        {
            return;
        }

        if (c.Original)
        {
            c.Report(Severity.Warning, OriginalGame,
                $"{spaces.Count} crawlspaces: spies cannot crawl in the original game, so they are left out of its export. The low openings stay, "
                + "and nobody gets through them there", spaces[0].Actor.Location, spaces.Take(50).Select(s => ObjectRef.Actor(s.Actor.Id)).ToArray());
        }

        var sound = spaces.Where(s => CheckSize(c, s.Actor, s.Space)).ToList();
        World? world = World.Of(c);
        if (world is null)
        {
            return;
        }

        var open = new Dictionary<Actor, bool>();
        foreach ((Actor a, CrawlSpaceDesign s) in sound)
        {
            CheckInside(c, world, a, s);
            bool[] ends = new[] { -1, 1 }.Select(side => Opens(c, world, s, side)).ToArray();
            open[a] = ends[0] || ends[1];
            for (int i = 0; i < 2; i++)
            {
                double end = (i == 0 ? -1 : 1) * s.Length / 2;
                Vec3 at = s.At(end);
                if (!ends[i] && !sound.Any(o => o.Actor != a && Touch(o.Space, at, s, c.Design.MaxStepHeight)))
                {
                    c.Report(Severity.Warning, Mouth, $"{a.Id}: no crouched spy can stand outside its {(i == 0 ? "back" : "front")} end and reach in. "
                        + "Put the end level with the wall the opening is in, with floor and 100 units of height outside", at, ObjectRef.Actor(a.Id));
                }
            }
        }

        // Pieces that touch are one way: it is reachable by any open end of any of them.
        bool grew = true;
        while (grew)
        {
            grew = false;
            foreach ((Actor a, CrawlSpaceDesign s) in sound.Where(s => !open[s.Actor]))
            {
                if (sound.Any(o => open[o.Actor] && Joined(o.Space, s, c.Design.MaxStepHeight)))
                {
                    open[a] = true;
                    grew = true;
                }
            }
        }

        foreach ((Actor a, _) in sound.Where(s => !open[s.Actor]))
        {
            c.Report(Severity.Error, Unreachable, $"{a.Id}: a spy cannot get in by any end", a.Location, ObjectRef.Actor(a.Id));
        }
    }

    private static bool CheckSize(CheckContext c, Actor a, CrawlSpaceDesign s)
    {
        string? problem =
            s.Length < CrawlSpaceDesign.MinLength ? $"it is {s.Length:0.#} long, and the shortest is {CrawlSpaceDesign.MinLength:0}"
            : s.Width < s.BodyWidth ? $"it is {s.Width:0.#} wide, and the body needs {s.BodyWidth:0} at this yaw"
            : s.Height < CrawlSpaceDesign.UsableHeight ? $"it is {s.Height:0.#} high, and the crawling body needs {CrawlSpaceDesign.UsableHeight:0}"
            : null;
        if (problem is not null)
        {
            c.Report(Severity.Error, Size, $"{a.Id}: {problem}", a.Location, ObjectRef.Actor(a.Id));
        }

        return problem is null;
    }

    private static void CheckInside(CheckContext c, World world, Actor a, CrawlSpaceDesign s)
    {
        int n = Math.Max(1, (int)Math.Ceiling(s.Length / Step));
        bool crouchable = true, floor = true;
        for (int i = 0; i <= n; i++)
        {
            Vec3 at = s.At(s.Length * ((double)i / n - 0.5));
            if (world.Floor(at + Vec3.UnitZ * CrawlSpaceDesign.BodyHalfHeight, CrawlSpaceDesign.BodyHalfHeight + c.Design.MaxStepHeight) is not { } z
                || Math.Abs(z - at.Z) > c.Design.MaxStepHeight)
            {
                if (floor)
                {
                    c.Report(Severity.Warning, FloorCode, $"{a.Id}: there is no floor at the actor's height here", at, ObjectRef.Actor(a.Id));
                }

                floor = false;
                z = at.Z;
            }

            Vec3 feet = at with { Z = z };
            if (world.Solid(feet, CrawlSpaceDesign.BodyHalfHeight))
            {
                c.Report(Severity.Error, Blocked, $"{a.Id}: something solid is in the crawling body's way "
                    + $"(it is {2 * CrawlSpaceDesign.BodyRadius:0} wide and {2 * CrawlSpaceDesign.BodyHalfHeight:0} high)", at, ObjectRef.Actor(a.Id));
                return;
            }

            crouchable &= !world.Solid(feet, c.Design.SpyCrouchHeight / 2);
        }

        if (crouchable && floor)
        {
            c.Report(Severity.Info, Needless, $"{a.Id}: a crouched spy fits all the way through, so nobody crawls here", a.Location, ObjectRef.Actor(a.Id));
        }
    }

    /// <summary>A crouched spy can stand outside an end, near enough to reach in.</summary>
    private static bool Opens(CheckContext c, World world, CrawlSpaceDesign s, int side)
    {
        foreach (double out_ in new[] { 36.0, 42.0, 48.0 })
        {
            Vec3 at = s.At(side * (s.Length / 2 + out_));
            if (world.Floor(at + Vec3.UnitZ * CrawlSpaceDesign.BodyHalfHeight, CrawlSpaceDesign.BodyHalfHeight + c.Design.MaxStepHeight) is not { } z
                || Math.Abs(z - at.Z) > c.Design.MaxStepHeight)
            {
                continue;
            }

            if (!world.Solid(at with { Z = z }, c.Design.SpyCrouchHeight / 2))
            {
                return true;
            }
        }

        return false;
    }

    private static bool Joined(CrawlSpaceDesign a, CrawlSpaceDesign b, double step) =>
        Touch(a, b.At(-b.Length / 2), b, step) || Touch(a, b.At(b.Length / 2), b, step)
        || Touch(b, a.At(-a.Length / 2), a, step) || Touch(b, a.At(a.Length / 2), a, step);

    /// <summary>The end at <paramref name="at"/> of <paramref name="of"/> lies in or on <paramref name="other"/>.</summary>
    private static bool Touch(CrawlSpaceDesign other, Vec3 at, CrawlSpaceDesign of, double step) =>
        (other with { Length = other.Length + 2, Width = other.Width + 2 }).Contains(at, step)
        || other.Contains(at + of.Axis, step) || other.Contains(at - of.Axis, step);

    /// <summary>What is solid: the compiled world, else the brushes.</summary>
    private sealed class World(AnalysisMap? map, CheckContext c)
    {
        /// <summary>Where two rooms' brushes meet, the shared face itself reads as solid, so points are tried beside it.</summary>
        private static readonly Vec3 s_nudge = new(0.07, 0.05, 0);

        public static World? Of(CheckContext c) => c.Options.Compiled is { } map ? new World(map, c)
            : c.Project.Baked is null && c.Project.Brushes.Count > 0 ? new World(null, c) : null;

        /// <summary>The floor's height below <paramref name="from"/>, or null with none within <paramref name="down"/>.</summary>
        public double? Floor(Vec3 from, double down)
        {
            if (map is null)
            {
                Vec3 at = from + s_nudge;
                return c.Solid.IsSolid(at) ? null : at.Z - c.Solid.DropToFloor(at, down);
            }

            lock (map.Gate)
            {
                return map.Collision.LineCheck(out FCheckResult hit, null, AnalysisMap.F(from - Vec3.UnitZ * down), AnalysisMap.F(from), default, WallFlags)
                    ? hit.Location.Z : null;
            }
        }

        /// <summary>A body with its feet at <paramref name="feet"/> is in something.</summary>
        public bool Solid(Vec3 feet, double halfHeight)
        {
            Vec3 middle = feet + Vec3.UnitZ * (halfHeight + Lift);
            const double R = CrawlSpaceDesign.BodyRadius;
            if (map is not null)
            {
                lock (map.Gate)
                {
                    return map.Collision.LineCheck(out _, null, AnalysisMap.F(middle), AnalysisMap.F(middle - Vec3.UnitZ * 0.5),
                        new FVector((float)R, (float)R, (float)halfHeight), WallFlags);
                }
            }

            for (int x = -2; x <= 2; x++)
            {
                for (int y = -2; y <= 2; y++)
                {
                    for (int z = -2; z <= 2; z++)
                    {
                        Vec3 p = middle + new Vec3(x * (R - 0.1) / 2, y * (R - 0.1) / 2, z * (halfHeight - 0.1) / 2);
                        if (c.Solid.IsSolid(p + s_nudge) && c.Solid.IsSolid(p - s_nudge))
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }
    }
}
