using SFML.Graphics;

namespace BattleShipViewer.Rendering;

public static class PartColorMap
{
    public static bool ShouldSkip(string defName)
    {
        if (string.IsNullOrWhiteSpace(defName))
        {
            return true;
        }

        if (defName is "PawnSpawnerGeneric")
        {
            return true;
        }

        return defName.StartsWith("SpaceCrew", StringComparison.Ordinal) ||
               defName.StartsWith("Empire_", StringComparison.Ordinal) ||
               defName is "MedicineIndustrial" or "MealSurvivalPack" or "Bed" or "Armchair" or
               "DiningChair" or "Shelf" or "Table1x2c" or "WallLamp";
    }

    public static Color ForDef(string defName, bool isCore)
    {
        if (isCore)
        {
            return new Color(255, 220, 80);
        }

        if (defName.Contains("Corner", StringComparison.OrdinalIgnoreCase))
        {
            return new Color(90, 110, 130);
        }

        if (defName.Contains("Hull", StringComparison.OrdinalIgnoreCase) ||
            defName.Contains("Beam", StringComparison.OrdinalIgnoreCase) ||
            defName.Contains("Airlock", StringComparison.OrdinalIgnoreCase))
        {
            return new Color(120, 145, 170);
        }

        if (defName.Contains("Engine", StringComparison.OrdinalIgnoreCase))
        {
            return new Color(70, 140, 220);
        }

        if (defName.Contains("Reactor", StringComparison.OrdinalIgnoreCase) ||
            defName.Contains("Capacitor", StringComparison.OrdinalIgnoreCase) ||
            defName.Contains("Heatsink", StringComparison.OrdinalIgnoreCase))
        {
            return new Color(180, 90, 200);
        }

        if (defName.Contains("Turret", StringComparison.OrdinalIgnoreCase) ||
            defName.Contains("Torpedo", StringComparison.OrdinalIgnoreCase) ||
            defName.Contains("Cannon", StringComparison.OrdinalIgnoreCase) ||
            defName.Contains("Laser", StringComparison.OrdinalIgnoreCase))
        {
            return new Color(210, 80, 80);
        }

        if (defName.Contains("Shield", StringComparison.OrdinalIgnoreCase) ||
            defName.Contains("Sensor", StringComparison.OrdinalIgnoreCase) ||
            defName.Contains("Console", StringComparison.OrdinalIgnoreCase) ||
            defName.Contains("Pilot", StringComparison.OrdinalIgnoreCase) ||
            defName.Contains("Bridge", StringComparison.OrdinalIgnoreCase))
        {
            return new Color(90, 200, 140);
        }

        if (defName.StartsWith("Ship", StringComparison.Ordinal))
        {
            return new Color(150, 165, 185);
        }

        return new Color(70, 70, 75);
    }
}
