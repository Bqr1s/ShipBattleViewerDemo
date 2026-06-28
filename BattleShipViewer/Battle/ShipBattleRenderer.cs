using SFML.Graphics;
using SFML.System;
using Color = SFML.Graphics.Color;

namespace BattleShipViewer.Battle;

public static class ShipBattleRenderer
{
    public static void DrawOverlay(
        RenderWindow window,
        Font font,
        ShipBattleSimulator battle,
        Vector2u clientSize,
        float dpiScale)
    {
        float paneWidth = clientSize.X / 2f;
        float hudHeight = 72f * dpiScale;

        DrawHealthBar(window, 12f * dpiScale, hudHeight + 6f * dpiScale, paneWidth - 24f * dpiScale, 14f * dpiScale,
            battle.LeftHp, battle.LeftMaxHp, new Color(80, 160, 255));

        DrawHealthBar(window, paneWidth + 12f * dpiScale, hudHeight + 6f * dpiScale, paneWidth - 24f * dpiScale, 14f * dpiScale,
            battle.RightHp, battle.RightMaxHp, new Color(255, 100, 90));

        foreach (BattleArrow arrow in battle.Arrows)
        {
            DrawAttackArrow(window, arrow, clientSize, dpiScale);
        }

        if (battle.IsFinished)
        {
            string winnerName = battle.WinnerSide == "left"
                ? battle.LeftProfile.Name
                : battle.RightProfile.Name;
            string text = $"{winnerName} wins!";
            uint size = (uint)Math.Max(18, Math.Round(28 * dpiScale));
            var label = new Text(text, font, size)
            {
                FillColor = new Color(255, 220, 80),
                Style = Text.Styles.Bold,
            };
            FloatRect bounds = label.GetLocalBounds();
            label.Origin = new Vector2f(bounds.Left + bounds.Width / 2f, bounds.Top + bounds.Height / 2f);
            label.Position = new Vector2f(clientSize.X / 2f, clientSize.Y * 0.12f);
            window.Draw(label);

            DrawText(window, font, "Z: rematch", clientSize.X / 2f - 40f * dpiScale, clientSize.Y * 0.12f + 36f * dpiScale,
                (uint)Math.Max(10, Math.Round(14 * dpiScale)), new Color(170, 180, 195));
        }
        else if (battle.IsRunning)
        {
            DrawText(window, font, "BATTLE", clientSize.X / 2f - 28f * dpiScale, 10f * dpiScale,
                (uint)Math.Max(12, Math.Round(18 * dpiScale)), new Color(255, 120, 80));
        }
    }

    private static void DrawAttackArrow(
        RenderWindow window,
        BattleArrow arrow,
        Vector2u clientSize,
        float dpiScale)
    {
        float cx = clientSize.X * 0.5f;
        float cy = clientSize.Y * 0.5f;
        float shaftLength = 56f * dpiScale;
        float headLength = 18f * dpiScale;
        float headWidth = 14f * dpiScale;
        float thickness = Math.Max(3f, 4f * dpiScale);

        float tailX = arrow.FromLeft ? cx - shaftLength * 0.5f : cx + shaftLength * 0.5f;
        float tipX = arrow.FromLeft ? cx + shaftLength * 0.5f : cx - shaftLength * 0.5f;
        float tailY = cy;
        float tipY = cy;

        byte alpha = (byte)Math.Clamp(arrow.Alpha * 255f, 0f, 255f);
        var color = new Color(220, 45, 45, alpha);

        DrawThickLine(window, tailX, tailY, tipX - (arrow.FromLeft ? headLength : -headLength), tipY, thickness, color);

        float headBaseX = tipX - (arrow.FromLeft ? headLength : -headLength);
        DrawThickLine(window, tipX, tipY, headBaseX, tipY - headWidth * 0.5f, thickness, color);
        DrawThickLine(window, tipX, tipY, headBaseX, tipY + headWidth * 0.5f, thickness, color);
    }

    private static void DrawThickLine(
        RenderWindow window,
        float x1,
        float y1,
        float x2,
        float y2,
        float thickness,
        Color color)
    {
        float dx = x2 - x1;
        float dy = y2 - y1;
        float length = MathF.Sqrt(dx * dx + dy * dy);
        if (length < 0.01f)
        {
            return;
        }

        var line = new RectangleShape(new Vector2f(length, thickness))
        {
            FillColor = color,
            Origin = new Vector2f(0f, thickness / 2f),
            Position = new Vector2f(x1, y1),
            Rotation = MathF.Atan2(dy, dx) * 180f / MathF.PI,
        };
        window.Draw(line);
    }

    private static void DrawHealthBar(
        RenderWindow window,
        float x,
        float y,
        float width,
        float height,
        float hp,
        float maxHp,
        Color fillColor)
    {
        window.Draw(new RectangleShape(new Vector2f(width, height))
        {
            Position = new Vector2f(x, y),
            FillColor = new Color(30, 32, 40),
            OutlineColor = new Color(70, 75, 90),
            OutlineThickness = 1f,
        });

        float ratio = maxHp > 0f ? Math.Clamp(hp / maxHp, 0f, 1f) : 0f;
        if (ratio > 0f)
        {
            window.Draw(new RectangleShape(new Vector2f(width * ratio, height - 2f))
            {
                Position = new Vector2f(x + 1f, y + 1f),
                FillColor = fillColor,
            });
        }
    }

    private static void DrawText(
        RenderWindow window,
        Font font,
        string text,
        float x,
        float y,
        uint size,
        Color color)
    {
        window.Draw(new Text(text, font, size)
        {
            Position = new Vector2f(x, y),
            FillColor = color,
        });
    }
}
