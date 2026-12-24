- [x] Task 1: Project Scaffold — Minimal Dark-Themed Window Shell + Smoke Test
  - [x] Create `HashTagger/HashTagger.csproj` targeting `net10.0-windows` with `<OutputType>WinExe</OutputType>` and `<UseWindowsForms>true</UseWindowsForms>`.
  - [x] Create `HashTagger/Program.cs` with `Application.Run(new MainForm())`.
  - [x] Create `HashTagger/MainForm.cs` with a 6-row docked `TableLayoutPanel` containing all placeholder controls (labels, buttons, comboboxes, DataGridView) — dark-themed `BackColor`/`ForeColor` on all controls.
  - [x] Build with `dotnet build -c Release` — verify zero errors.
  - [x] Run 4-second smoke test: `$p = Start-Process "$PWD\_program\HashTagger.exe" -PassThru; Start-Sleep 4; if (!$p.HasExited) { Stop-Process -Id $p.Id -Force }` — confirm clean startup with no console window.
  - [x] **Done when:** Build succeeds with zero errors and the 4-second smoke test confirms clean startup with no console window.

- [x] Task 2: Game Selector Bar + Hashtags.json Auto-Default
  - [x] Populate `gameComboBox` with the 3 default game presets from `hashtags.json` on form load.
  - [x] Auto-select the first game in the dropdown on startup.
  - [x] Implement `hashtags.json` auto-creation if missing or empty (relative to `AppContext.BaseDirectory`) with the 3 default presets.
  - [x] Implement `Add Game` button: dark-themed modal input dialog to enter a new game name.
  - [x] Implement `Delete Game` button: dark-themed confirmation dialog to delete the selected game.
  - [x] Implement `Reload` button: re-read `hashtags.json` and refresh the dropdown.
  - [x] Build and run 4-second smoke test — verify game dropdown populates correctly.
  - [x] **Done when:** Game dropdown auto-populates with 3 presets, Add/Delete/Reload buttons work with dark-themed dialogs, and smoke test passes.

- [x] Task 3: 5-Tag Editor Bar + Live Preview Engine
  - [x] Derive `Tag #1` (read-only) as `#GameNameNoSpaces` from the selected game.
  - [x] Populate `Tag #2`–`Tag #5` from the selected game's hashtag array.
  - [x] Implement `Save Tags` button: auto-prepend `#` to tags missing it, strip internal spaces, save back to `hashtags.json`.
  - [x] Implement live preview engine: whenever game, tags, or queue changes, update the `Renamed Preview` column in the DataGridView.
  - [x] Append all non-empty hashtags (up to 5) separated by single spaces right before the file extension.
  - [x] Skip any hashtag already present in the original filename (case-insensitive).
  - [x] Build and run 4-second smoke test — verify tag editing and live preview.
  - [x] **Done when:** Tag #1 auto-derives from game name, Save Tags works with `#` prefix and space stripping, and live preview updates correctly.

- [x] Task 4: Destination Mode + Output Folder Sub-Row
  - [x] Populate `destModeComboBox` with `"Rename in original folder"` and `"Send to custom output folder"`.
  - [x] Persist last selected destination mode and custom output folder path in `settings.json`.
  - [x] When `"Rename in original folder"` is selected: hide/collapse the Output Folder sub-row (label + TextBox + Browse button).
  - [x] When `"Send to custom output folder"` is active: show the Output Folder sub-row cleanly.
  - [x] Implement `Browse` button: dark-themed folder picker dialog to select output folder.
  - [x] Build and run 4-second smoke test — verify destination mode toggle and folder picker.
  - [x] **Done when:** Destination mode toggle shows/hides output folder sub-row, Browse button works, and settings persist across restarts.

- [x] Task 5: File Import Controls + Drag-and-Drop Queue
  - [x] Implement `Select Videos` button: multi-file picker accepting `.mp4`, `.mkv`, `.mov`, `.avi`, `.webm`.
  - [x] Implement `Select Folder` button: scans selected folder recursively for video files.
  - [x] Implement `Remove Selected` button: removes selected rows from the DataGridView.
  - [x] Implement `Clear List` button: clears all rows from the DataGridView.
  - [x] Implement drag-and-drop: `AllowDrop = true` on DataGridView, accepting both video files and folders.
  - [x] Prevent duplicate file paths in the queue.
  - [x] Auto-populate the `Renamed Preview` column for each file on add.
  - [x] Build and run 4-second smoke test — verify file import and drag-and-drop.
  - [x] **Done when:** All import buttons work, drag-and-drop accepts files and folders, duplicates are prevented, and smoke test passes.

- [x] Task 6: Rename Execution + Collision Handling + Completion Popup
  - [x] Implement `Rename Selected` button: renames only the selected rows in the DataGridView.
  - [x] Implement `Rename All` button: renames all rows in the DataGridView.
  - [x] In `"Rename in original folder"` mode: rename files in place.
  - [x] In `"Send to custom output folder"` mode: copy processed files to the chosen folder.
  - [x] Collision handling: if target filename exists, append ` (1)`, ` (2)`, etc. before the extension.
  - [x] Implement dark-themed completion popup summarizing renamed/processed count and any skipped/failed files.
  - [x] Update the queue cleanly after rename operations.
  - [x] Build and run 4-second smoke test — verify rename execution and completion popup.
  - [x] **Done when:** Rename Selected/All work correctly, collision handling appends `(n)`, completion popup shows summary, and smoke test passes.

- [x] Task 7: Clean Packaging + Default Data Verification + Layout.md Sync
  - [x] Clean `_program/`: `Remove-Item -Force -Recurse -Path "_program" -ErrorAction SilentlyContinue`.
  - [x] Run the **Clean Single-File Packaging Command** from `_important/layout.md`:
    ```powershell
    dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=none -p:DebugSymbols=false -p:Win32GenerateMetadataFiles=false -o "_program"
    ```
  - [x] Verify `_program/` contains only `HashTagger.exe` with zero loose `.dll` or `.pdb` files.
  - [x] Run `HashTagger.exe` once to verify default `hashtags.json` and `settings.json` creation on first run.
  - [x] Update `_important/layout.md` to match the final codebase structure.
  - [x] **Done when:** Single-file packaging produces a clean `_program/HashTagger.exe`, default config files are created on first run, and `layout.md` is updated.
