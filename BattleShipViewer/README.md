# BattleShip Viewer (SFML)

Standalone viewer for Save Our Ship 2 ship defs. Parses SOS2 `ShipDef` XML directly — no RimWorld runtime or textures.

Optional arguments:

```bash
# explicit ship defs folder
dotnet run -- "C:\Path\To\ShipDefs"

# open specific ships in the left and right panes
dotnet run -- ShuttleSmall CruiserLarge
```

## Controls

The window is split vertically into two panes, each showing one ship.

- **Left pane** — **A / Left**: previous ship, **W**: next ship
- **Right pane** — **S**: previous ship, **D / Right**: next ship
- **Z** — start ship battle between the two displayed ships (press again after a winner for rematch)
- **Esc** — quit

## Display

- Side-by-side ship comparison (left and right panes)
- Real-time autobattle on **Z** — each hit removes a cluster at the target bow (frontmost part, then nearest neighbors); cluster size scales with attacker CR (6 at 100 CR, 49 at 2000 CR). A ship loses when destroyed or when it has no pilot/tactical console, AI core, or drone core remaining
- Fixed **200×200** tile grid per pane
- Loads SOS2 **ThingDef** graphics from `1.6/Defs` and PNGs from `Textures/`
- Draws actual ship part textures (hull, corners, engines, weapons, etc.)
- Vanilla crew/items/furniture skipped
- Bridge/core outlined in yellow
- Color fallback only when a texture file is missing

## Ship format

Reads `SaveOurShip2.ShipDef` XML:

- `symbolTable` + `bigString` (most ships)
- explicit `<parts>` lists when present
