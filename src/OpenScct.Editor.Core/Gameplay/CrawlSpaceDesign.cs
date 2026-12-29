using OpenScct.Content.Json;
using OpenScct.Editor.Core.Services;
using OpenScct.Editor.Core.Model;

namespace OpenScct.Editor.Core.Gameplay;

/// <summary>
/// OpenSCCT's crawlspace actor (<c>Svm.CrawlSpace</c>, OpenSCCT <c>docs/CRAWLSPACES.md</c>) on editor actors: the middle
/// of a low space's floor, running along the actor's yaw, that spies can crawl through. The numbers are the game's. They
/// stand here so the editor also builds against an OpenSCCT that does not have the class yet.
/// </summary>
/// <param name="Axis">The flat unit vector the space runs along.</param>
public sealed record CrawlSpaceDesign(Vec3 Floor, Vec3 Axis, double Length, double Width, double Height)
{
    public const string ClassName = "Svm.CrawlSpace";

    public const double DefaultLength = 256, DefaultWidth = 128, DefaultHeight = 80;

    /// <summary>The crawling body: a box that never turns.</summary>
    public const double BodyRadius = 35, BodyHalfHeight = 38;

    /// <summary>The game ignores a space smaller than this.</summary>
    public const double MinLength = 32, MinWidth = 70, MinHeight = 76;

    /// <summary>The lowest space the body gets through: it floats a little above the floor.</summary>
    public const double UsableHeight = 80;

    /// <summary>How far ahead a crouched spy finds the space.</summary>
    public const double Reach = 50;

    public static bool Is(Actor a) => string.Equals(a.Class, ClassName, StringComparison.OrdinalIgnoreCase);

    public static CrawlSpaceDesign Read(Actor a)
    {
        ArgumentNullException.ThrowIfNull(a);
        double yaw = a.Rotation.Yaw * Math.PI / 32768;
        return new CrawlSpaceDesign(a.Location, new Vec3(Math.Cos(yaw), Math.Sin(yaw), 0), a.Props.GetFloat("Length", (float)DefaultLength),
            a.Props.GetFloat("Width", (float)DefaultWidth), a.Props.GetFloat("Height", (float)DefaultHeight));
    }

    public Vec3 Side => new(-Axis.Y, Axis.X, 0);

    /// <summary>The narrowest space the body fits in at this yaw.</summary>
    public double BodyWidth => 2 * BodyRadius * (Math.Abs(Axis.X) + Math.Abs(Axis.Y)) + 2;

    /// <summary>The floor point <paramref name="along"/> uu from the middle.</summary>
    public Vec3 At(double along) => Floor + Axis * along;

    /// <summary>Feet at <paramref name="p"/> are inside, within a step of the floor.</summary>
    public bool Contains(Vec3 p, double step)
    {
        Vec3 d = p - Floor;
        return Math.Abs(Vec3.Dot(d, Axis)) <= Length / 2 && Math.Abs(Vec3.Dot(d, Side)) <= Width / 2 && d.Z >= -step && d.Z <= Height;
    }

    /// <summary>The floor's corners, then the ceiling's, in the same order round the box.</summary>
    public IReadOnlyList<Vec3> Corners()
    {
        Vec3 x = Axis * (Length / 2), y = Side * (Width / 2), up = Vec3.UnitZ * Height;
        Vec3[] floor = [Floor - x - y, Floor + x - y, Floor + x + y, Floor - x + y];
        return [.. floor, .. floor.Select(p => p + up)];
    }

    /// <summary>The class for a catalog whose OpenSCCT does not have it.</summary>
    internal static ClassInfo Class()
    {
        var defaults = new SvJsonObject();
        var props = new List<PropInfo>();
        foreach ((string name, double value) in new[] { ("Length", DefaultLength), ("Width", DefaultWidth), ("Height", DefaultHeight) })
        {
            props.Add(new PropInfo(name, "float", "CrawlSpace", true, null, null, null, 1, null, ClassName));
            defaults.Add(name, SvJsonNode.Float((float)value));
        }

        return new ClassInfo(ClassName, "Engine.Actor", true, false, props, defaults);
    }
}
