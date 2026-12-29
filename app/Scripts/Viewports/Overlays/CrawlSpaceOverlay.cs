using Godot;
using OpenScct.Editor.Core.Gameplay;
using OpenScct.Editor.Core.Model;

namespace OpenScctEditor.Viewports.Overlays;

/// <summary>Crawlspaces: the box a spy can crawl through, an arrow out of each end, and its size on the selected one.</summary>
public sealed class CrawlSpaceOverlay : IViewOverlay
{
    public static readonly Color Colour = new(0.35f, 0.85f, 0.75f);
    public static readonly Color TooSmall = new(1f, 0.35f, 0.3f);

    public string Id => "crawlspaces";

    public string Title => "Crawlspaces";

    public bool OnByDefault => true;

    public void Collect(OverlayContext c, OverlayBatch batch)
    {
        foreach (Actor a in c.Project.Actors.Where(a => CrawlSpaceDesign.Is(a) && c.IsVisible(a.Editor)))
        {
            CrawlSpaceDesign s = CrawlSpaceDesign.Read(a);
            bool selected = c.IsSelected(ObjectRef.Actor(a.Id));
            bool fits = s.Length >= CrawlSpaceDesign.MinLength && s.Width >= s.BodyWidth && s.Height >= CrawlSpaceDesign.UsableHeight;
            Color colour = fits ? Colour : TooSmall;
            float width = selected ? 2.5f : 1.5f;
            IReadOnlyList<Vec3> p = s.Corners();
            batch.Polyline([.. p.Take(4)], colour, width, closed: true);
            batch.Polyline([.. p.Skip(4)], colour, width, closed: true);
            for (int i = 0; i < 4; i++)
            {
                batch.Line(p[i], p[i + 4], colour, width);
            }

            Vec3 up = Vec3.UnitZ * Math.Min(CrawlSpaceDesign.BodyHalfHeight, s.Height / 2);
            foreach (int side in new[] { -1, 1 })
            {
                Vec3 mouth = s.At(side * s.Length / 2) + up;
                batch.Arrow(mouth - s.Axis * (side * 24), mouth + s.Axis * (side * 40), colour, 2);
            }

            batch.Label(s.Floor + Vec3.UnitZ * s.Height, $"{a.Id} {s.Length:0} x {s.Width:0} x {s.Height:0}", colour, selected);
        }
    }
}
