# Research notes

## Where the values are

- `RebirthClient.Gameplay.GameplayManager` exists while a song is loaded. `SongEntry` (song info), `_band` (`RebirthCommon.Engine.Band`: total score, streak, stars), `_controllers` (one `PlayerController` per player), `_SongTime_k__BackingField` (microseconds), `_Paused_k__BackingField`, `_songStarted`, `_songEndHandled`.
- `PlayerController.EngineControl.GetStats()` returns `EngineStats`: score, streak, multiplier, notes hit and missed. Accuracy is computed as hit / (hit + missed), which may differ from the results screen.
- `SongInfo.Name`, `Artist` and `Album` are `StringGroup`s; `Original` is the display text.

## Hooks

`GameplayManager.Update` and `GameplayManager.OnDestroy`: no parameters, and each has its own code in the Windows build (checked 2026-12-18 with LibCpp2IL's `MethodsByPtr`). The Windows build merges identical functions, and patching a merged one crashes the game: see Stage Tour Mod Settings' `docs/research.md`.

## OBS text sources (from the obs-studio source)

Both check the file's modification time once a second and load a change on the next check. Both accept UTF-8 without a byte order mark, and empty files. Files are written to a temporary name and renamed, so OBS never reads half a value.
