namespace BattleShipViewer.Models;

public sealed class ShipShapeTemplate
{
    public string ShapeOrDef { get; set; } = "";
    public string? Stuff { get; set; }
    public int Width { get; set; } = 1;
    public int Height { get; set; } = 1;
}

public sealed class ShipPartPlacement
{
    public string ShapeOrDef { get; set; } = "";
    public string? Stuff { get; set; }
    public int X { get; set; }
    public int Z { get; set; }
    public int Rotation { get; set; }
    public int Width { get; set; } = 1;
    public int Height { get; set; } = 1;
}

public sealed class ShipDocument
{
    public string DefName { get; set; } = "";
    public string Label { get; set; } = "";
    public string SourceFile { get; set; } = "";
    public int OffsetX { get; set; }
    public int OffsetZ { get; set; }
    public int SizeX { get; set; }
    public int SizeZ { get; set; }
    public int CombatPoints { get; set; }
    public ShipPartPlacement? Core { get; set; }
    public List<ShipPartPlacement> Parts { get; set; } = [];
}

public readonly struct GridCell(int x, int z, string defName, bool isCore)
{
    public int X { get; } = x;
    public int Z { get; } = z;
    public string DefName { get; } = defName;
    public bool IsCore { get; } = isCore;
}
