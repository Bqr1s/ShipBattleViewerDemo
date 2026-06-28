using BattleShipViewer.Models;

namespace BattleShipViewer.Battle;

public readonly record struct ShipBattleProfile(
    string Name,
    int CombatPoints,
    float MaxHp,
    float Dps,
    int WeaponCount);

public static class ShipBattleStats
{
    private const int ReferenceCrLow = 100;
    private const int ReferenceCrHigh = 2000;
    private const int BuildingsPerHitLow = 6;
    private const int BuildingsPerHitHigh = 49;

    public static ShipBattleProfile From(ShipDocument ship)
    {
        int weapons = CountWeapons(ship);
        int combatPoints = Math.Max(0, ship.CombatPoints);
        float maxHp = Math.Max(10f, combatPoints > 0 ? combatPoints : weapons * 8f + 20f);
        float dps = Math.Max(1f, weapons * 3.5f + combatPoints * 0.015f);

        return new ShipBattleProfile(ship.DefName, combatPoints, maxHp, dps, weapons);
    }

    /// <summary>
    /// Buildings destroyed per hit scales linearly: 6 at 100 CR, 49 at 2000 CR.
    /// </summary>
    public static int BuildingsPerHit(int combatPoints)
    {
        if (combatPoints <= ReferenceCrLow)
        {
            return BuildingsPerHitLow;
        }

        if (combatPoints >= ReferenceCrHigh)
        {
            return BuildingsPerHitHigh;
        }

        float t = (combatPoints - ReferenceCrLow) / (float)(ReferenceCrHigh - ReferenceCrLow);
        return (int)Math.Round(BuildingsPerHitLow + t * (BuildingsPerHitHigh - BuildingsPerHitLow));
    }

    private static int CountWeapons(ShipDocument ship)
    {
        int count = 0;
        foreach (ShipPartPlacement part in ship.Parts)
        {
            if (IsWeapon(part.ShapeOrDef))
            {
                count++;
            }
        }

        if (ship.Core != null && IsWeapon(ship.Core.ShapeOrDef))
        {
            count++;
        }

        return count;
    }

    private static bool IsWeapon(string defName) =>
        defName.Contains("Turret", StringComparison.OrdinalIgnoreCase) ||
        defName.Contains("Torpedo", StringComparison.OrdinalIgnoreCase) ||
        defName.Contains("Cannon", StringComparison.OrdinalIgnoreCase) ||
        defName.Contains("Laser", StringComparison.OrdinalIgnoreCase);
}
