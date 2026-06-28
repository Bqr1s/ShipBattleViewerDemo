using SFML.Graphics;
using BattleShipViewer.Models;

namespace BattleShipViewer.Rendering;

/// <summary>
/// RimWorld Rot4: 0 = North, 1 = East, 2 = South, 3 = West.
/// </summary>
public sealed class TextureCache : IDisposable
{
    private static readonly string[] RotationSuffixes = ["north", "east", "south", "west"];

    private readonly string _texturesRoot;
    private readonly Dictionary<string, Texture> _cache = new(StringComparer.OrdinalIgnoreCase);

    public TextureCache(string texturesRoot)
    {
        _texturesRoot = texturesRoot;
    }

    public bool TryResolve(
        ThingGraphicInfo info,
        int rotation,
        out Texture texture,
        out bool rotationBuiltIn,
        out bool flipX)
    {
        foreach (ResolvedTexture candidate in CandidatePaths(info, rotation))
        {
            if (TryLoad(candidate.Path, out texture))
            {
                rotationBuiltIn = candidate.RotationBuiltIn;
                flipX = candidate.FlipX;
                return true;
            }
        }

        texture = null!;
        rotationBuiltIn = false;
        flipX = false;
        return false;
    }

    private IEnumerable<ResolvedTexture> CandidatePaths(ThingGraphicInfo info, int rotation)
    {
        int rot = NormalizeRotation(rotation);
        string suffix = RotationSuffixes[rot];
        bool isMulti = info.GraphicClass?.Contains("Multi", StringComparison.OrdinalIgnoreCase) == true;

        if (!string.IsNullOrWhiteSpace(info.TexPath))
        {
            yield return new ResolvedTexture($"{info.TexPath}_{suffix}", rotationBuiltIn: true);

            if (isMulti)
            {
                string leaf = info.TexPath.Split('/').Last();
                yield return new ResolvedTexture($"{info.TexPath}/{leaf}_{suffix}", rotationBuiltIn: true);
            }

            // Graphic_Multi assets often omit west; RimWorld mirrors east horizontally.
            if (rot == 3 && isMulti)
            {
                yield return new ResolvedTexture($"{info.TexPath}_east", rotationBuiltIn: true, flipX: true);

                string leaf = info.TexPath.Split('/').Last();
                yield return new ResolvedTexture($"{info.TexPath}/{leaf}_east", rotationBuiltIn: true, flipX: true);
            }
        }

        if (!string.IsNullOrWhiteSpace(info.UiIconPath))
        {
            yield return new ResolvedTexture(ApplyRotationSuffix(info.UiIconPath, suffix), rotationBuiltIn: true);
            yield return new ResolvedTexture(info.UiIconPath, rotationBuiltIn: false);
        }

        if (!string.IsNullOrWhiteSpace(info.TexPath))
        {
            yield return new ResolvedTexture(info.TexPath, rotationBuiltIn: false);
        }
    }

    private static string ApplyRotationSuffix(string texPath, string suffix)
    {
        foreach (string known in RotationSuffixes)
        {
            string tail = "_" + known;
            if (texPath.EndsWith(tail, StringComparison.OrdinalIgnoreCase))
            {
                return texPath[..^tail.Length] + "_" + suffix;
            }
        }

        return texPath + "_" + suffix;
    }

    public static int NormalizeRotation(int rotation) => ((rotation % 4) + 4) % 4;

    public static float RotationDegrees(int rotation) => NormalizeRotation(rotation) * 90f;

    private bool TryLoad(string texPath, out Texture texture)
    {
        if (_cache.TryGetValue(texPath, out texture!))
        {
            return true;
        }

        string file = Path.Combine(_texturesRoot, texPath.Replace('/', Path.DirectorySeparatorChar) + ".png");
        if (!File.Exists(file))
        {
            texture = null!;
            return false;
        }

        texture = new Texture(file);
        _cache[texPath] = texture;
        return true;
    }

    public void Dispose()
    {
        foreach (Texture texture in _cache.Values)
        {
            texture.Dispose();
        }

        _cache.Clear();
    }
}
