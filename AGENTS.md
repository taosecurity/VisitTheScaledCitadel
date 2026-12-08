# Visit the Scaled Citadel: notes for AI assistants

1. **Purpose.** Visit the Scaled Citadel is a Starfield mod (Shattered Space required). It adds a hidden passage outside Dazra's wall that leads into the mod's own copy of the Scaled Citadel, with all five levels open, lifts between them, optional residents and a way out that is always marked. The README describes every feature. This repo is its source. Players install the built zip from https://www.nexusmods.com/starfield/mods/19072 or this repo's Releases page and don't need to build anything.

2. **Layout.**
   - `Scripts/Source/VSC/*.psc` holds the mod's seven Papyrus scripts, which are all its own.
   - `Builder/` holds a C# program (.NET 9, Mutagen 0.54.4 and BuildKit 0.7.0 from nuget.org) that writes `VisitTheScaledCitadel.esm`. It is the only source of the plugin. It reads the game's own Shattered Space records and copies the five Citadel levels into the mod's own cells.
   - `ids.lock.json` fixes the FormIDs of the mod's own records. Never delete it or renumber an entry; remove an entry only together with its record.
   - `refs.lock.json` holds where each persistent object stands, as of the last release. Every build lists the objects that moved. For a release build only, add `"--release"` as a fifth entry of the builder `args` in `sfmod.json`: the build then stops when an object moved since the last release, because saves keep an object's old spot, and otherwise writes itself as the new release baseline.
   - `sfmod.json` is the sf-mod-build project file (plugin name, version, script namespace, builder, zip layout). `build.sh` runs the build.
   - `tools/inspect-dazra.cs` and `tools/inspect-levels.cs` are read-only lookups (`dotnet run <file> -- <Starfield Data folder>`), and `tools/level_maps.py` draws level maps from the builder's `level-maps.json`. The build doesn't need them.

3. **Prerequisites.** The build needs Windows, Starfield on Steam with Shattered Space and the Starfield Creation Kit installed (it provides `Tools\Papyrus Compiler\PapyrusCompiler.exe`, `Tools\Archive2\Archive2.exe` and the game's script sources), the .NET 9 SDK, sf-mod-build 0.5.1 or later (https://github.com/taosecurity/sf-mod-build/releases) on PATH, and Git Bash. sf-mod-check 0.30.0 or later (https://github.com/taosecurity/sf-mod-check/releases) on PATH is optional. With it, the build also runs the gap check and the release check.

4. **Prove the tools are there.** `sf-mod-build --help` prints its usage. `dotnet --list-sdks` lists a 9.0.x SDK (the builder targets .NET 9, so a newer SDK alone isn't enough).

5. **Build.** In Git Bash in the repo folder: `./build.sh`. It writes `dist/VisitTheScaledCitadel.esm`, `dist/VisitTheScaledCitadel - Main.ba2` and `VisitTheScaledCitadel-<version>.zip` in the repo folder. The log is `.build/sf-mod-build.log`, and the builder's copy report (what was kept and dropped from the real levels, and why) is `.build/copy-report.txt`. The build takes a few minutes, because the builder reads all of Starfield's and Shattered Space's records.

6. **Settings.** These environment variables are optional: `SF_MOD_BUILD` (path of sf-mod-build.exe), `SF_MOD_CHECK` (path of sf-mod-check.exe), `GAME_DIR` (the Starfield folder, when it isn't in the default Steam folder).

7. **Exit codes.** `build.sh` exits 0 when the build (and the checks, when sf-mod-check is found) passes, and non-zero at the first step that fails, with the reason on stderr or in the log.

8. **Changing the mod.** Change the scripts or the builder, bump `version` in `sfmod.json` and the `Version:` line in `FEATURES-VisitTheScaledCitadel.md`, copy FEATURES to `README.md` (`build.sh` stops when they differ), add a `CHANGELOG.md` section, and rebuild. The builder passes the version to the controller script, so the log names it. New records go after the existing ones so earlier FormIDs don't move. The plugin must keep editing no vanilla records. Never compile the scripts with `-release`: it strips the `Debug.Trace` log lines.

9. **Limits.** The build reads the game's files and writes inside this folder (`dist/`, `.build/`, the zip, `Builder/bin` and `Builder/obj`, and `refs.lock.json` on a release build). Outside it, `dotnet` downloads its packages from nuget.org into the usual NuGet cache. It uploads nothing. Don't commit built files (`.esm`, `.ba2`, `.pex`, zips) or any game files, and don't share anything sf-mod-build unpacks from the Creation Kit's `ContentResources.zip`: those are Bethesda's scripts.
