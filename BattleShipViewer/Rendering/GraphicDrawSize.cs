using BattleShipViewer.Models;

namespace BattleShipViewer.Rendering;

public static class GraphicDrawSize
{
    public static (float Width, float Height) ResolvePixels(
        RenderablePart part,
        ThingGraphicInfo graphic,
        int rotation,
        bool rotationBuiltIn,
        float cellSize)
    {
        float footprintW = part.Width * cellSize;
        float footprintH = part.Height * cellSize;

        if (ShipPartRules.UsesFootprintDrawSize(part.DefName))
        {
            return (footprintW, footprintH);
        }

        if (!rotationBuiltIn)
        {
            float drawW = graphic.DrawWidth;
            float drawH = graphic.DrawHeight;
            int rot = TextureCache.NormalizeRotation(rotation);
            if (rot is 1 or 3)
            {
                (drawW, drawH) = (drawH, drawW);
            }

            return (
                Math.Max(part.Width, drawW) * cellSize,
                Math.Max(part.Height, drawH) * cellSize);
        }

        int normalizedRot = TextureCache.NormalizeRotation(rotation);
        if (normalizedRot is 1 or 3)
        {
            return (footprintW, footprintH);
        }

        return (
            Math.Max(part.Width, graphic.DrawWidth) * cellSize,
            Math.Max(part.Height, graphic.DrawHeight) * cellSize);
    }
}
