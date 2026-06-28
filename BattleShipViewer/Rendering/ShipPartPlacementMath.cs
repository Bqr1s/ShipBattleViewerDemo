namespace BattleShipViewer.Rendering;

/// <summary>
/// Ship def x/z coordinates are the part center. For even footprints the center
/// rounds down (biased toward southwest / screen bottom-left).
/// </summary>
public static class ShipPartPlacementMath
{
    public static (int OriginX, int OriginZ) CenterToOrigin(
        int centerX,
        int centerZ,
        int sizeX,
        int sizeZ,
        int rotation)
    {
        if (sizeX <= 1 && sizeZ <= 1)
        {
            return (centerX, centerZ);
        }

        int originX = centerX;
        int originZ = centerZ;
        int rot = ((rotation % 4) + 4) % 4;

        if (rot is 0 or 2)
        {
            originX -= (sizeX - 1) / 2;
            originZ -= (sizeZ - 1) / 2;
        }
        else
        {
            originX -= (sizeZ - 1) / 2;
            originZ -= (sizeX - 1) / 2;
        }

        if (sizeZ % 2 == 0 && sizeX % 2 != 0)
        {
            if (rot == 2)
            {
                originZ -= 1;
            }
            else if (rot == 3)
            {
                originX -= 1;
            }
        }

        return (originX, originZ);
    }

    public static (int Width, int Height) FootprintSize(int sizeX, int sizeZ, int rotation)
    {
        int rot = ((rotation % 4) + 4) % 4;
        if (rot is 1 or 3)
        {
            return (sizeZ, sizeX);
        }

        return (sizeX, sizeZ);
    }
}
