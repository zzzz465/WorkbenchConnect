# In-game test driver

A helper mod that runs scripted checks inside RimWorld 1.7 and writes `[WCTEST] PASS/FAIL`
lines to `%USERPROFILE%\AppData\LocalLow\Ludeon Studios\RimWorld by Ludeon Studios\Logs\Player.log`.
It quits the game when done (`[WCTEST] DONE passes=N failures=M`).

Phases, carried across save/load by static fields:

1. Fresh quick-test map: link, add, paste while paused, settings, reorder, delete, repetition count,
   repeat cap with an unfinished thing, unlink, select linked, join an existing group. Saves
   `WCTest`, then writes `WCTestPaste` with a last-frame paste and two incomplete older rows.
2. Loads `WCTestPaste`, checks repeat modes and recovery, minifies and destroys members.
   Rewrites `WCTest` into the pre-2.0 layout as `WCTestLegacy` and loads it.
3. Migration of the legacy save, a resave, then real crafting: "Do 4 times" on three linked
   benches with every tailoring colonist must make exactly four shirts, with several benches
   busy at once.

## Running

1. Build the mod, then this project:
   `dotnet build Source/Tools/InGameTestDriver/InGameTestDriver.csproj -c Release`
2. Back up `Config/ModsConfig.xml`, `Prefs.xml` and `Knowledge.xml`.
3. Copy into `RimWorld/Mods`:
   - `WorkbenchConnectDev`: `About`, `Languages`, `1.7`, `LoadFolders.xml` from the repo, with the
     packageId in `About/About.xml` changed to `jungooji.workbenchconnect.dev` (the Workshop copy
     owns the real one) and `PublishedFileId.txt` removed.
   - `WCTestDriver`: the `Mod` folder of this project.
4. Set `ModsConfig.xml` active mods to `brrainz.harmony`, `ludeon.rimworld`,
   `jungooji.workbenchconnect.dev`, `jungooji.wctestdriver`. Do not use `-mod=`; it rewrites the
   mod list.
5. Run `RimWorld.exe -quicktest` and wait for `[WCTEST] DONE`.
6. Restore the three config files, delete both mod folders and the `WCTest*.rws` saves.

For the clipboard regression, also run with Better Workbench Management, Nice Bill Tab and
Everybody Gets One plus its dependencies enabled before the driver. The driver checks their
clipboards, mid-list insertion and a settings-only paste. Each "X per person" copy must keep
the custom people filter without sharing it with another bill. The base run uses "Do until
you have X" and simulates a mod configuring a bill immediately after adding it.
