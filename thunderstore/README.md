# Stream Overlay

Puts the current song, score, streak, stars and each player's numbers in text files that OBS can show on your stream.

## Install

With r2modman or the Thunderstore app: install, then launch the game through the mod manager.

Manually: install BepInEx 6 IL2CPP (bleeding edge), then put `StageTour.StreamOverlay.dll` in `BepInEx/plugins/StreamOverlay/`.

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

**The easy way:** install [Mod Settings](https://thunderstore.io/c/stage-tour/p/sky0matic/ModSettings/) (0.3.0 or later) and change everything in game, from the main menu's **Mods** screen. For the custom text, it lists every value you can insert and shows a preview, so there are no names to remember. It's optional: this mod works the same without it.

**By hand:** edit `BepInEx/config/community.stagetour.streamoverlay.cfg`, created on first launch:

- `Enabled`: turning it off blanks the files
- `PlayerNames`: off leaves the name files blank, for example when playing online with others
- `ClearAfterSeconds` (default 15): how long the final values stay after a finished song
- `CustomFormat` (default `{title} - {artist}`): the text of `custom.txt`. Use any file's name in braces, and `\n` for a new line: `{title} by {artist}\n{score} points`
- `Folder`: write the files somewhere else (applies at the next launch)

## Notes

- Only reads the game's values, but mods in online modes may break the game's terms.
- Source and issues: [GitHub](https://github.com/sky0matic/StageTour-StreamOverlay). MIT license.

## Built with AI

This mod was built with AI assistance (Claude, through Claude Code): a human developer directs the work and tests it in game; the AI wrote the code and documentation. It is not reviewed line by line by an experienced modder, and is provided as is. See [AI-DISCLAIMER.md](https://github.com/sky0matic/StageTour-StreamOverlay/blob/main/AI-DISCLAIMER.md) for details.
