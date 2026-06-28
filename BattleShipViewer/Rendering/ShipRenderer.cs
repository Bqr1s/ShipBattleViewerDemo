using SFML.Graphics;
using SFML.System;
using BattleShipViewer.Models;
using BattleShipViewer.Parsing;
using Color = SFML.Graphics.Color;

namespace BattleShipViewer.Rendering;

public static class ShipRenderer
{
    public static void DrawShip(
        RenderWindow window,
        IReadOnlyList<RenderablePart> parts,
        ThingDefCatalog catalog,
        TextureCache textures,
        ShipLayout layout)
    {
        float cellSize = layout.CellSize;

        foreach (RenderablePart part in parts)
        {
            if (!catalog.TryGet(part.DefName, out ThingGraphicInfo? graphic))
            {
                continue;
            }

            int rotation = TextureCache.NormalizeRotation(part.Rotation);
            bool flipY = ShipPartRules.NeedsVerticalFlip(part.DefName);

            if (!textures.TryResolve(graphic, rotation, out Texture texture, out bool rotationBuiltIn, out bool flipX))
            {
                DrawFallback(window, part, rotation, flipY, layout);
                continue;
            }

            float footprintW = part.Width * cellSize;
            float footprintH = part.Height * cellSize;
            (float drawW, float drawH) = GraphicDrawSize.ResolvePixels(
                part, graphic, rotation, rotationBuiltIn, cellSize);
            var texSize = texture.Size;

            var sprite = new Sprite(texture);
            sprite.Scale = new Vector2f(
                drawW / Math.Max(1f, texSize.X),
                drawH / Math.Max(1f, texSize.Y));

            if (rotationBuiltIn)
            {
                sprite.Origin = new Vector2f(0f, 0f);
                sprite.Position = new Vector2f(layout.PartLeft(part), layout.PartTop(part));
                sprite.Rotation = 0f;
            }
            else
            {
                sprite.Origin = new Vector2f(texSize.X / 2f, texSize.Y / 2f);
                sprite.Position = new Vector2f(
                    layout.PartLeft(part) + footprintW / 2f,
                    layout.PartTop(part) + footprintH / 2f);
                sprite.Rotation = TextureCache.RotationDegrees(rotation);
            }

            if (flipX)
            {
                ApplyHorizontalFlip(sprite, drawW, rotationBuiltIn);
            }

            if (flipY)
            {
                ApplyVerticalFlip(sprite, drawH, rotationBuiltIn, rotation);
            }

            window.Draw(sprite);

            if (part.IsCore)
            {
                DrawOutline(window, sprite, drawW, drawH, rotationBuiltIn, cellSize);
            }
        }
    }

    private static void ApplyHorizontalFlip(Sprite sprite, float drawW, bool topLeftAnchor)
    {
        sprite.Scale = new Vector2f(-sprite.Scale.X, sprite.Scale.Y);

        if (topLeftAnchor)
        {
            sprite.Position = new Vector2f(sprite.Position.X + drawW, sprite.Position.Y);
        }
    }

    private static void ApplyVerticalFlip(Sprite sprite, float drawH, bool topLeftAnchor, int rotation)
    {
        sprite.Scale = new Vector2f(sprite.Scale.X, -sprite.Scale.Y);

        if (topLeftAnchor)
        {
            sprite.Position = new Vector2f(sprite.Position.X, sprite.Position.Y + drawH);
        }
        else
        {
            sprite.Rotation = -TextureCache.RotationDegrees(rotation);
        }
    }

    private static void DrawOutline(
        RenderWindow window,
        Sprite sprite,
        float drawW,
        float drawH,
        bool topLeftAnchor,
        float cellSize)
    {
        var outline = new RectangleShape(new Vector2f(drawW, drawH))
        {
            FillColor = Color.Transparent,
            OutlineColor = new Color(255, 220, 80, 180),
            OutlineThickness = Math.Max(1f, cellSize * 0.08f),
        };

        outline.Origin = sprite.Origin;
        outline.Position = sprite.Position;
        outline.Scale = sprite.Scale;
        outline.Rotation = sprite.Rotation;

        if (topLeftAnchor)
        {
            outline.Origin = new Vector2f(0f, 0f);
            outline.Position = sprite.Position;
            outline.Rotation = 0f;
        }

        window.Draw(outline);
    }

    private static void DrawFallback(
        RenderWindow window,
        RenderablePart part,
        int rotation,
        bool flipY,
        ShipLayout layout)
    {
        float cellSize = layout.CellSize;
        float w = part.Width * cellSize - 0.5f;
        float h = part.Height * cellSize - 0.5f;
        var rect = new RectangleShape(new Vector2f(w, h))
        {
            FillColor = PartColorMap.ForDef(part.DefName, part.IsCore),
        };

        float posX = layout.PartLeft(part);
        float posZ = layout.PartTop(part);

        if (rotation == 0 && !flipY)
        {
            rect.Position = new Vector2f(posX, posZ);
        }
        else
        {
            rect.Origin = new Vector2f(w / 2f, h / 2f);
            rect.Position = new Vector2f(
                posX + part.Width * cellSize / 2f,
                posZ + part.Height * cellSize / 2f);
            float angle = TextureCache.RotationDegrees(rotation);
            rect.Rotation = flipY ? -angle : angle;
        }

        if (flipY && rotation == 0)
        {
            rect.Origin = new Vector2f(0f, 0f);
            rect.Position = new Vector2f(posX, posZ + h);
            rect.Scale = new Vector2f(1f, -1f);
        }

        window.Draw(rect);
    }
}
