namespace BattleShipViewer.Battle;

public static class ShipCommandParts
{
    public static bool IsCommandPart(string defName) =>
        defName.Equals("ShipPilotSeatMini", StringComparison.OrdinalIgnoreCase) ||
        defName.Equals("ShipConsoleTactical", StringComparison.OrdinalIgnoreCase) ||
        defName.Equals("Ship_ComputerCore", StringComparison.OrdinalIgnoreCase) ||
        defName.Equals("Ship_DroneCore", StringComparison.OrdinalIgnoreCase);
}
