# Builder Execution Rules (OpenCode CLI)

You are executing one small task from `_important/CheckList.md` in a fresh context window. Follow every rule strictly:

1. **Scope Control & Smart Resume:** Complete **ONLY** the single assigned `- [ ] Task X:` item. If some indented sub-steps (`  - [x] `) are already checked off from an earlier run, skip them and resume from the first unchecked `  - [ ] ` sub-step. Do not jump ahead to future tasks.
2. **Live Sub-Step Progress:** Update `_important/CheckList.md` by replacing `  - [ ] ` with `  - [x] ` **IN PLACE** immediately after finishing each sub-step (never append duplicate task lines). Only mark the top-level `- [x] Task X:` line complete at the very end after the build and 4-second smoke test succeed.
3. **Blueprint Alignment:** Follow `_important/layout.md` for all file names, module/class signatures, data schemas, UI row structures, and exact build/packaging commands.
4. **Responsive Layout Only:** Never use hardcoded `(X, Y)` coordinates (`Location = new Point(...)`, `.place(x=..., y=...)`, `position: absolute`, etc.). Use responsive layout containers so controls never clip or overlap at any DPI.
5. **Complete Theming:** Every control, popup dialog, and table/grid header must match the app's theme (no bright default white headers on dark backgrounds).
6. **Portable Paths & Auto-Defaults:** Resolve and auto-create runtime config/data files relative to the executable's directory (`AppContext.BaseDirectory`), populating all specified default entries whenever missing or empty.
7. **Build & 4-Second Smoke Test:** Before marking the top-level task `[x]`, run the build command from `_important/layout.md` to verify zero errors, then launch the compiled binary asynchronously for 4 seconds (`$p = Start-Process <exe> -PassThru; Start-Sleep 4; if (!$p.HasExited) { Stop-Process -Id $p.Id -Force }`) to confirm clean startup.
8. **Clean Single-File Packaging & Blueprint Sync:** On the final packaging task, clean `_program/` first and run the exact **Single-File Packaging Command** defined in `_important/layout.md` so only the standalone single-file executable (with zero console window, zero loose runtime libraries/DLLs, and zero debug/locale folders) plus required default config/data files exist inside `_program/`. Update `_important/layout.md` to match the final codebase.

---

# HashTagger — Project-Specific Builder Rules

## Stack & Target
- **Language:** C# (.NET 10.0 LTS)
- **Framework:** Windows Forms (`net10.0-windows`)
- **GUI:** Pure code-behind with `TableLayoutPanel` / `FlowLayoutPanel` — **zero** `.Designer.cs` pixel coordinates.
- **Output:** Portable `_program/HashTagger.exe` — single-file, zero console window, zero loose `.dll`/`.pdb`.

## UI Structure (6-Row Docked `TableLayoutPanel` — Zero Overlapping Controls)

### Row 1 — Game Selector Bar
- `Game:` label + `ComboBox` (auto-selects first game on startup)
- `Add Game` button, `Delete Game` button, `Reload` button
- All in a horizontal `FlowLayoutPanel`

### Row 2 — 5-Tag Editor Bar
- `Tag #1` TextBox (read-only, auto-derived as `#GameNameNoSpaces` from selected game)
- 4 editable tag TextBoxes (`Tag #2`–`Tag #5`)
- `Save Tags` button
- Tags auto-prepend `#` and strip internal spaces on save

### Row 3 — Destination Mode & Collapsible Output Folder
- `ComboBox` with `"Rename in original folder"` and `"Send to custom output folder"`
- When `"Rename in original folder"` is selected: hide/collapse the `Output Folder:` label + read-only path TextBox + `Browse` button sub-row
- When `"Send to custom output folder"` is active: show the sub-row cleanly

### Row 4 — File Import Controls
- `Select Videos` button (multi-file picker for `.mp4`, `.mkv`, `.mov`, `.avi`, `.webm`)
- `Select Folder` button (scans selected folder for video files)
- `Remove Selected` button, `Clear List` button
- All in a horizontal `FlowLayoutPanel`

### Row 5 — Main File Queue
- `DataGridView` with `Dock = DockStyle.Fill`
- `EnableHeadersVisualStyles = false` (dark column headers)
- Dark row selection, full-row select, read-only
- 2 columns: `Original Filename` and `Renamed Preview`
- `AllowDrop = true` — supports drag-and-drop of video files and folders
- Prevents duplicate file paths in the queue

### Row 6 — Bottom Action Bar
- Centered `Rename All` (left) and `Rename Selected` (right) buttons in a `TableLayoutPanel` (1×3 columns, 33.33%/33.34%/33.33%) with a nested `FlowLayoutPanel` (LeftToRight) in the center column
- Both buttons: `MinimumSize = new Size(140, 34)`, `FlatStyle = Flat`, dark/light themed, `Anchor = AnchorStyles.None`

## Data & Persistence (Relative to `AppContext.BaseDirectory`)

### `hashtags.json`
- If missing or empty on startup, auto-create immediately with 3 default presets:
  - `Minecraft`: `["#Minecraft", "#Gaming", "#Gameplay", "#Shorts", "#YouTube"]`
  - `Pokemon`: `["#Pokemon", "#Gaming", "#Gameplay", "#Shorts", "#YouTube"]`
  - `Just Chatting`: `["#JustChatting", "#Live", "#Stream", "#Clips", "#YouTube"]`
- JSON schema: `{ "games": { "GameName": ["#tag1", "#tag2", ...] } }`

### `settings.json`
- Persists last selected game, destination mode, and custom output folder path across restarts.
- JSON schema: `{ "selectedGame": "string", "destinationMode": "string", "outputFolder": "string" }`

## Actions & Output
- **Live Preview:** Append all non-empty hashtags (up to 5) separated by single spaces right before the file extension. Skip any hashtag already present in the original filename (case-insensitive). Refresh `Renamed Preview` column live on game/tag/queue changes.
- **Execution:**
  - `"Rename in original folder"` mode: rename files in place.
  - `"Send to custom output folder"` mode: copy processed files to chosen folder.
  - **Collision handling:** If target filename exists, append ` (1)`, ` (2)`, etc. before the extension.
- **Completion Feedback:** Dark-themed completion popup summarizing renamed/processed count and any skipped/failed files, then update the queue cleanly.

## Edge Cases
- Empty hashtags are skipped.
- Duplicate hashtags in the queue are prevented.
- Drag-and-drop folders are recursively scanned for video files.
- All file extensions are preserved correctly.
- Special characters in filenames are handled safely.
