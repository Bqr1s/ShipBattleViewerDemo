using BattleShipViewer.Models;

namespace BattleShipViewer.Battle;

public sealed class ShipBattleDamage
{
    private List<RenderablePart> _leftParts = [];
    private List<RenderablePart> _rightParts = [];
    private List<RenderablePart> _leftLayoutParts = [];
    private List<RenderablePart> _rightLayoutParts = [];
    private int _leftInitialCount;
    private int _rightInitialCount;

    public IReadOnlyList<RenderablePart> LeftParts => _leftParts;

    public IReadOnlyList<RenderablePart> RightParts => _rightParts;

    public IReadOnlyList<RenderablePart> LeftLayoutParts => _leftLayoutParts;

    public IReadOnlyList<RenderablePart> RightLayoutParts => _rightLayoutParts;

    public void Reset(List<RenderablePart> leftParts, List<RenderablePart> rightParts)
    {
        _leftParts = leftParts.ToList();
        _rightParts = rightParts.ToList();
        _leftLayoutParts = leftParts.ToList();
        _rightLayoutParts = rightParts.ToList();
        _leftInitialCount = _leftParts.Count;
        _rightInitialCount = _rightParts.Count;
    }

    public void Clear()
    {
        _leftParts = [];
        _rightParts = [];
        _leftLayoutParts = [];
        _rightLayoutParts = [];
        _leftInitialCount = 0;
        _rightInitialCount = 0;
    }

    public float LeftHpFraction(float maxHp) =>
        _leftInitialCount > 0 ? _leftParts.Count / (float)_leftInitialCount * maxHp : 0f;

    public float RightHpFraction(float maxHp) =>
        _rightInitialCount > 0 ? _rightParts.Count / (float)_rightInitialCount * maxHp : 0f;

    public bool IsLeftDestroyed => _leftParts.Count == 0;

    public bool IsRightDestroyed => _rightParts.Count == 0;

    public bool IsLeftIncapable => !HasCommandPart(_leftParts);

    public bool IsRightIncapable => !HasCommandPart(_rightParts);

    private static bool HasCommandPart(IEnumerable<RenderablePart> parts) =>
        parts.Any(part => ShipCommandParts.IsCommandPart(part.DefName));

    /// <summary>
    /// Removes a cluster of parts from the target bow: frontmost part first, then nearest neighbors.
    /// Left ship is attacked from the right; right ship is attacked from the left.
    /// </summary>
    public bool ApplyHit(string targetSide, int destroyCount)
    {
        destroyCount = Math.Max(1, destroyCount);

        if (targetSide == "left")
        {
            return RemovePartCluster(_leftParts, attackedFromRight: true, destroyCount);
        }

        if (targetSide == "right")
        {
            return RemovePartCluster(_rightParts, attackedFromRight: false, destroyCount);
        }

        return false;
    }

    private static bool RemovePartCluster(List<RenderablePart> parts, bool attackedFromRight, int destroyCount)
    {
        if (parts.Count == 0)
        {
            return false;
        }

        int seedIndex = FindFrontPartIndex(parts, attackedFromRight);
        if (seedIndex < 0)
        {
            return false;
        }

        RenderablePart seed = parts[seedIndex];
        var removeIndices = parts
            .Select((part, index) => (part, index))
            .OrderBy(t => DistanceBetween(t.part, seed))
            .Take(Math.Min(destroyCount, parts.Count))
            .Select(t => t.index)
            .ToHashSet();

        foreach (int index in removeIndices.OrderByDescending(i => i))
        {
            parts.RemoveAt(index);
        }

        return removeIndices.Count > 0;
    }

    private static float DistanceBetween(RenderablePart a, RenderablePart b)
    {
        (float ax, float az) = PartCenter(a);
        (float bx, float bz) = PartCenter(b);
        float dx = ax - bx;
        float dz = az - bz;
        return dx * dx + dz * dz;
    }

    private static (float X, float Z) PartCenter(RenderablePart part) =>
        (part.X + part.Width / 2f, part.Z + part.Height / 2f);

    internal static int FindFrontPartIndex(IReadOnlyList<RenderablePart> parts, bool attackedFromRight)
    {
        if (parts.Count == 0)
        {
            return -1;
        }

        if (attackedFromRight)
        {
            return parts
                .Select((part, index) => (part, index))
                .OrderByDescending(t => t.part.X + t.part.Width)
                .ThenBy(t => t.part.Z)
                .First()
                .index;
        }

        return parts
            .Select((part, index) => (part, index))
            .OrderBy(t => t.part.X)
            .ThenBy(t => t.part.Z)
            .First()
            .index;
    }
}
