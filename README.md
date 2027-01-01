# HashTagger

A fast, lightweight Windows desktop utility built with **.NET 10 WinForms** for batch-renaming video clips with game-specific hashtags.

## Features
- **Game Profiles (`hashtags.json`):** Store up to 5 reusable `#PascalCase` hashtags per game (`Add Game`, `Delete Game`, `Reload`, `Save Tags`, `Clear Tags`).
- **Find Tags:** Opens a Google search with a ready-made prompt asking for the 5 best hashtags for the selected game (YouTube Shorts / TikTok focused), so you can quickly copy them into the tag boxes.
- **Smart Tag Input & Paste:** Automatically enforces `#PascalCase` formatting, supports multi-tag paste (`#Tag1 #Tag2` or `Tag1, Tag2`), and keeps space-separated phrases as a single `#Tag`.
- **Title-Preserving Batch Rename:** Strips existing `#hashtags` while keeping the rest of the original filename intact (including spaces, punctuation, and `@mentions`) and appends your active tags.
- **Flexible Output Modes:** Rename files in place in their original folder or send renamed files to a custom output folder (with automatic in-place fallback if left blank).
- **Queue & Drag-and-Drop:** Add videos via **Select Videos**, **Select Folder**, or drag-and-drop with a live **Renamed Preview** before clicking **Rename All**.
- **Portable Single-File Executable:** Stores `hashtags.json` and `config.json` right next to `HashTagger.exe` with zero external dependencies.

## Quick Start (Windows x64)
1. Download `HashTagger.exe` (and optionally `hashtags.json`) from the [Releases](../../releases) page into a folder of your choice.
2. Double-click `HashTagger.exe` to launch (if `hashtags.json` is not present, it will be generated automatically with starter games).
3. Select or add a game, customize up to 5 hashtags, add video files or a folder, and click **Rename All**.

## Building From Source
Requires the [.NET 10 SDK](https://microsoft.com) on Windows:

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=none -o _program
```

The standalone executable will be generated at `_program\HashTagger.exe`.
