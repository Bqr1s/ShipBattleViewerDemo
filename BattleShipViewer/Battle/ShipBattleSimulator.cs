using BattleShipViewer.Models;

namespace BattleShipViewer.Battle;

public readonly record struct BattleArrow(
    bool FromLeft,
    float Alpha);

public sealed class ShipBattleSimulator
{
    private const float BattleSpeed = 2f;

    private readonly Random _rng = new();
    private readonly ShipBattleDamage _damage = new();
    private ShipBattleProfile _left;
    private ShipBattleProfile _right;
    private float _fireCooldown;
    private readonly List<BattleArrow> _arrows = [];
    private string? _winnerSide;

    public bool IsRunning { get; private set; }

    public bool IsFinished => _winnerSide != null;

    public string? WinnerSide => _winnerSide;

    public float LeftHp => _damage.LeftHpFraction(_left.MaxHp);

    public float RightHp => _damage.RightHpFraction(_right.MaxHp);

    public float LeftMaxHp => _left.MaxHp;

    public float RightMaxHp => _right.MaxHp;

    public ShipBattleProfile LeftProfile => _left;

    public ShipBattleProfile RightProfile => _right;

    public IReadOnlyList<BattleArrow> Arrows => _arrows;

    public IReadOnlyList<RenderablePart> LeftParts => _damage.LeftParts;

    public IReadOnlyList<RenderablePart> RightParts => _damage.RightParts;

    public IReadOnlyList<RenderablePart> LeftLayoutParts => _damage.LeftLayoutParts;

    public IReadOnlyList<RenderablePart> RightLayoutParts => _damage.RightLayoutParts;

    public void Start(
        ShipDocument left,
        ShipDocument right,
        List<RenderablePart> leftParts,
        List<RenderablePart> rightParts)
    {
        _left = ShipBattleStats.From(left);
        _right = ShipBattleStats.From(right);
        _damage.Reset(leftParts, rightParts);
        _fireCooldown = 0.15f / BattleSpeed;
        _arrows.Clear();
        _winnerSide = null;
        IsRunning = true;
        CheckWinner();
    }

    public void Stop()
    {
        IsRunning = false;
        _arrows.Clear();
        _damage.Clear();
        _winnerSide = null;
    }

    public void Update(float deltaSeconds)
    {
        if (!IsRunning || IsFinished)
        {
            return;
        }

        for (int i = _arrows.Count - 1; i >= 0; i--)
        {
            BattleArrow arrow = _arrows[i];
            float alpha = arrow.Alpha - deltaSeconds * 4f;
            if (alpha <= 0f)
            {
                _arrows.RemoveAt(i);
            }
            else
            {
                _arrows[i] = arrow with { Alpha = alpha };
            }
        }

        _fireCooldown -= deltaSeconds;
        if (_fireCooldown <= 0f)
        {
            FireVolley();
        }

        CheckWinner();
    }

    private void FireVolley()
    {
        bool leftCanFire = !_damage.IsLeftIncapable && !_damage.IsLeftDestroyed;
        bool rightCanFire = !_damage.IsRightIncapable && !_damage.IsRightDestroyed;

        if (!leftCanFire && !rightCanFire)
        {
            CheckWinner();
            return;
        }

        bool leftFires = leftCanFire && (!rightCanFire || _rng.Next(2) == 0);
        if (leftFires)
        {
            RegisterHit("right", fromLeft: true, _left.CombatPoints);
        }
        else
        {
            RegisterHit("left", fromLeft: false, _right.CombatPoints);
        }

        float attackerDps = leftFires ? _left.Dps : _right.Dps;
        _fireCooldown = (0.18f + 0.22f / Math.Max(1f, attackerDps / 8f) + (float)_rng.NextDouble() * 0.06f) / BattleSpeed;
    }

    private void RegisterHit(string targetSide, bool fromLeft, int attackerCombatPoints)
    {
        int destroyCount = ShipBattleStats.BuildingsPerHit(attackerCombatPoints);
        if (!_damage.ApplyHit(targetSide, destroyCount))
        {
            return;
        }

        _arrows.Add(new BattleArrow(fromLeft, 1f));
        CheckWinner();
    }

    private void CheckWinner()
    {
        if (_damage.IsLeftIncapable && _damage.IsRightIncapable)
        {
            _winnerSide = _left.Dps >= _right.Dps ? "left" : "right";
        }
        else if (_damage.IsLeftIncapable)
        {
            _winnerSide = "right";
        }
        else if (_damage.IsRightIncapable)
        {
            _winnerSide = "left";
        }
        else if (_damage.IsLeftDestroyed && _damage.IsRightDestroyed)
        {
            _winnerSide = _left.Dps >= _right.Dps ? "left" : "right";
        }
        else if (_damage.IsLeftDestroyed)
        {
            _winnerSide = "right";
        }
        else if (_damage.IsRightDestroyed)
        {
            _winnerSide = "left";
        }
    }
}
