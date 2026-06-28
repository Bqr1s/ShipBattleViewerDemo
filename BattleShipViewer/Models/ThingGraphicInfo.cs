namespace BattleShipViewer.Models;

public sealed class ThingGraphicInfo
{
    public string DefName { get; init; } = "";
    public string? TexPath { get; set; }
    public string? UiIconPath { get; set; }
    public string? GraphicClass { get; set; }
    public float DrawWidth { get; set; } = 1f;
    public float DrawHeight { get; set; } = 1f;
    public int SizeX { get; set; } = 1;
    public int SizeZ { get; set; } = 1;
}

public sealed class RenderablePart
{
    public string DefName { get; init; } = "";
    public int X { get; init; }
    public int Z { get; init; }
    public int Rotation { get; init; }
    public int Width { get; init; } = 1;
    public int Height { get; init; } = 1;
    public bool IsCore { get; init; }
}
