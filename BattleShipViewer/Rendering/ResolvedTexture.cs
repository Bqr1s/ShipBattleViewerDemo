namespace BattleShipViewer.Rendering;

public readonly struct ResolvedTexture(string path, bool rotationBuiltIn, bool flipX = false)
{
    public string Path { get; } = path;
    public bool RotationBuiltIn { get; } = rotationBuiltIn;
    public bool FlipX { get; } = flipX;
}
