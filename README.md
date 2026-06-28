# ShipBattleViewerDemo

Self-contained demo of **BattleShip Viewer** with SOS2 ship defs, ThingDefs, and textures.

## Requirements

- Windows x64
- [.NET 8 runtime](https://dotnet.microsoft.com/download/dotnet/8.0)

## Run

Double-click `Run.bat`, or:

```powershell
cd G:\CS\ShipBattleViewerDemo
.\Run.bat
```

Optional ship names (left pane, right pane):

```powershell
.\Run.bat ShuttleSmall CruiserLarge
```

## Layout

| Path | Contents |
|------|----------|
| `App/` | Published `BattleShipViewer.exe` and dependencies |
| `BattleShipViewer/` | C# source |
| `SOS2/Textures/` | Save Our Ship 2 textures |
| `SOS2/1.6/Defs/` | ThingDefs and ship defs |
| `BattleShipViewer.sln` | Visual Studio / dotnet solution |

## Controls

- **Left pane** — **A / Left**: previous ship, **W**: next ship
- **Right pane** — **S**: previous ship, **D / Right**: next ship
- **Z** — start ship battle
- **Esc** — quit

## Info

Assets are from Save Our Ship 2 (SOS2).
As battle viewer contains SOS 2 assets, it inherits the license.
SOS 2 ships are base game resources, however could be mostly loaded without it, as this demo shows.
Portions of the materials used to create this content/mod are trademarks and/or copyrighted works of Ludeon Studios Inc. All rights reserved by Ludeon. This content/mod is not official and is not endorsed by Ludeon.
