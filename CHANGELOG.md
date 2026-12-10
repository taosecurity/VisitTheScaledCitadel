# Changelog

## [0.7.1] - 2026-12-10

### Fixed

- The hole in the floor in the rooms beyond the Crusader's Hall on the Main Level is closed, and so is a matching gap in a Palace Level maintenance room. The game leaves these holes open for a quest scene and fills them later. The builder meant to keep the game's fill pieces, but its layer filter removed them again, so 0.7.0 had both holes. The builder now keeps them and stops if any of the 14 pieces is missing from the copy. Thank you lostinwhere for the report and image!

## [0.7.0] - 2026-12-08

The first public release, on Nexus Mods (https://www.nexusmods.com/starfield/mods/19072). Earlier versions were test builds that were never posted.

### What's new

- A hidden passage outside Dazra's wall leads into the mod's own copy of the Scaled Citadel. A Pilgrim's Note at the landing pad starts the quest The Hidden Passage and marks the door.
- All five levels are open. Citadel Lifts connect them, and the doors that lead nowhere read Sealed Door.
- You can enter the Vortex pod hall, light it with the Pod Room Lights panel and open the pods, which hold Vortex Phantoms.
- The way out is always marked, and the passage stays open so you can come back any time.
- Settings in Gameplay Options: Early Access to Va'ruun'kai, Give the Pilgrim's Token, The Gateway Endures, Citadel Residents (Friendly, Hostile or none), Fewer Residents and Show Debug Messages (PC only).
- The Pilgrim's Token is a failsafe Aid item. On Va'ruun'kai it begins "The Promised, Broken" when Shattered Space's story hasn't brought you to Dazra.

### Built with

- The plugin is written by the builder in `Builder/` with Mutagen 0.54.4 and BuildKit 0.7.0, and edits no vanilla record.
- This is a release build: `refs.lock.json` is the first release baseline, so a later update that moves a persistent object stops the build.
