using SFML.Graphics;
using SFML.System;
using SFML.Window;
using BattleShipViewer.Battle;
using BattleShipViewer.Models;
using BattleShipViewer.Parsing;
using BattleShipViewer.Rendering;
using Color = SFML.Graphics.Color;

namespace BattleShipViewer;

internal static class Program
{
    private const int InitialWindowWidth = 1200;
    private const int InitialWindowHeight = 1200;

    private static void Main(string[] args)
    {
        string shipDefsPath = ResolveShipDefsPath(args);
        string defsPath = ResolveDefsPath(shipDefsPath);
        string texturesPath = ResolveTexturesPath(shipDefsPath);

        var ships = ShipDefParser.LoadAllFromDirectory(shipDefsPath)
            .Where(s => s.Parts.Count > 0)
            .OrderBy(s => s.DefName, StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (ships.Count == 0)
        {
            Console.Error.WriteLine($"No ships loaded from: {shipDefsPath}");
            return;
        }

        var catalog = ThingDefCatalog.LoadFromDefsDirectory(defsPath);
        using var textures = new TextureCache(texturesPath);

        int leftIndex = 0;
        int rightIndex = ships.Count > 1 ? 1 : 0;
        string[] wantedShips = args.Where(a => !Directory.Exists(a)).ToArray();
        if (wantedShips.Length > 0)
        {
            int found = ships.FindIndex(s => s.DefName.Equals(wantedShips[0], StringComparison.OrdinalIgnoreCase));
            if (found >= 0)
            {
                leftIndex = found;
            }
        }

        if (wantedShips.Length > 1)
        {
            int found = ships.FindIndex(s => s.DefName.Equals(wantedShips[1], StringComparison.OrdinalIgnoreCase));
            if (found >= 0)
            {
                rightIndex = found;
            }
        }
        else if (wantedShips.Length == 1 && ships.Count > 1)
        {
            rightIndex = (leftIndex + 1) % ships.Count;
        }

        var window = new RenderWindow(
            new VideoMode((uint)InitialWindowWidth, (uint)InitialWindowHeight),
            "BattleShip Viewer (SFML)",
            Styles.Close | Styles.Resize | Styles.Titlebar);

        var battle = new ShipBattleSimulator();

        void StartBattle()
        {
            List<RenderablePart> leftParts = ShipGridBuilder.BuildRenderableParts(ships[leftIndex], catalog);
            List<RenderablePart> rightParts = ShipGridBuilder.BuildRenderableParts(ships[rightIndex], catalog);
            battle.Start(ships[leftIndex], ships[rightIndex], leftParts, rightParts);
        }

        void CancelBattleOnShipChange()
        {
            if (battle.IsRunning)
            {
                battle.Stop();
            }
        }

        window.SetVerticalSyncEnabled(true);
        window.Closed += (_, _) => window.Close();
        window.KeyPressed += (_, e) =>
        {
            if (e.Code == Keyboard.Key.Escape)
            {
                window.Close();
            }
            else if (e.Code == Keyboard.Key.Z)
            {
                if (battle.IsRunning && !battle.IsFinished)
                {
                    return;
                }

                StartBattle();
            }
            else if (e.Code == Keyboard.Key.A || e.Code == Keyboard.Key.Left)
            {
                CancelBattleOnShipChange();
                leftIndex = (leftIndex - 1 + ships.Count) % ships.Count;
            }
            else if (e.Code == Keyboard.Key.W)
            {
                CancelBattleOnShipChange();
                leftIndex = (leftIndex + 1) % ships.Count;
            }
            else if (e.Code == Keyboard.Key.D || e.Code == Keyboard.Key.Right)
            {
                CancelBattleOnShipChange();
                rightIndex = (rightIndex + 1) % ships.Count;
            }
            else if (e.Code == Keyboard.Key.S)
            {
                CancelBattleOnShipChange();
                rightIndex = (rightIndex - 1 + ships.Count) % ships.Count;
            }
        };

        var font = new Font("C:/Windows/Fonts/consola.ttf");
        var clock = new Clock();

        while (window.IsOpen)
        {
            window.DispatchEvents();

            float deltaSeconds = clock.Restart().AsSeconds();
            if (battle.IsRunning && !battle.IsFinished)
            {
                battle.Update(deltaSeconds);
            }

            Vector2u clientSize = WindowMetrics.GetClientSize(window);
            float dpiScale = WindowMetrics.GetDpiScale(window);
            float hudHeight = WindowMetrics.HudHeight(window);
            float paneWidth = clientSize.X / 2f;

            window.Clear(new Color(18, 20, 26));

            string sharedControls = battle.IsRunning
                ? "Z: rematch when done   Esc: quit"
                : "Z: start battle   Esc: quit";

            DrawPane(
                window, font, ships[leftIndex], leftIndex, ships.Count,
                catalog, textures, paneWidth, clientSize.Y, hudHeight, dpiScale,
                new FloatRect(0f, 0f, 0.5f, 1f),
                "A/W or Left: prev/next",
                battle.IsRunning || battle.IsFinished ? battle.LeftParts : null,
                battle.IsRunning || battle.IsFinished ? battle.LeftLayoutParts : null);

            DrawPane(
                window, font, ships[rightIndex], rightIndex, ships.Count,
                catalog, textures, paneWidth, clientSize.Y, hudHeight, dpiScale,
                new FloatRect(0.5f, 0f, 0.5f, 1f),
                "S/D or Right: prev/next",
                battle.IsRunning || battle.IsFinished ? battle.RightParts : null,
                battle.IsRunning || battle.IsFinished ? battle.RightLayoutParts : null);

            WindowMetrics.ApplyDefaultView(window, clientSize);
            DrawPaneDivider(window, paneWidth, clientSize.Y);

            if (battle.IsRunning || battle.IsFinished)
            {
                ShipBattleRenderer.DrawOverlay(window, font, battle, clientSize, dpiScale);
            }

            DrawGlobalControls(window, font, sharedControls, clientSize, dpiScale);

            window.Display();
        }
    }

    private static string ResolveShipDefsPath(string[] args)
    {
        if (args.Length > 0 && Directory.Exists(args[0]))
        {
            return Path.GetFullPath(args[0]);
        }

        string[] candidates =
        [
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "..", "1.6", "Defs", "Misc", "ShipDefs")),
            Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "1.6", "Defs", "Misc", "ShipDefs")),
            Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "1.6", "Defs", "Misc", "ShipDefs")),
        ];

        foreach (string candidate in candidates)
        {
            if (Directory.Exists(candidate))
            {
                return candidate;
            }
        }

        return candidates[0];
    }

    private static string ResolveDefsPath(string shipDefsPath)
    {
        string sibling = Path.GetFullPath(Path.Combine(shipDefsPath, "..", "..", ".."));
        if (Directory.Exists(Path.Combine(sibling, "ThingDefs_Buildings")))
        {
            return sibling;
        }

        return Path.GetFullPath(Path.Combine(ResolveModRoot(shipDefsPath), "1.6", "Defs"));
    }

    private static string ResolveTexturesPath(string shipDefsPath)
    {
        string modRoot = ResolveModRoot(shipDefsPath);
        string textures = Path.Combine(modRoot, "Textures");
        return Directory.Exists(textures) ? textures : modRoot;
    }

    private static string ResolveModRoot(string shipDefsPath)
    {
        string[] candidates =
        [
            Path.GetFullPath(Path.Combine(shipDefsPath, "..", "..", "..", "..")),
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "..")),
        ];

        foreach (string candidate in candidates)
        {
            if (Directory.Exists(Path.Combine(candidate, "Textures")))
            {
                return candidate;
            }
        }

        return candidates[0];
    }

    private static void DrawPane(
        RenderWindow window,
        Font font,
        ShipDocument ship,
        int shipIndex,
        int shipCount,
        ThingDefCatalog catalog,
        TextureCache textures,
        float paneWidth,
        float paneHeight,
        float hudHeight,
        float dpiScale,
        FloatRect viewport,
        string controlsHint,
        IReadOnlyList<RenderablePart>? battleParts = null,
        IReadOnlyList<RenderablePart>? battleLayoutParts = null)
    {
        var view = new View(new FloatRect(0f, 0f, paneWidth, paneHeight))
        {
            Viewport = viewport,
        };
        window.SetView(view);

        List<RenderablePart> parts = battleParts != null
            ? battleParts.ToList()
            : ShipGridBuilder.BuildRenderableParts(ship, catalog);
        List<RenderablePart> layoutParts = battleLayoutParts != null
            ? battleLayoutParts.ToList()
            : parts;
        ShipLayout layout = ShipLayout.FitToWindow(layoutParts, paneWidth, paneHeight, hudHeight);

        DrawGridLines(window, layout);
        ShipRenderer.DrawShip(window, parts, catalog, textures, layout);
        DrawHud(window, font, ship, shipIndex, shipCount, parts, layout, dpiScale, controlsHint);
    }

    private static void DrawGlobalControls(
        RenderWindow window,
        Font font,
        string text,
        Vector2u clientSize,
        float dpiScale)
    {
        DrawText(window, font, text, 12f * dpiScale, clientSize.Y - 28f * dpiScale,
            ScaledFontSize(13, dpiScale), new Color(130, 140, 155));
    }

    private static void DrawPaneDivider(RenderWindow window, float x, float height)
    {
        window.Draw(new RectangleShape(new Vector2f(2f, height))
        {
            Position = new Vector2f(x - 1f, 0f),
            FillColor = new Color(90, 100, 120),
        });
    }

    private static void DrawGridLines(RenderWindow window, ShipLayout layout)
    {
        var lineColor = new Color(40, 45, 58);
        int step = GridLineStep(layout);

        for (int x = 0; x <= layout.WidthCells; x += step)
        {
            float px = layout.OriginX + x * layout.CellSize;
            window.Draw(new RectangleShape(new Vector2f(1f, layout.PixelHeight))
            {
                Position = new Vector2f(px, layout.OriginY),
                FillColor = lineColor,
            });
        }

        for (int z = 0; z <= layout.HeightCells; z += step)
        {
            float pz = layout.OriginY + z * layout.CellSize;
            window.Draw(new RectangleShape(new Vector2f(layout.PixelWidth, 1f))
            {
                Position = new Vector2f(layout.OriginX, pz),
                FillColor = lineColor,
            });
        }

        window.Draw(new RectangleShape(new Vector2f(layout.PixelWidth, 2f))
        {
            Position = new Vector2f(layout.OriginX, layout.OriginY),
            FillColor = new Color(90, 100, 120),
        });
    }

    private static int GridLineStep(ShipLayout layout)
    {
        int maxLines = 40;
        int stepX = Math.Max(1, (layout.WidthCells + maxLines - 1) / maxLines);
        int stepZ = Math.Max(1, (layout.HeightCells + maxLines - 1) / maxLines);
        return Math.Max(stepX, stepZ);
    }

    private static void DrawHud(
        RenderWindow window,
        Font font,
        ShipDocument ship,
        int shipIndex,
        int shipCount,
        List<RenderablePart> parts,
        ShipLayout layout,
        float dpiScale,
        string controlsHint)
    {
        int filled = ShipGridBuilder.CountOccupiedTiles(parts);
        string line1 = $"{ship.DefName}  ({shipIndex + 1}/{shipCount})  CR:{ship.CombatPoints}  tiles:{filled}  {layout.WidthCells}x{layout.HeightCells}";
        string line2 = string.IsNullOrWhiteSpace(ship.Label) ? ship.SourceFile : ship.Label;
        string line3 = $"{controlsHint}   Esc: quit";

        float margin = 12f * dpiScale;
        DrawText(window, font, line1, margin, 8f * dpiScale, ScaledFontSize(16, dpiScale), Color.White);
        DrawText(window, font, line2, margin, 28f * dpiScale, ScaledFontSize(13, dpiScale), new Color(170, 180, 195));
        DrawText(window, font, line3, margin, 48f * dpiScale, ScaledFontSize(13, dpiScale), new Color(130, 140, 155));
    }

    private static uint ScaledFontSize(int baseSize, float dpiScale) =>
        (uint)Math.Max(8, Math.Round(baseSize * dpiScale));

    private static void DrawText(
        RenderWindow window,
        Font font,
        string text,
        float x,
        float y,
        uint size,
        Color color)
    {
        var label = new Text(text, font, size)
        {
            Position = new Vector2f(x, y),
            FillColor = color,
        };
        window.Draw(label);
    }
}
