using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using BattleShipViewer.Models;

namespace BattleShipViewer.Parsing;

public sealed class ThingDefCatalog
{
    private readonly Dictionary<string, ThingGraphicInfo> _defs = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, string?> _parents = new(StringComparer.OrdinalIgnoreCase);

    public static ThingDefCatalog LoadFromDefsDirectory(string defsDirectory)
    {
        var catalog = new ThingDefCatalog();
        foreach (string file in Directory.EnumerateFiles(defsDirectory, "*.xml", SearchOption.AllDirectories))
        {
            catalog.IngestFile(file);
        }

        catalog.ResolveParents();
        return catalog;
    }

    public bool TryGet(string defName, out ThingGraphicInfo info) =>
        _defs.TryGetValue(defName, out info!);

    private void IngestFile(string path)
    {
        XDocument doc;
        try
        {
            doc = XDocument.Load(path);
        }
        catch
        {
            return;
        }

        foreach (XElement element in doc.Descendants().Where(e => e.Name.LocalName == "ThingDef"))
        {
            string? defName = element.Element("defName")?.Value?.Trim();
            if (string.IsNullOrWhiteSpace(defName))
            {
                continue;
            }

            XElement? graphic = element.Element("graphicData");
            var info = new ThingGraphicInfo
            {
                DefName = defName,
                TexPath = graphic?.Element("texPath")?.Value?.Trim(),
                UiIconPath = element.Element("uiIconPath")?.Value?.Trim()
                    ?? graphic?.Element("uiIconPath")?.Value?.Trim(),
                GraphicClass = graphic?.Element("graphicClass")?.Value?.Trim(),
            };

            ParsePair(element.Element("size"), out int sizeX, out int sizeZ, 1, 1);
            info.SizeX = sizeX;
            info.SizeZ = sizeZ;
            if (graphic != null)
            {
                ParsePair(graphic.Element("drawSize"), out float dw, out float dh, 1f, 1f);
                info.DrawWidth = dw;
                info.DrawHeight = dh;
            }

            _defs[defName] = info;
            _parents[defName] = element.Attribute("ParentName")?.Value;
        }
    }

    private void ResolveParents()
    {
        foreach (string defName in _defs.Keys.ToList())
        {
            ResolveChain(defName, new HashSet<string>(StringComparer.OrdinalIgnoreCase));
        }
    }

    private void ResolveChain(string defName, HashSet<string> visiting)
    {
        if (!_defs.TryGetValue(defName, out ThingGraphicInfo? info))
        {
            return;
        }

        if (!_parents.TryGetValue(defName, out string? parent) || string.IsNullOrWhiteSpace(parent))
        {
            return;
        }

        if (!visiting.Add(defName))
        {
            return;
        }

        ResolveChain(parent, visiting);
        if (!_defs.TryGetValue(parent, out ThingGraphicInfo? parentInfo))
        {
            return;
        }

        info.TexPath ??= parentInfo.TexPath;
        info.UiIconPath ??= parentInfo.UiIconPath;
        info.GraphicClass ??= parentInfo.GraphicClass;
        if (info.SizeX == 1 && info.SizeZ == 1)
        {
            info.SizeX = parentInfo.SizeX;
            info.SizeZ = parentInfo.SizeZ;
        }

        if (Math.Abs(info.DrawWidth - 1f) < 0.001f && Math.Abs(info.DrawHeight - 1f) < 0.001f)
        {
            info.DrawWidth = parentInfo.DrawWidth;
            info.DrawHeight = parentInfo.DrawHeight;
        }
    }

    private static void ParsePair(XElement? element, out int x, out int z, int defaultX, int defaultZ)
    {
        x = defaultX;
        z = defaultZ;
        if (element == null)
        {
            return;
        }

        if (ParsePairText(element.Value, out float fx, out float fz))
        {
            x = Math.Max(1, (int)Math.Round(fx));
            z = Math.Max(1, (int)Math.Round(fz));
        }
    }

    private static void ParsePair(XElement? element, out float x, out float y, float defaultX, float defaultY)
    {
        x = defaultX;
        y = defaultY;
        if (element == null)
        {
            return;
        }

        ParsePairText(element.Value, out x, out y);
    }

    private static bool ParsePairText(string? raw, out float x, out float y)
    {
        x = 1f;
        y = 1f;
        if (string.IsNullOrWhiteSpace(raw))
        {
            return false;
        }

        Match match = Regex.Match(raw, @"\(?\s*([0-9.+-]+)\s*,\s*([0-9.+-]+)\s*\)?");
        if (!match.Success)
        {
            return false;
        }

        x = float.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
        y = float.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture);
        return true;
    }
}
