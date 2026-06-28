using BattleShipViewer.Models;
using BattleShipViewer.Parsing;

namespace BattleShipViewer.Rendering;

public static class ShipGridBuilder
{
    public static (int MinX, int MinZ, int WidthCells, int HeightCells) GetBounds(
        IReadOnlyList<RenderablePart> parts)
    {
        if (parts.Count == 0)
        {
            return (0, 0, 1, 1);
        }

        int minX = parts.Min(p => p.X);
        int minZ = parts.Min(p => p.Z);
        int maxX = parts.Max(p => p.X + p.Width);
        int maxZ = parts.Max(p => p.Z + p.Height);

        return (
            minX,
            minZ,
            Math.Max(1, maxX - minX),
            Math.Max(1, maxZ - minZ));
    }

    public static List<RenderablePart> BuildRenderableParts(ShipDocument ship, ThingDefCatalog catalog)
    {
        var parts = new List<RenderablePart>();
        foreach (ShipPartPlacement part in ship.Parts)
        {
            if (PartColorMap.ShouldSkip(part.ShapeOrDef))
            {
                continue;
            }

            if (!IsShipPart(part.ShapeOrDef))
            {
                continue;
            }

            parts.Add(CreateRenderablePart(part, catalog, isCore: ship.Core != null &&
                ship.Core.X == part.X &&
                ship.Core.Z == part.Z &&
                ship.Core.ShapeOrDef == part.ShapeOrDef));
        }

        if (ship.Core != null && !PartColorMap.ShouldSkip(ship.Core.ShapeOrDef) && IsShipPart(ship.Core.ShapeOrDef))
        {
            parts.Add(CreateRenderablePart(ship.Core, catalog, isCore: true));
        }

        return parts
            .OrderBy(p => ShipPartRules.IsHullPlating(p.DefName) ? 0 : 1)
            .ThenBy(p => p.Z)
            .ThenBy(p => p.X)
            .ToList();
    }

    public static int CountOccupiedTiles(IEnumerable<RenderablePart> parts)
    {
        var occupied = new HashSet<(int X, int Z)>();
        foreach (RenderablePart part in parts)
        {
            for (int dx = 0; dx < part.Width; dx++)
            {
                for (int dz = 0; dz < part.Height; dz++)
                {
                    occupied.Add((part.X + dx, part.Z + dz));
                }
            }
        }

        return occupied.Count;
    }

    private static RenderablePart CreateRenderablePart(
        ShipPartPlacement part,
        ThingDefCatalog catalog,
        bool isCore)
    {
        (int sizeX, int sizeZ) = ResolveThingSize(part, catalog);
        (int originX, int originZ) = ShipPartPlacementMath.CenterToOrigin(
            part.X, part.Z, sizeX, sizeZ, part.Rotation);
        (int width, int height) = ShipPartPlacementMath.FootprintSize(sizeX, sizeZ, part.Rotation);

        return new RenderablePart
        {
            DefName = part.ShapeOrDef,
            X = originX,
            Z = originZ,
            Rotation = part.Rotation,
            Width = width,
            Height = height,
            IsCore = isCore,
        };
    }

    private static (int SizeX, int SizeZ) ResolveThingSize(ShipPartPlacement part, ThingDefCatalog catalog)
    {
        if (ShipPartRules.TryGetCornerSize(part.ShapeOrDef, out int cornerX, out int cornerZ))
        {
            return (cornerX, cornerZ);
        }

        int sizeX = part.Width;
        int sizeZ = part.Height;

        if (catalog.TryGet(part.ShapeOrDef, out ThingGraphicInfo? info))
        {
            sizeX = Math.Max(sizeX, info.SizeX);
            sizeZ = Math.Max(sizeZ, info.SizeZ);
        }

        return (sizeX, sizeZ);
    }

    private static bool IsShipPart(string defName) =>
        defName.StartsWith("Ship", StringComparison.Ordinal) ||
        defName.Contains("Ship", StringComparison.Ordinal);
}
