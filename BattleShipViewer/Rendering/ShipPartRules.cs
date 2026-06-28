namespace BattleShipViewer.Rendering;

public static class ShipPartRules
{
    private static readonly HashSet<string> HullPlatingDefs = new(StringComparer.Ordinal)
    {
        "ShipHullTile",
        "ShipHullTileMech",
        "ShipHullTileArchotech",
    };

    /// <summary>
    /// Nuclear engine drawSize includes thrust-axis overhang; render at footprint only.
    /// </summary>
    public static bool UsesFootprintDrawSize(string defName) =>
        defName.Equals("Ship_Engine_Large", StringComparison.Ordinal) ||
        defName.StartsWith("Ship_Corner_", StringComparison.Ordinal);

    /// <summary>
    /// Corner footprint is encoded in the def name (OneOne, OneTwo, OneThree), not always in ThingDef size.
    /// </summary>
    public static bool TryGetCornerSize(string defName, out int sizeX, out int sizeZ)
    {
        if (!defName.StartsWith("Ship_Corner_", StringComparison.Ordinal))
        {
            sizeX = 0;
            sizeZ = 0;
            return false;
        }

        if (defName.Contains("OneThree", StringComparison.Ordinal))
        {
            sizeX = 1;
            sizeZ = 3;
            return true;
        }

        if (defName.Contains("OneTwo", StringComparison.Ordinal))
        {
            sizeX = 1;
            sizeZ = 2;
            return true;
        }

        if (defName.Contains("OneOne", StringComparison.Ordinal))
        {
            sizeX = 1;
            sizeZ = 1;
            return true;
        }

        sizeX = 1;
        sizeZ = 1;
        return true;
    }

    /// <summary>
    /// Hull plating is drawn first so other ship parts render on top.
    /// </summary>
    public static bool IsHullPlating(string defName) => HullPlatingDefs.Contains(defName);

    /// <summary>
    /// SOS2 hull corner PNGs are authored for RimWorld's map Y axis (north = -Z).
    /// The viewer maps ship Z to screen Y down, so corners need a vertical flip.
    /// </summary>
    public static bool NeedsVerticalFlip(string defName) =>
        defName.StartsWith("Ship_Corner_", StringComparison.Ordinal);
}
