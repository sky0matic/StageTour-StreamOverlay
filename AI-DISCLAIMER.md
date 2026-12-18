# Built with AI

**Stage Tour Stream Overlay** was built with AI assistance: its code, documentation and research notes were written by Claude (Anthropic), working through Claude Code, under the direction of a human developer.

## How it was made

- The developer sets the goals and design decisions, and tests the mod in the game.
- The AI read the game's decompiled interop assemblies (method signatures and fields only, no game source code), wrote the code and built it. The text output has automated checks that run without the game (`tests/`).

## What this means for you

- The code is not reviewed line by line by an experienced human modder. Bugs may remain. The README's Status line says what has been tested in the game.
- A game update can rename or move the values this mod reads, and the files then stay blank until the mod is updated.
- It is provided as is, with no warranty.
- This mod only reads the game's values and writes text files, but using mods in online modes may break the game's terms.

If you find a problem, please report it with your `BepInEx/LogOutput.log`.
