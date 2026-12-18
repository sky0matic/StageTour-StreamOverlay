# Stage Tour Stream Overlay

A BepInEx mod for **STAGE TOUR** (RedOctane, 2026) that writes the current song, score, streak, stars and each player's numbers to text files, for OBS text sources.

Status: v0.1.0 ([changelog](thunderstore/CHANGELOG.md)). Works in game (tested on the Windows build through Proton), including editing the custom text from the Mods screen.

## Built with AI

This mod was built with AI assistance (Claude, through Claude Code): a human developer directs the work and tests it in game; the AI wrote the code and documentation. It is not reviewed line by line by an experienced modder, and is provided as is. See [AI-DISCLAIMER.md](AI-DISCLAIMER.md) for details.

## Use it in OBS

1. Start the game once with the mod, so the files exist. They're in `BepInEx/StreamOverlay/` (with r2modman: Settings → Browse profile folder, then `BepInEx/StreamOverlay/`).
2. In OBS, add a **Text** source: *Text (GDI+)* on Windows, *Text (FreeType 2)* on Linux.
3. Tick **Read from file** (*Text input mode: From file* on Linux), and choose a file such as `title.txt`.
4. Set the font, color and position in OBS. Repeat for each value you want.

OBS rereads files about once a second, so values show up 1 to 2 seconds late.

## Files

| File | Example |
|---|---|
| `title.txt`, `artist.txt`, `album.txt`, `year.txt` | the song |
| `time.txt`, `length.txt`, `time_left.txt` | `1:23` |
| `status.txt` | `Playing` or `Paused` |
| `score.txt`, `streak.txt`, `stars.txt` | `123,456`, `87`, `4` (band totals) |
| `player1_name.txt`, `player1_instrument.txt`, `player1_difficulty.txt` | `Ann`, `Vocals`, `Expert` |
| `player1_score.txt`, `player1_streak.txt`, `player1_multiplier.txt`, `player1_accuracy.txt` | `45,200`, `31`, `4x`, `97.6%` |
| `custom.txt` | your own line, see Settings |

Players 1 to 4 each have their own files. Every file is blank when there's nothing to show.

## Settings

**The easy way:** install [Stage Tour Mod Settings](https://github.com/sky0matic/StageTour-ModSettings) (0.3.0 or later) and change everything in game, from the main menu's **Mods** screen. For the custom text, it lists every value you can insert and shows a preview, so there are no names to remember. It's optional: this mod works the same without it.

**By hand:** edit `BepInEx/config/community.stagetour.streamoverlay.cfg`, created on first launch:

- `Enabled`: turning it off blanks the files
- `PlayerNames`: off leaves the name files blank, for example when playing online with others
- `ClearAfterSeconds` (default 15): how long the final values stay after a finished song
- `CustomFormat` (default `{title} - {artist}`): the text of `custom.txt`. Use any file's name in braces, and `\n` for a new line: `{title} by {artist}\n{score} points`
- `Folder`: write the files somewhere else (applies at the next launch)

## Layout

| Path | What |
|---|---|
| `src/` | Plugin source (C#, BepInEx 6 IL2CPP) |
| `tests/` | Checks of the text output, without the game: `cd tests && dotnet run` |
| `scripts/deploy.sh` | Builds the plugin and copies it into the game, or with `--r2modman` into an r2modman profile |
| `scripts/package.sh` | Builds the Thunderstore zip into `dist/` |
| `thunderstore/` | Thunderstore manifest, icon and player README |
| `docs/` | Research notes |
| `AI-DISCLAIMER.md` | How this mod was built with AI, and what that means for you |

## Build (development)

Needs BepInEx 6 IL2CPP in the game folder, launched once, and the .NET 8 SDK (see [Stage Tour Mic Passthrough's README](https://github.com/sky0matic/StageTour-MicPassthrough#setup-native-linux-build-for-development) for both). Then `scripts/deploy.sh`.

## Notes

- Only reads the game's values. It doesn't touch scoring, saves or online features, but mods in online modes may break the game's terms.
- If the game crashes mid-song, the last values stay in the files until the next launch.

## License

MIT, see [LICENSE](LICENSE).
