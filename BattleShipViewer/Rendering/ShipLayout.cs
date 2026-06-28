using BattleShipViewer.Models;

namespace BattleShipViewer.Rendering;

public sealed class ShipLayout
{
    public int MinX { get; init; }
    public int MinZ { get; init; }
    public int WidthCells { get; init; }
    public int HeightCells { get; init; }
    public float CellSize { get; init; }
    public float OriginX { get; init; }
    public float OriginY { get; init; }

    public float PixelWidth => WidthCells * CellSize;
    public float PixelHeight => HeightCells * CellSize;

    public static ShipLayout FitToWindow(
        IReadOnlyList<RenderablePart> parts,
        float viewWidth,
        float viewHeight,
        float hudHeight,
        float paddingCells = 1f)
    {
        (int minX, int minZ, int widthCells, int heightCells) = ShipGridBuilder.GetBounds(parts);

        float availW = Math.Max(1f, viewWidth);
        float availH = Math.Max(1f, viewHeight - hudHeight);
        float paddedW = widthCells + paddingCells * 2f;
        float paddedH = heightCells + paddingCells * 2f;

        float cellSize = Math.Min(availW / paddedW, availH / paddedH);
        float shipPixelW = widthCells * cellSize;
        float shipPixelH = heightCells * cellSize;

        return new ShipLayout
        {
            MinX = minX,
            MinZ = minZ,
            WidthCells = widthCells,
            HeightCells = heightCells,
            CellSize = cellSize,
            OriginX = (availW - shipPixelW) / 2f,
            OriginY = hudHeight + (availH - shipPixelH) / 2f,
        };
    }

    public float PartLeft(RenderablePart part) => OriginX + (part.X - MinX) * CellSize;

    public float PartTop(RenderablePart part) => OriginY + (part.Z - MinZ) * CellSize;
}
