# Lilly.AdversaryTileFix

RimWorld 1.7 compatibility fix for the legacy `WorldObject.Tile` call that can throw a `MissingMethodException` while Adversary generates settlement inspect text.

## Symptom

Selecting a settlement in the world/faction view may show an error in the inspect pane:

```
System.MissingMethodException:
Method not found: 'Int32 RimWorld.Planet.WorldObject.get_Tile()'
```

The exception is reported from `AdversaryWorldComponent.InspectLine()` while `GetInspectString()` is building the settlement's inspect text.

## Intended fix

The legacy call expects `WorldObject.Tile` to return an `int`. In RimWorld 1.7, the tile property returns a `PlanetTile`. Code that needs the numeric tile ID should use `worldObject.Tile.tileId`; APIs that accept a `PlanetTile` should receive `worldObject.Tile` directly.

This mod targets the Adversary inspect-text path and does not replace the inspect pane or suppress unrelated exceptions.

## Status

The source/API diagnosis is based on the reported exception and the RimWorld 1.7 API. The patch still needs to be built and tested in-game with the installed Adversary version. No successful in-game verification is claimed.

## Build

Run `Build.bat` from the mod directory. The build expects the RimWorld installation and Harmony 3.0 paths configured in the script.
