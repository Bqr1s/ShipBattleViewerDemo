using System.Xml.Linq;
using BattleShipViewer.Models;

namespace BattleShipViewer.Parsing;

public static class ShipDefParser
{
    private const string ShipDefElement = "SaveOurShip2.ShipDef";

    public static IEnumerable<ShipDocument> LoadAllFromDirectory(string directory)
    {
        if (!Directory.Exists(directory))
        {
            throw new DirectoryNotFoundException($"Ship defs folder not found: {directory}");
        }

        foreach (string file in Directory.EnumerateFiles(directory, "*.xml", SearchOption.AllDirectories))
        {
            ShipDocument? ship;
            try
            {
                ship = LoadFromFile(file);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Skip {file}: {ex.Message}");
                continue;
            }

            if (ship != null)
            {
                yield return ship;
            }
        }
    }

    public static ShipDocument? LoadFromFile(string path)
    {
        var doc = XDocument.Load(path);
        var shipElement = doc.Descendants(ShipDefElement).FirstOrDefault();
        if (shipElement == null)
        {
            return null;
        }

        var ship = new ShipDocument
        {
            SourceFile = path,
            DefName = Text(shipElement, "defName") ?? Path.GetFileNameWithoutExtension(path),
            Label = Text(shipElement, "label") ?? "",
            OffsetX = Int(shipElement, "offsetX"),
            OffsetZ = Int(shipElement, "offsetZ"),
            SizeX = Int(shipElement, "sizeX"),
            SizeZ = Int(shipElement, "sizeZ"),
            CombatPoints = Int(shipElement, "combatPoints"),
        };

        var symbolTable = ParseSymbolTable(shipElement.Element("symbolTable"));
        ship.Parts = ParseParts(shipElement, symbolTable);
        ship.Core = ParseCore(shipElement.Element("core"));
        return ship;
    }

    private static Dictionary<string, ShipShapeTemplate> ParseSymbolTable(XElement? symbolTableElement)
    {
        var table = new Dictionary<string, ShipShapeTemplate>();
        if (symbolTableElement == null)
        {
            return table;
        }

        foreach (var entry in symbolTableElement.Elements("li"))
        {
            string? key = Text(entry, "key");
            var value = entry.Element("value");
            if (key == null || value == null)
            {
                continue;
            }

            table[key] = new ShipShapeTemplate
            {
                ShapeOrDef = Text(value, "shapeOrDef") ?? "",
                Stuff = Text(value, "stuff"),
                Width = Int(value, "width", 1),
                Height = Int(value, "height", 1),
            };
        }

        return table;
    }

    private static List<ShipPartPlacement> ParseParts(
        XElement shipElement,
        IReadOnlyDictionary<string, ShipShapeTemplate> symbolTable)
    {
        var partsElement = shipElement.Element("parts");
        if (partsElement != null && partsElement.Elements("li").Any())
        {
            return partsElement.Elements("li").Select(ParsePlacement).Where(p => p.ShapeOrDef.Length > 0).ToList();
        }

        string? bigString = Text(shipElement, "bigString");
        if (string.IsNullOrWhiteSpace(bigString))
        {
            return [];
        }

        var parts = new List<ShipPartPlacement>();
        foreach (string chunk in bigString.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            string[] parms = chunk.Split(',');
            if (parms.Length < 4)
            {
                continue;
            }

            if (!int.TryParse(parms[0], out int x) ||
                !int.TryParse(parms[1], out int z) ||
                !int.TryParse(parms[2], out int rot))
            {
                continue;
            }

            string symbolKey = parms[3];
            if (!symbolTable.TryGetValue(symbolKey, out ShipShapeTemplate? template))
            {
                continue;
            }

            parts.Add(new ShipPartPlacement
            {
                X = x,
                Z = z,
                Rotation = rot,
                ShapeOrDef = template.ShapeOrDef,
                Stuff = template.Stuff,
                Width = template.Width,
                Height = template.Height,
            });
        }

        return parts;
    }

    private static ShipPartPlacement? ParseCore(XElement? coreElement)
    {
        if (coreElement == null)
        {
            return null;
        }

        string? def = Text(coreElement, "shapeOrDef");
        if (string.IsNullOrWhiteSpace(def))
        {
            return null;
        }

        return new ShipPartPlacement
        {
            ShapeOrDef = def,
            X = Int(coreElement, "x"),
            Z = Int(coreElement, "z"),
            Rotation = Int(coreElement, "rot"),
            Width = 1,
            Height = 1,
        };
    }

    private static ShipPartPlacement ParsePlacement(XElement element) => new()
    {
        ShapeOrDef = Text(element, "shapeOrDef") ?? "",
        Stuff = Text(element, "stuff"),
        X = Int(element, "x"),
        Z = Int(element, "z"),
        Rotation = Int(element, "rot"),
        Width = Int(element, "width", 1),
        Height = Int(element, "height", 1),
    };

    private static string? Text(XElement parent, string name) =>
        parent.Element(name)?.Value?.Trim();

    private static int Int(XElement parent, string name, int defaultValue = 0)
    {
        string? raw = Text(parent, name);
        return int.TryParse(raw, out int value) ? value : defaultValue;
    }
}
