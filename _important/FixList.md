# FixList

## 2026-12-26 — Task 75: Horizontally Center Rename Complete Dialog Label and OK Button

- [x] Task 75.1: Set `Dock = DockStyle.Fill` on the inner `TableLayoutPanel` with `ColumnCount = 1` and `ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F))`
- [x] Task 75.2: Keep `RowCount = 2` with `RowStyles` set to `SizeType.AutoSize`, `Anchor = AnchorStyles.None` on both the Label and Button
- [ ] Task 75.3: Build + 4-second HasExited Boot Check + Single-File Packaging

## 2026-12-26 — Task 74: Restore All 5 Tag Boxes in Renamed Preview / Rename All AND Restore Full Rename Complete Popup Text

- [x] Task 74.1: Fix `BuildRenamedPreview()` — remove tag-skipping logic so all 5 non-empty tags append in order
- [x] Task 74.2: Fix `CompletionPopup` summary label — add `AutoSize = true`, `MaximumSize = new Size(420, 0)`, `Anchor = AnchorStyles.None`
- [x] Task 74.3: Build + 4-second HasExited Boot Check + Single-File Packaging

## 2026-12-26 — Task 72: Give Rename Complete Popup Extra Bottom Height So OK Button Is Completely Unclipped

- [x] Task 72.1: Set Dock = DockStyle.None on the outer TableLayoutPanel with AutoSize = true, AutoSizeMode = GrowAndShrink, Padding = new Padding(28, 22, 28, 24)
- [x] Task 72.2: Set MinimumSize = new Size(360, 185) on the Form
- [x] Task 72.3: Keep OK button at Size = new Size(100, 34) with Margin = new Padding(0, 16, 0, 8) in Row 1
- [x] Task 72.4: Build + 4-second HasExited Boot Check + Single-File Packaging

## 2026-12-26 — Task 71: Show File Count and Centered Unclipped OK Button on Rename Complete Popup

- [x] Task 71.1: Remove fixed ClientSize/Height and set AutoSize properties on CompletionPopup
- [x] Task 71.2: Replace TableLayoutPanel with auto-size rows and centered OK button
- [x] Task 71.3: Build + 4-second HasExited Boot Check + Single-File Packaging

## 2026-12-26 — Auto-Fallback to In-Place Rename, Conditional Popup, Centered Dialog Buttons, All 5 Tags in Preview

- [x] Task 69: Auto-Fallback to In-Place Rename When Custom Output Folder Is Empty
  - [x] Task 69.1: In `ExecuteRename()`, detect empty/whitespace `_txtOutputFolder` (outputFolderBox) when dest mode is "Send to custom output folder"
  - [x] Task 69.2: Resolve each file's destination directory to `Path.GetDirectoryName(sourceFilePath)` and rename in place
  - [x] Task 69.3: Only use the custom folder path when `outputFolderBox.Text` is non-empty and the directory exists
- [x] Task 68: Conditional `Rename Successful!` Popup with Centered OK Button
  - [x] Task 68.1: When `skippedCount == 0 && failedCount == 0`, show `"Rename Successful! ({renamedCount} files)"`
  - [x] Task 68.2: When `skippedCount > 0 || failedCount > 0`, show `"Renamed: {renamedCount} | Skipped: {skippedCount} | Errors: {failedCount}"`
  - [x] Task 68.3: Use `TableLayoutPanel` with `AutoSize` rows, centered OK button in Row 1
- [x] Task 67: Center `OK` and `Cancel` in `Add New Game` Dialog
  - [x] Task 67.1: Replace hardcoded `Location` with a responsive `FlowLayoutPanel` for button row
  - [x] Task 67.2: Place both buttons side-by-side in an `AutoSize` bottom row of the dialog
  - [x] Task 67.3: Ensure both buttons are fully visible and centered without clipping

## 2026-12-25 — Unclip Rows, Include All 5 Tags, Center OK Button

- [x] Task 56: Unclip All Control Rows in MainForm (SizeType.AutoSize)
  - [x] Task 56.1: Change `_tagRowLayout` rows 0 & 1 from `SizeType.Percent` to `SizeType.AutoSize`
  - [x] Task 56.2: Change `_mainLayout` rows 0-3 from `SizeType.Percent` to `SizeType.AutoSize`
  - [x] Task 56.3: Add `Padding = new Padding(0, 4, 0, 4)` to all auto-sized rows
  - [x] Task 56.4: Add `Margin = new Padding(0, 10, 0, 4)` to Clear Tags button
  - [x] Task 56.5: Add bottom padding to Output Folder + Browse row
- [x] Task 57: Ensure All 5 Tag Boxes Included in Rename & Preview
  - [x] Task 57.1: Verify `BuildRenamedPreview()` iterates all 5 `_tagBoxes` (0..4)
- [x] Task 58: Auto-Size & Center Rename Complete Dialog OK Button
  - [x] Task 58.1: Set `CompletionPopup` form `AutoSize`, `AutoSizeMode`, `MinimumSize`, `Padding`
  - [x] Task 58.2: Replace `CompletionPopup` layout with 2-row `SizeType.AutoSize` `TableLayoutPanel`
  - [x] Task 58.3: Center OK button with `Size = new Size(100, 34)`, `Margin = new Padding(0, 14, 0, 4)`, `Anchor = AnchorStyles.None`

## 2026-12-25 — Fix Clipped Buttons, Replace Existing Tags, Fix Skipped Count, Darken Queue Box

- [x] Task 50: Build + 4-Second Boot Check + Single-File Packaging
  - [x] Task 50.1: Build succeeded (0 errors)
  - [x] Task 50.2: 4-second HasExited boot check
  - [x] Task 50.3: Clean single-file packaging into `_program/`
- [x] Task 49: Darken DataGridView Empty Area to Match Dark Background
  - [x] Task 49.1: Set `fileGrid.BackgroundColor = Color.FromArgb(30, 30, 30)` and `GridColor = Color.FromArgb(55, 55, 58)` in constructor and `ApplyTheme()`
  - [x] Task 49.2: Build with `dotnet build -c Release`
  - [x] Task 49.3: Run 4-second boot check
  - [x] Task 49.4: Package with clean single-file publish
- [x] Task 48: Fix Clipped Buttons (Clear Tags + Rename All) + Remove Rename Selected
  - [x] Task 48.1: Set TableLayoutPanel rows for Clear Tags and Rename All to `SizeType.AutoSize` with vertical padding
  - [x] Task 48.2: Remove Rename Selected button completely so Rename All is cleanly centered and unclipped
  - [x] Task 48.3: Build with `dotnet build -c Release`
  - [x] Task 48.4: Run 4-second boot check
  - [x] Task 48.5: Package with clean single-file publish
- [x] Task 47: Fix Tag Replacement Logic (Strip Existing #Tags Before Appending)
  - [x] Task 47.1: Strip existing `#...` hashtag tokens from filename before appending new tags
  - [x] Task 47.2: Preserve full title including `w/`, `@mentions`, and all symbols
  - [x] Task 47.3: Build with `dotnet build -c Release`
  - [x] Task 47.4: Run 4-second boot check
  - [x] Task 47.5: Package with clean single-file publish
- [x] Task 46: Fix False Skipped Count + Center OK Button in Completion Popup
  - [x] Task 46.1: Fix rename loop to deduplicate queued paths and skip empty/null rows before counting
  - [x] Task 46.2: Center OK button horizontally with `AutoSize` bottom row and proper padding
  - [x] Task 46.3: Build with `dotnet build -c Release`
  - [x] Task 46.4: Run 4-second boot check
  - [x] Task 46.5: Package with clean single-file publish

## 2026-12-25 — Fix Clear Tags Button Label/Size, Add Centered `Rename All` + `Rename Selected` Bottom Bar, Remove Renamed Files From Queue, Simplify `Rename Complete` Popup, and Darken `DataGridView` Background

- [x] Task 48: Build + 4-Second Boot Check + Single-File Packaging
  - [x] Task 48.1: Build succeeded (0 errors)
  - [x] Task 48.2: 4-second HasExited boot check
  - [x] Task 48.3: Clean single-file packaging into `_program/`
- [x] Task 47: Darken DataGridView Background to Match Main Window
  - [x] Task 47.1: Set `fileGrid.BackgroundColor = Color.FromArgb(30, 30, 30)` and `GridColor = Color.FromArgb(55, 55, 58)` in constructor and `ApplyTheme()`
  - [x] Task 47.2: Build with `dotnet build -c Release`
  - [x] Task 47.3: Run 4-second boot check
  - [x] Task 47.4: Package with clean single-file publish
- [x] Task 46: Simplify Rename Complete Popup to Counts Only
  - [x] Task 46.1: Remove `Skipped Files:` and `Failed Files:` ListView sections from `CompletionPopup`
  - [x] Task 46.2: Keep only summary counts (`Renamed: X | Skipped: Y | Failed: Z`) and centered `OK` button
  - [x] Task 46.3: Size dialog cleanly so nothing clips
  - [x] Task 46.4: Build with `dotnet build -c Release`
  - [x] Task 46.5: Run 4-second boot check
  - [x] Task 46.6: Package with clean single-file publish
- [x] Task 45: Remove Renamed Files From Queue After Rename
  - [x] Task 45.1: After `ExecuteRename` finishes, remove successfully renamed rows from `fileGrid` and backing collection
  - [x] Task 45.2: Only skipped/failed items remain in queue
  - [x] Task 45.3: Build with `dotnet build -c Release`
  - [x] Task 45.4: Run 4-second boot check
  - [x] Task 45.5: Package with clean single-file publish
- [x] Task 44: Center Bottom Action Bar with `Rename All` + `Rename Selected`
  - [x] Task 44.1: Place `Rename All` (left) and `Rename Selected` (right) side-by-side in a centered container (`FlowLayoutPanel` or `TableLayoutPanel`)
  - [x] Task 44.2: Both buttons get matching dark/light styling and `MinimumSize = new Size(140, 34)`
  - [x] Task 44.3: Zero hardcoded `(X, Y)` coordinates
  - [x] Task 44.4: Build with `dotnet build -c Release`
  - [x] Task 44.5: Run 4-second boot check
  - [x] Task 44.6: Package with clean single-file publish
- [x] Task 43: Fix Clear Tags Button Visibility & Sizing
  - [x] Task 43.1: Ensure `Clear Tags` button has `Text = "Clear Tags"`, `AutoSize = true`, `MinimumSize = new Size(110, 32)`, `Padding = new Padding(12, 4, 12, 4)`
  - [x] Task 43.2: Theme `ForeColor` and `BackColor` properly in `ApplyTheme()`
  - [x] Task 43.3: Keep it centered below the 5 tag boxes
  - [x] Task 43.4: Build with `dotnet build -c Release`
  - [x] Task 43.5: Run 4-second boot check
  - [x] Task 43.6: Package with clean single-file publish

## 2026-12-25 — Add Centered `Clear Tags` Button Below the 5 Tag Boxes

- [x] Task 43: Add centered `Clear Tags` button below the 5 tag boxes
  - [x] Task 43.1: Add a third row style to `_tagRowLayout.RowStyles` (row index 2)
  - [x] Task 43.2: Create `Clear Tags` button, add to `_tagRowLayout` at row 2, column 0 with `ColumnSpan = 5`, center-aligned
  - [x] Task 43.3: Wire `Click` event to `OnClearTagsClick` handler
- [x] Task 42: Implement `OnClearTagsClick` handler
  - [x] Task 42.1: Wrap in `_isUpdatingTags` try/finally to suppress reentrant TextChanged
  - [x] Task 42.2: Clear all 5 tag boxes (`_tagBoxes[0]` through `_tagBoxes[4]` set to `""`)
  - [x] Task 42.3: Focus `_tagBoxes[0]`
  - [x] Task 42.4: Refresh `Renamed Preview` (call existing preview refresh logic)
  - [x] Task 42.5: Do NOT save to `hashtags.json` on clear (cleared state remains unsaved)
- [x] Task 1: Build + 4-second Boot Check + Single-File Packaging
  - [x] Task 1.1: Build succeeded (0 errors, 4 pre-existing warnings)
  - [x] Task 1.2: Single-file packaged (116 MB, GUI app stays running — expected)

## 2026-12-25 — Prevent Deleting Text in One Tag Box From Clearing the Other 4 Tag Boxes

- [x] Task 41: Fix `ApplyTagInput` to not clear other boxes when `tags.Count == 0`
  - [x] Task 41.1: Edit `MainForm.cs` — add `tags.Count == 0` branch that only clears the current box instead of falling through to the else branch that clears all 5
  - [x] Task 41.2: Build with `dotnet build -c Release`
  - [x] Task 41.3: Run 4-second boot check
  - [x] Task 41.4: Package with clean single-file publish
  - [x] Task 41.5: Append dated entry to `_important/Changelog.md`

## 2026-12-25 — Fix `ApplyTagInput` Case C Distribution When Pasting into Tag Boxes 2–5

- [x] Task 1: Fix Case C distribution — when `tags.Count == 1` and `boxIndex > 0`, only set `_tagBoxes[boxIndex]` instead of incorrectly overwriting `_tagBoxes[0]`
  - [x] Task 1.1: Edit `MainForm.cs` — separate Case C (single tag, only current box) from Cases A/B (distribute from box 0, clear rest)
  - [x] Task 1.2: Build with `dotnet build -c Release`
  - [x] Task 1.3: Run 4-second boot check
  - [x] Task 1.4: Package with clean single-file publish

## 2026-12-25 — Suppress Native Paste Double-Insert, Fix `ToPascalCase` Word Capitalization & Fix Multi-Tag vs. Single-Tag Paste Across All 5 Boxes

- [x] Task 1: Fix `ToPascalCase` Word Capitalization — Split on non-alphanumeric via `Regex.Split`, capitalize first char of every non-empty token, join with empty string
- [x] Task 2: Intercept Paste Cleanly — In `OnTagBoxKeyDown`, suppress native paste with `e.Handled = true; e.SuppressKeyPress = true` on Ctrl+V / Shift+Insert
- [x] Task 3: Add `ApplyTagInput` Helper — Unified paste handler with Case A (# split), Case B (,/\r/\n split), Case C (spaces-only stays in current box)
- [x] Task 4: Handle Multi-Tag Paste in `OnTagTextChanged` — Detect `#`, `,`, `\r`, `\n` in `TextChanged` when `!_isUpdatingTags`
- [x] Task 5: Build + Boot Check + Package

## 2026-12-25 — Only Split Multi-Tag Paste on `#`, Commas, or Newlines (Spaces-Only Stays in Current Box)

- [x] Task 38: Fix whitespace-only paste to stay in current tag box as single `#PascalCase` tag
  - [x] Task 38.1: Edit `MainForm.cs` — add `_isUpdatingTags` flag to suppress reentrant `TextChanged`/`NormalizeTagBox` during tag distribution
  - [x] Task 38.2: Rewrite `TagBoxKeyDown` — split only on `#`, `,`, or `\n`/`\r`; if text has NO `#`, `,`, or newlines (spaces only), keep it as one tag in current box
  - [x] Task 38.3: Guard `NormalizeTagBox` with `_isUpdatingTags` to prevent reentrant normalization during paste distribution
  - [x] Task 38.4: Build with `dotnet build -c Release`
  - [x] Task 38.5: Run 4-second boot check
  - [x] Task 38.6: Package with clean single-file publish
  - [x] Task 38.7: Append dated entry to `_important/Changelog.md`

## 2026-12-25 — Unconditionally Overwrite `_tagBoxes[0]` on Game Switch

- [x] Task 1: Remove `IsNullOrEmpty` Guard on `_tagBoxes[0]` in `UpdateTagBar()`
  - [x] Task 1.1: Edit `MainForm.cs` — remove the `if (string.IsNullOrEmpty(_tagBoxes[0].Text.Trim()))` guard so `_tagBoxes[0].Text` is always overwritten
  - [x] Task 1.2: Build with `dotnet build -c Release`
  - [x] Task 1.3: Run 4-second boot check
  - [x] Task 1.4: Package with clean single-file publish
  - [x] Task 1.5: Append dated entry to `_important/Changelog.md`

## 2026-12-25 — Fix Tag #1 Always Showing #Minecraft

- [x] Task 32: Fix `UpdateTagBar()` to populate Tag #1 from game's saved tags
  - [x] Task 32.1: Audit `UpdateTagBar()` to find why `_tagBoxes[0]` is stuck on `#Minecraft`
  - [x] Task 32.2: Fix `UpdateTagBar()` to always update Tag #1 from `_gameTags[selectedGame][0]` (or `#GameNameNoSpaces` fallback) when switching games
  - [x] Task 32.3: Verify switching to any game populates `_tagBoxes[0]` through `_tagBoxes[4]` with that game's 5 tags

- [x] Task 31: Build, Smoke Test & Repackage
  - [x] Task 31.1: Close running HashTagger.exe, run dotnet build -c Release (0 errors), and run Clean Single-File Packaging Command into _program/
  - [x] Task 31.2: Run 4-second HasExited boot check on _program/HashTagger.exe and prepend dated entry to _important/Changelog.md

## 2026-12-25 — NormalizeTagBox Crash, Save Tags Confirmation, Native Folder Browser, Video Picker & Drag-Drop, Bare Filenames in Queue

- [x] Task 31: Build, Strict Boot Check & Repackage
  - [x] Task 31.1: Close running HashTagger.exe, run dotnet build -c Release (0 errors), and run Clean Single-File Packaging Command into _program/
  - [x] Task 31.2: Run 4-second HasExited boot check on _program/HashTagger.exe and prepend dated entry to _important/Changelog.md

- [x] Task 30: Display Bare Filenames Only in Queue Columns + Full-Width Dark Grid
  - [x] Task 30.1: Store full file path in row.Tag and display Path.GetFileName() in Original Filename and Renamed Preview columns
  - [x] Task 30.2: Ensure DataGridView Fill mode (FillWeight = 50), dark background (#1E1E1E), and right-aligned Rename Selected / Rename All bar

- [x] Task 29: Fix Select Videos File Picker & Drag-and-Drop
  - [x] Task 29.1: Fix OnSelectVideosClick filter to show all video formats (*.mp4;*.mkv;*.mov;*.avi;*.webm;*.m4v;*.wmv) by default
  - [x] Task 29.2: Wire AllowDrop = true, DragEnter, and DragDrop on MainForm and DataGridView for video files and folders

- [x] Task 28: Direct Native Windows FolderBrowserDialog on Browse (Remove Custom Dialog)
  - [x] Task 28.1: Remove intermediate custom Select Output Folder dialog and open Windows FolderBrowserDialog directly on Browse

- [x] Task 27: Add Save Tags Confirmation Popup
  - [x] Task 27.1: Show confirmation popup after Save Tags persists tags to hashtags.json and refreshes preview

- [x] Task 26: Fix NormalizeTagBox IndexOutOfRangeException & TextChanged Lambda Capture
  - [x] Task 26.1: Capture loop variable locally in MainForm constructor and add bounds check in NormalizeTagBox(int index)
  - [x] Task 26.2: Verify editing/deleting tag text and switching games works with zero exceptions


## 2026-12-25 — Tag #1 Editable, PascalCase New Game, # Enforcement, Dark Grid & Bottom Bar Fix

- [x] Task 24: Build, Smoke Test & Repackage
  - [x] Task 24.1: Close running HashTagger.exe, remove old _program\settings.json if present
  - [x] Task 24.2: Run dotnet build -c Release — verify zero errors
  - [x] Task 24.3: Run Clean Single-File Packaging Command into _program/
  - [x] Task 24.4: Boot check — run HashTagger.exe for 4 seconds, verify it stays running
  - [x] Task 24.5: Verify all tasks in FixList.md marked - [x], update layout.md, prepend dated entry to Changelog.md

- [x] Task 23: Darken Empty DataGridView & Right-Align Bottom Rename Buttons
  - [x] Task 23.1: Set fileGrid.BorderStyle = BorderStyle.None to fully darken empty queue area
  - [x] Task 23.2: Verify bottom rename bar (FlowDirection = RightToLeft, AutoSize = false, height >= 44px)

- [x] Task 22: Strict # Prefix Enforcement on All 5 Tag Boxes
  - [x] Task 22.1: Add NormalizeTagBox method that auto-prepends #, strips spaces, applies ToPascalCase
  - [x] Task 22.2: Wire NormalizeTagBox to TextChanged and Leave events on all 5 tag boxes

- [x] Task 21: Unlock Tag #1 & PascalCase Auto-Tag on New Game
  - [x] Task 21.1: Ensure Tag #1 (_tagBoxes[0]) is 100% editable (ReadOnly = false, Enabled = true)
  - [x] Task 21.2: Fix UpdateTagBar() to only auto-fill Tag #1 when empty (preserve user edits)
  - [x] Task 21.3: Add ToPascalCase helper for new game Tag #1 formatting (#NewGame, #Test)
  - [x] Task 21.4: Fix OnAddGameClick to initialize new game with ["#" + ToPascalCase(gameName), "", "", ""]

## 2026-12-25 — Complete UI Layout, Editable Tags, Searchable Dropdown, config.json, Dark Queue, Native Folder Browser & Centered Delete

- [x] Task 20: Build, Smoke Test & Repackage
  - [x] Task 20.1: Close running HashTagger.exe, remove old _program\settings.json if present
  - [x] Task 20.2: Run dotnet build -c Release — verify zero errors
  - [x] Task 20.3: Run Clean Single-File Packaging Command into _program/
  - [x] Task 20.4: Boot check — run HashTagger.exe for 4 seconds, verify it stays running
  - [x] Task 20.5: Verify all tasks in FixList.md marked - [x], update layout.md, prepend dated entry to Changelog.md

- [x] Task 19: Bottom Rename Bar & Centered Delete Dialog
  - [x] Task 19.1: Rename Selected + Rename All in right-aligned bottom bar (AutoSize = false, height >= 44px, Padding = 8)
  - [x] Task 19.2: Delete confirmation dialog centers Delete/Cancel horizontally in FlowLayoutPanel below confirmation text

- [x] Task 18: File Import, Drag-and-Drop & Full-Width Dark Queue
  - [x] Task 18.1: Select Videos filter shows all video formats (*.mp4;*.mkv;*.mov;*.avi;*.webm;*.m4v;*.wmv)
  - [x] Task 18.2: Drag-and-drop works on MainForm and DataGridView
  - [x] Task 18.3: DataGridView columns use Fill mode (FillWeight = 50), dark theme (bg #1E1E1E, cells #252526, headers #2D2D30)
  - [x] Task 18.4: Display bare filenames only (Path.GetFileName) in columns, full path stored in row.Tag

- [x] Task 17: Destination Mode & Native FolderBrowserDialog
  - [x] Task 17.1: Ensure Destination Mode label + ComboBox unclipped (AutoSize = true, height >= 36px)
  - [x] Task 17.2: Show Output Folder row when "Send to custom output folder" selected, collapse on "Rename in original folder"
  - [x] Task 17.3: Wire Browse to native Windows FolderBrowserDialog

- [x] Task 16: 5-Column Tag Row — Editable, #-Enforced, Smart Paste
  - [x] Task 16.1: Arrange Tag #1–#5 in single-row 5-column TableLayoutPanel (20% each, Dock = Top)
  - [x] Task 16.2: Handle KeyDown (Ctrl+V / Shift+Insert) and TextChanged/Leave across all 5 boxes
  - [x] Task 16.3: Smart paste splits #/comma/newline/whitespace into #PascalCase, populates all 5 boxes
  - [x] Task 16.4: Enforce # on every non-empty tag without overwriting Tag #1 on save
  - [x] Task 16.5: Tighten vertical Padding/Margin between top rows

- [x] Task 15: Top Row — Save Tags Next to Reload & Searchable Game Dropdown
  - [x] Task 15.1: Place Save Tags button on top row right next to Reload (Game: | ComboBox | Add | Delete | Reload | Save Tags)
  - [x] Task 15.2: Configure ComboBox (DropDownStyle = DropDown, AutoCompleteMode = SuggestAppend, AutoCompleteSource = ListItems)
  - [x] Task 15.3: Selecting/adding a game loads all 5 tags, updates preview, saves LastSelectedGame to config.json
  - [x] Task 15.4: Adding new game initializes tags to ["#" + PascalCase(newGame), "", "", "", ""], shows #NewGame in Tag #1

## 2026-12-24 — Startup Crash Recovery & Boot Safety

- [x] Task 14: Fix HashTagger.exe Startup Crash & Add Boot Error Logging
  - [x] Task 14.1: Fix `UpdateTagBar()` array bounds (`for (int i = 0; i < 5; i++)`) so index 5 is never accessed
  - [x] Task 14.2: Add `try/catch` wrapper around `Application.Run(new MainForm())` in `Program.cs` writing `crash.log` next to the executable and showing a startup error dialog
  - [x] Task 14.3: Add `Application.EnableVisualStyles()` and `Application.SetCompatibleTextRenderingDefault(false)` to `Program.cs`
  - [x] Task 14.4: Fix `LoadSettings()` ComboBox selection — changed `SelectedItem` assignment to `SelectedIndex` with `IndexOf` lookup to prevent null reference exceptions when items are empty
  - [x] Task 14.5: Add JSON error handling to `LoadGameList()` and `LoadSettings()` so corrupt JSON falls back cleanly to defaults
  - [x] Task 14.6: Fix DataGridView dark row background (`EnableHeadersVisualStyles = false`, dark headers/cells, `FullRowSelect`)
  - [x] Task 14.7: Fix `DateTime.Now` format specifier in `Program.cs`
  - [x] Task 14.8: Build, smoke test & repackage cleanly

## 2026-12-24 — Smart Multi-Tag PascalCase Paste, ComboBox Fix, Save Tags Relocation & Tighter Spacing

- [x] Task 13: Build, Smoke Test & Repackage
  - [x] Run `dotnet build -c Release` — verify zero errors
  - [x] Run 4-second smoke test — verify clean startup
  - [x] Run Clean Single-File Packaging Command
  - [x] Verify `_program/` contains only `HashTagger.exe` with no loose `.dll`/`.pdb`
  - [x] Update `_important/layout.md` for top bar changes and tighter spacing
  - [x] Update `_important/Changelog.md` with dated entry
  - [x] Mark all tasks in `_important/FixList.md` as `- [x]`

- [x] Task 12: Move Save Tags Next to Reload & Tighten Vertical Spacing
  - [x] Task 12.1: Move Save Tags button from Row 2 (tag editor) to Row 1 (game selector bar), after Reload
  - [x] Task 12.2: Remove the duplicate Save Tags button from Row 2
  - [x] Task 12.3: Tighten row heights from 15/15/15/10/35/10 to 10/12/10/8/55/5
  - [x] Task 12.4: Verify top bar has Game | ComboBox | Add | Delete | Reload | Save Tags
  - [x] Task 12.5: Verify vertical spacing is compact with no wasted gaps

- [x] Task 11: Fix Game Selector ComboBox
  - [x] Task 11.1: Remove broken `OnGameTextChanged` that manually cleared/replicated ComboBox items during TextChanged
  - [x] Task 11.2: Add `AutoCompleteMode.SuggestAppend` + `AutoCompleteSource.ListItems` to gameComboBox for native type-to-filter
  - [x] Task 11.3: Verify clicking dropdown arrow reliably selects a game and loads its 5 tags

- [x] Task 10: Smart Multi-Tag Paste & PascalCase Formatting
  - [x] Task 10.1: Add `ToPascalCase` helper that splits on non-alphanumeric chars, capitalizes first letter of each word, concatenates
  - [x] Task 10.2: Rewrite `OnTagTextChanged` with three-mode smart parsing — `#`-delimited → split on `#`, comma/newline → split on `,`/`\n`, whitespace → split on spaces, all applying `ToPascalCase`
  - [x] Task 10.3: Verify pasting `#Tag1 #The Tag #tag3` normalizes to `#Tag1`, `#TheTag`, `#Tag3`
  - [x] Task 10.4: Verify pasting `Game Name, Tag 2, The Tag` normalizes to `#GameName`, `#Tag2`, `#TheTag`
  - [x] Task 10.5: Verify single-tag typing still works smoothly without stripping spaces mid-typing

## 2026-12-24 — 5-Column Tag Layout, Editable `#`-Enforced Tags, Searchable Dropdown & `config.json`

- [x] Task 9: 5-Column Tag Layout, Editable `#`-Enforced Tags, Type-to-Filter Game Dropdown, `config.json` Rename, Filenames-Only Queue & Native Folder Browser
  - [x] Task 9.1: 5-Column Stacked Tag Layout — single-row 5-column TableLayoutPanel
  - [x] Task 9.2: Editable `Tag #1` & Strict `#` Enforcement on All 5 Tags
  - [x] Task 9.3: Rename `settings.json` → `config.json`, Type-to-Filter Game ComboBox, Remember Last Selected Game
  - [x] Task 9.4: Filenames Only in Queue — display `Path.GetFileName()` in both columns
  - [x] Task 9.5: Native Windows Folder Picker on `Browse` — replace custom `FolderPickerDialog`
  - [x] Task 9.6: Build, Smoke Test & Repackage

- [x] Task 8: Update Default 43-Game `hashtags.json` Presets
  - [x] Replace the 3-game default preset list in `EnsureHashtagsFile()` with the full 43-game preset dictionary
  - [x] Kill any running `HashTagger.exe` in `_program/`
  - [x] Run `dotnet build -c Release` — verify zero errors
  - [x] Run 4-second smoke test — verify clean startup
  - [x] Run Clean Single-File Packaging Command (delete old `_program/hashtags.json` first)
  - [x] Update `_important/Changelog.md` with dated entry
  - [x] Mark all tasks in `_important/FixList.md` as `- [x]`

## 2026-12-24 — Initial Video Picker, Drag-and-Drop, Queue & Tag Fixes

- [x] Task 7: Build, Smoke Test & Repackage
  - [x] Kill any running `HashTagger.exe` in `_program/`
  - [x] Run `dotnet build -c Release` — verify zero errors
  - [x] Run 4-second smoke test — verify clean startup
  - [x] Run Clean Single-File Packaging Command
  - [x] Verify `_program/` contains only `HashTagger.exe` with no loose `.dll`/`.pdb`
  - [x] Update `_important/layout.md` if any new file/method/control was added
  - [x] Update `_important/Changelog.md` with dated entry
  - [x] Mark all tasks in `_important/FixList.md` as `- [x]`

- [x] Task 6: Fix Tag Row Wrapping with TableLayoutPanel
  - [x] Replace Row 2's `FlowLayoutPanel` with a `TableLayoutPanel` (2 rows × 6 columns)
  - [x] Row A: all 5 tag label+box pairs + Save Tags button in a single row
  - [x] Ensure `Tag #4:` label doesn't wrap onto a second line
  - [x] Verify all tag controls fit neatly without awkward wrapping

- [x] Task 5: Smart Multi-Tag Paste & Auto-Fill
  - [x] Add `TextChanged` handler to tag boxes 2-5 that splits input on whitespace/newlines/commas
  - [x] Normalize each token with a single `#` prefix, strip invalid characters
  - [x] Auto-populate Tag #2 through Tag #5 from the split tokens
  - [x] Update live preview after auto-fill
  - [x] Verify pasting `"one two three four five"` or `"one\ntwo\nthree\nfour\nfive"` auto-distributes tags

- [x] Task 4: Auto-Select New Game After Add
  - [x] In `OnAddGameClick`, after `LoadGameList()`, set `gameComboBox.SelectedItem` to the newly added game name
  - [x] Verify the dropdown switches to the new game and Tag #1 updates immediately

- [x] Task 3: Fix DataGridView Queue Readability & Dark Theme
  - [x] Set `AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill` on the DataGridView
  - [x] Set `FillWeight = 50` on both columns
  - [x] Fix dark theme colors: background `#1E1E1E`, cells `#252526`, headers `#2D2D30`
  - [x] Store full path in `row.Tag` and display only `Path.GetFileName()` in columns
  - [x] Verify columns span full width and filenames are readable

- [x] Task 2: Fix Drag-and-Drop for Video Files & Folders
  - [x] Add `DataFormats.FileDrop` check in `FileGridDragEnter`
  - [x] Add `DataFormats.FileDrop` handling in `FileGridDragDrop` to extract file paths from dropped files and folders
  - [x] Verify drag-and-drop works for both video files and folders containing video files

- [x] Task 1: Fix `Select Videos` File Picker Filter
  - [x] Update `OnSelectVideosClick` to use proper multi-select filter: `"Video Files (*.mp4;*.mkv;*.mov;*.avi;*.webm;*.m4v;*.wmv)|*.mp4;*.mkv;*.mov;*.avi;*.webm;*.m4v;*.wmv|All Files (*.*)|*.*"`
  - [x] Verify filter shows all supported video formats by default

