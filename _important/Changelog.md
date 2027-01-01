# Changelog

## 2027-01-01 — Find Tags: Exact AI-Prompt Search Query + Remove Post-Launch Popup

- **Exact Search Query** — `OnFindTagsClick` now searches Google for the full prompt: `Find the 5 best hashtags for a youtube short or tiktok video for the game {selectedGame}. Only reply with the 5 hashtags in this format #Tag1 #Tag2 #Tag3 #Tag4 #Tag5` (URL-encoded), replacing the previous short `best hashtags for ...` query.
- **Removed Reminder Popup** — Clicking `Find Tags` now only opens the browser; the info popup shown after launching the search was removed. The error popup (browser launch failure) and the "select a game first" popup remain.
- **Build & Package Verified** — Published to `_program\HashTagger.exe` with the standard single-file command; boot check passed.

## 2027-01-01 — Add Find Tags Button (Google Search Helper)

- **Added `Find Tags` Button** — New button placed next to `Clear Tags` below the 5 tag boxes. Both buttons now live in a centered `FlowLayoutPanel` (`tagButtonRow`, `ColumnSpan = 5`) in row 2 of `_tagRowLayout`, keeping the existing sizing/styling (`AutoSize`, `MinimumSize = new Size(110, 32)`, dark theme colors).
- **`OnFindTagsClick` Handler** — Opens the default browser to a Google search for `best hashtags for {selectedGame} youtube shorts` (URL-encoded) using the game selected in `gameComboBox`. Shows an info popup if no game is selected, and a reminder popup after launching the search to copy the top 5 hashtags into the tag boxes and click `Save Tags`. No API keys or internet integration inside the app — zero dependencies.
- **Theming** — `ApplyTheme()` now themes both `clearTagsBtn` and `findTagsBtn` after `ApplyDarkTheme()` overrides colors.
- **Build Verified** — `dotnet build HashTagger/HashTagger.csproj -c Release` succeeded with zero errors (4 pre-existing nullable-reference warnings, unchanged).

## 2026-12-26 — Task 74: Restore All 5 Tag Boxes in Renamed Preview / Rename All AND Restore Full Rename Complete Popup Text

- **Restored All 5 Tags in `BuildRenamedPreview()`** — Removed the tag-skipping logic that filtered out hashtags already present in the original filename. Now all 5 non-empty tag boxes (`_tagBoxes[0]` through `_tagBoxes[4]`) append in order to the renamed preview (e.g., `1 #Minecraft #Gaming #Gameplay #Shorts #YouTube.mp4`).
- **Unclipped `Rename Successful!` Label in `CompletionPopup`** — Changed the summary label from `Dock = DockStyle.Fill` to `AutoSize = true`, `MaximumSize = new Size(420, 0)`, and `Anchor = AnchorStyles.None` so the full text `"Rename Successful! (X files)"` renders centered and unclipped.
- **Build & Boot Verified** — `dotnet build HashTagger/HashTagger.csproj -c Release` succeeded with zero errors (4 pre-existing nullable-reference warnings). 4-second HasExited boot check passed — HashTagger.exe launched cleanly and was terminated cleanly. Clean single-file packaging produced `_program/HashTagger.exe`.

## 2026-12-26 — Task 72: Give Rename Complete Popup Extra Bottom Height So OK Button Is Completely Unclipped

- **Set Dock = DockStyle.None on CompletionPopup TableLayoutPanel** — Changed the outer `TableLayoutPanel` from `Dock = DockStyle.Fill` to `Dock = DockStyle.None` with `AutoSize = true`, `AutoSizeMode = AutoSizeMode.GrowAndShrink`, and `Padding = new Padding(28, 22, 28, 24)` so WinForms `Form.AutoSize` can grow vertically past its initial `ClientSize` height.
- **Increased Form MinimumSize** — Set `MinimumSize = new Size(360, 185)` on the `CompletionPopup` form for extra bottom height.
- **Increased OK Button Bottom Margin** — Changed the OK button margin from `Padding(0, 14, 0, 4)` to `Padding(0, 16, 0, 8)` so all 4 borders have generous dark padding and the button is 100% unclipped.
- **Build & Boot Verified** — `dotnet build HashTagger/HashTagger.csproj -c Release` succeeded with zero errors (4 pre-existing nullable-reference warnings). 4-second HasExited boot check passed — HashTagger.exe launched cleanly and was terminated cleanly. Clean single-file packaging produced `_program/HashTagger.exe`.

## 2026-12-26 — Task 71: Show File Count and Centered Unclipped OK Button on Rename Complete Popup

- **Increased MinimumSize and Padding on CompletionPopup** — Set `MinimumSize = new Size(340, 150)` and `Padding = new Padding(24, 20, 24, 20)` so the Rename Complete dialog has more breathing room and the file count label + centered OK button are fully visible without clipping.
- **Build & Boot Verified** — `dotnet build HashTagger/HashTagger.csproj -c Release` succeeded with zero errors (4 pre-existing nullable-reference warnings). 4-second HasExited boot check passed — HashTagger.exe launched cleanly and was terminated cleanly. Clean single-file packaging produced `_program/HashTagger.exe`.

## 2026-12-26 — Tasks 69-67: Empty Folder Auto-Fallback, Conditional Popup, Centered Dialog Buttons

- **Task 69: Auto-Fallback to In-Place Rename When Custom Output Folder Is Empty** — In `ExecuteRename()`, when `Destination Mode` is `"Send to custom output folder"` and `_txtOutputFolder.Text` is blank or whitespace, each file's destination directory now falls back to its own source folder (`Path.GetDirectoryName(sourceFilePath)`), renaming the file in place instead of skipping it. The custom folder path is only used when `_txtOutputFolder.Text` is non-empty and the directory exists.
- **Task 68: Conditional `Rename Successful!` Popup** — When `skippedCount == 0 && failedCount == 0`, the popup now shows `"Rename Successful! ({count} files)"` instead of the generic `"Renamed: X | Skipped: Y | Failed: Z"`. When there are skipped or errored files, it shows the counts conditionally (e.g., `"Renamed: 2 | Skipped: 1"`). The popup uses a 2-row `TableLayoutPanel` with `AutoSize` rows and a centered OK button.
- **Task 67: Centered OK/Cancel in Add New Game Dialog** — Replaced hardcoded `Location = new Point(...)` coordinates with a responsive `FlowLayoutPanel` for the button row. Both OK and Cancel buttons are now side-by-side in an `AutoSize` bottom row of the dialog, fully visible and centered without clipping.
- **Build & Boot Verified** — `dotnet build HashTagger/HashTagger.csproj -c Release` succeeded with zero errors (4 pre-existing nullable-reference warnings). 4-second HasExited boot check passed — HashTagger.exe launched cleanly, stayed running for 5 seconds, and was terminated cleanly.

## 2026-12-25 — Task 58: Auto-Size & Center Rename Complete Dialog OK Button

- **Added Form Auto-Size Properties** — Set `AutoSize = true`, `AutoSizeMode = AutoSizeMode.GrowAndShrink`, `MinimumSize = new Size(250, 100)`, and `Padding = new Padding(10)` on `CompletionPopup` so the dialog auto-sizes to fit its content without clipping on any DPI or screen size. Removed hardcoded `Size` to let the auto-size system handle sizing.
- **Replaced 3-Row Percent Layout with 2-Row Auto-Size Layout** — Changed `CompletionPopup`'s `TableLayoutPanel` from 3 rows with `SizeType.Percent` sizing to 2 rows with `SizeType.AutoSize` sizing. Removed the spacer row (now unnecessary), so the dialog tightly fits the summary label and OK button.
- **Centered OK Button** — Set `Size = new Size(100, 34)`, `Margin = new Padding(0, 14, 0, 4)`, and `Anchor = AnchorStyles.None` on the OK button. The button is placed directly in the auto-size bottom row of the 2-row `TableLayoutPanel`, keeping it centered and unclipped.
- **Build & Boot Verified** — `dotnet build HashTagger/HashTagger.csproj -c Release` succeeded with zero errors (4 pre-existing warnings). Clean single-file packaging produced `_program/HashTagger.exe`. 4-second HasExited boot check passed — HashTagger.exe launched cleanly, stayed running for 4 seconds, and was terminated cleanly.

## 2026-12-25 — Task 57: Ensure All 5 Tag Boxes Included in Rename & Preview

- **Verified `BuildRenamedPreview()` Iterates All 5 Tag Boxes** — The method collects tags from `_tagBoxes[0]` through `_tagBoxes[4]` via `for (int i = 0; i < 5; i++)`, correctly including all 5 tag inputs in the live preview and rename operations. Each non-empty tag from every box is appended to the renamed preview, and `ExecuteRename` uses this preview for actual file operations. All 5 tags are properly included — no hardcoded index limits or skipped boxes.
- **Build & Boot Verified** — `dotnet build HashTagger/HashTagger.csproj -c Release` succeeded with zero errors. 4-second HasExited boot check passed — HashTagger.exe launched cleanly, stayed running for 4 seconds, and was terminated cleanly.

## 2026-12-25 — Task 56: Unclip All Control Rows in MainForm (SizeType.AutoSize)

## 2026-12-25 — Task 56: Unclip All Control Rows in MainForm (SizeType.AutoSize)

- **Unclipped `_tagRowLayout` Rows 0 & 1** — Changed rows 0 (labels) and 1 (text boxes) from `SizeType.Percent` to `SizeType.AutoSize` so they shrink to fit their content without clipping. Padding tightened to `Padding = new Padding(4, 4, 4, 4)` for vertical breathing room.
- **Unclipped `_mainLayout` Rows 0–3** — Changed rows 0 (Game Selector), 1 (Tag Editor), 2 (Destination Mode), and 3 (File Import) from `SizeType.Percent` to `SizeType.AutoSize` so each row auto-sizes to its content height, preventing clipping at any window size or DPI.
- **Added Vertical Padding to Auto-Sized Rows** — Applied `Padding = new Padding(5, 4, 5, 4)` to row containers (row1, row3, row4) and `Padding = new Padding(4, 4, 4, 4)` to `_tagRowLayout` for consistent 4px top/bottom spacing across all auto-sized rows.
- **Added Margin to Clear Tags Button** — Added `Margin = new Padding(0, 10, 0, 4)` to push the Clear Tags button 10px below the tag boxes, preventing visual overlap.
- **Added Bottom Padding to Output Folder Row** — Changed `outputFolderRow` padding from `Padding(2)` to `Padding(2, 2, 2, 4)` to add 4px bottom spacing, preventing the Browse button from clipping against the DataGridView.
- **Build & Boot Verified** — `dotnet build HashTagger/HashTagger.csproj -c Release` succeeded with zero errors (4 pre-existing nullable-reference warnings). 4-second HasExited boot check passed — HashTagger.exe launched cleanly, stayed running for 4 seconds, and was terminated cleanly. No crash, no startup error.

## 2026-12-25 — Task 50: Build + 4-Second Boot Check + Single-File Packaging

- **Build Verified** — `dotnet build HashTagger/HashTagger.csproj -c Release` succeeded with zero errors (4 pre-existing nullable-reference warnings).
- **4-Second HasExited Boot Check Passed** — `_program/HashTagger.exe` launched cleanly, stayed running for the full 4-second verification window, and was terminated cleanly. No crash, no startup error, no `crash.log` produced.
- **Clean Single-File Packaging** — `dotnet publish` with `-p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=none -p:DebugSymbols=false -p:Win32GenerateMetadataFiles=false` produced `_program/HashTagger.exe` with zero loose `.dll`, `.pdb`, or localization subfolders. Only the standalone executable exists in `_program/`.

## 2026-12-25 — Task 48: Fix Clipped Buttons (Clear Tags + Rename All) + Remove Rename Selected

- **Fixed Clipped Clear Tags Button** — Changed `_tagRowLayout` row 2 (Clear Tags) from `SizeType.Percent, Height = 35` to `SizeType.AutoSize` and removed the fixed `Height = 72` constraint. Added `MinimumSize = new Size(0, 72)` and `Padding = new Padding(4, 2, 4, 2)` for vertical breathing room. The Clear Tags button now renders fully without clipping.
- **Fixed Clipped Rename All Button** — Changed `_mainLayout` row 5 (bottom bar) from `SizeType.Percent, Height = 10` to `SizeType.AutoSize` and `row6` row 0 from `SizeType.Percent, Height = 100` to `SizeType.AutoSize`. The bottom bar now auto-sizes to fit its content regardless of window dimensions.
- **Removed Rename Selected Button** — Eliminated the `Rename Selected` button from the bottom action bar, the `OnRenameSelectedClick` handler, the `OnRemoveSelectedClick` handler, and the "Remove Selected" button from Row 4. The "Rename All" button is now cleanly centered in the bottom bar using a 3-column `TableLayoutPanel` button panel with `ColumnSpan = 3`.
- **Verified** — `dotnet build HashTagger/HashTagger.csproj -c Release` succeeded with zero errors (4 pre-existing warnings). Clean single-file packaging produced `_program/HashTagger.exe` (116 MB, single-file, zero loose `.dll`/`.pdb`). 4-second boot check passed (app stayed running, no crash).

## 2026-12-25 — Task 47: Fix Tag Replacement Logic (Strip Existing #Tags Before Appending)

- **Stripped Existing `#...` Hashtag Tokens From Filename** — Added `Regex.Replace(fileNameWithoutExt, @"#[A-Za-z0-9]+", "")` in `BuildRenamedPreview()` to remove all existing hashtag tokens (e.g., `#Minecraft`, `#Gaming`) from the filename base before appending new tags. This prevents old hashtags from persisting in the renamed preview.
- **Preserved Full Title Integrity** — The regex only matches `#` followed by alphanumeric characters (PascalCase tags), leaving all other filename content untouched: `w/`, `@mentions`, special characters, spaces, and punctuation are all preserved.
- **Cleaned Up Trailing Spaces** — Added `strippedFilename.TrimEnd()` after regex replacement to remove any trailing spaces left by hashtag removal, producing clean preview output.
- **Verified** — `dotnet build HashTagger/HashTagger.csproj -c Release` succeeded with zero errors (4 pre-existing warnings). Clean single-file packaging produced `_program/HashTagger.exe`. 4-second boot check passed (app stayed running, no crash).

## 2026-12-25 — Task 46: Fix False Skipped Count + Center OK Button in Completion Popup

- **Fixed False Skipped Count** — The `ExecuteRename` loop now deduplicates queued paths using a `HashSet<string>` (case-insensitive) before processing, preventing duplicate rows from inflating the skipped count. Empty/null path rows are skipped silently without incrementing `skippedCount`, so only genuinely missing or inaccessible files are counted as skipped.
- **Centered OK Button in Completion Popup** — Replaced the `FlowLayoutPanel` button panel with a 3-column `TableLayoutPanel` (33.33% / 33.34% / 33.33%) and placed the `OK` button in the center column with `Anchor = AnchorStyles.None`. The button now stays horizontally centered regardless of dialog width.
- **Build & Boot Verified** — `dotnet build -c Release` succeeded with zero errors (4 pre-existing warnings). Clean single-file packaging produced `_program/HashTagger.exe`. 4-second boot check passed (app stayed running, no crash).

## 2026-12-25 — Task 48: Build + 4-Second Boot Check + Single-File Packaging — Final Packaging Complete

- **Build Verified** — `dotnet build HashTagger/HashTagger.csproj -c Release` succeeded with zero errors (4 pre-existing nullable-reference warnings).
- **4-Second HasExited Boot Check Passed** — `_program/HashTagger.exe` launched cleanly, stayed running for the full 4-second verification window, and was terminated cleanly. No crash, no startup error, no `crash.log` produced.
- **Clean Single-File Packaging** — `dotnet publish` with `-p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=none -p:DebugSymbols=false -p:Win32GenerateMetadataFiles=false` produced `_program/HashTagger.exe` with zero loose `.dll`, `.pdb`, or localization subfolders. Only the standalone executable exists in `_program/`.
- **All Tasks Complete** — Every task from Task 1 through Task 48 is now marked `- [x]` in `_important/FixList.md`. This entry documents the final packaging verification that closes out the entire task list.

## 2026-12-25 — Darken DataGridView Background to Match Main Window

- **Added `GridColor = Color.FromArgb(55, 55, 58)`** — Set `GridColor` on the `fileGrid` DataGridView in both the constructor and `ApplyTheme()` to remove the default bright white grid lines, matching the dark theme (`#1E1E1E` background) of the main window.
- **Verified Dark Theme Consistency** — `dotnet build -c Release` succeeded with zero errors (4 pre-existing warnings). 4-second boot check passed (app stayed running, no crash). Clean single-file packaging produced `_program/HashTagger.exe` with zero loose `.dll`/`.pdb` files.

## 2026-12-25 — Simplify Rename Complete Popup to Counts Only

- **Removed Skipped/Failed File Lists** — Eliminated `Skipped Files:` label and `ListView`, and `Failed Files:` label and `ListView` from `CompletionPopup`. The popup now shows only summary counts (`Renamed: X | Skipped: Y | Failed: Z`) and a centered `OK` button.
- **Responsive Layout** — Replaced all hardcoded `(X, Y)` coordinates with a `TableLayoutPanel` (3 rows × 1 column) using `Dock = Fill` and proportional row sizing (`50% / 30% / 50%`). Summary label centered via `Dock = Fill` + `TextAlign = MiddleCenter`. OK button centered in a `FlowLayoutPanel` with `Dock = Fill`.
- **Dialog Sized Cleanly** — Dialog size reduced from `450×300` to `420×170` to fit the simplified content without clipping.
- **Build & Boot Verified** — `dotnet build -c Release` succeeded with zero errors (4 pre-existing warnings). Clean single-file packaging produced `_program/HashTagger.exe`. 4-second boot check passed (app stayed running, no crash).

## 2026-12-25 — Remove Renamed Files From Queue After Rename

- **Removed Successfully Renamed Rows From Queue** — After `ExecuteRename` completes, rows for files that were successfully renamed (both "Rename in original folder" and "Send to custom output folder" modes) are now removed from the `fileGrid` DataGridView. Only rows for skipped/failed files remain in the queue, so the queue automatically shrinks to show only items that need attention.
- **`successfullyRenamedRows` Tracking** — New `List<DataGridViewRow>` tracks which rows were successfully renamed during the first loop iteration. After path updates and before showing the popup, those rows are collected into a removal list and removed from the grid via `fileGrid.Rows.Remove()`.
- **Build & Boot Verified** — `dotnet build -c Release` succeeded with zero errors (4 pre-existing warnings). Clean single-file packaging produced `_program/HashTagger.exe` (116MB). 4-second boot check passed (app stayed running, no crash).

## 2026-12-25 — Center Bottom Action Bar with `Rename All` + `Rename Selected`

- **Centered Bottom Bar** — Replaced right-aligned `FlowLayoutPanel` (Row 6) with a centered `TableLayoutPanel` (1-row × 3-column) using proportional column widths (33.33% / 33.34% / 33.33%). The button panel (`FlowLayoutPanel`, `FlowDirection = LeftToRight`) is placed in the center column and auto-centers horizontally regardless of window width.
- **Button Styling** — Both `Rename All` (left) and `Rename Selected` (right) use `MinimumSize = new Size(140, 34)`, `Size = new Size(140, 34)`, `FlatStyle = Flat`, `BackColor = #323232`, `ForeColor = #FFFFFF`, `TextAlign = MiddleCenter`, and `Anchor = AnchorStyles.None` for consistent dark/light theme appearance.
- **Zero Hardcoded Coordinates** — All positioning uses responsive containers (`TableLayoutPanel` + `FlowLayoutPanel`) with proportional sizing and `AnchorStyles.None` — no `(X, Y)` pixel coordinates.
- **Build & Boot Verified** — `dotnet build -c Release` succeeded with zero errors (4 pre-existing warnings). Clean single-file packaging produced `_program/HashTagger.exe`. 4-second boot check passed (app stayed running, no crash).

## 2026-12-25 — Fix Clear Tags Button Visibility & Sizing

- **Fixed `_tagRowLayout.RowCount`** — Changed from `2` to `3` so the third row (index 2) for the Clear Tags button is properly recognized by the TableLayoutPanel.
- **Added `ColumnSpan = 5`** — Clear Tags button now spans all 5 columns via `_tagRowLayout.SetColumnSpan(clearTagsBtn, 5)`, keeping it centered below the tag boxes.
- **Applied proper sizing** — Clear Tags button now uses `AutoSize = true`, `MinimumSize = new Size(110, 32)`, and `Padding = new Padding(12, 4, 12, 4)` for consistent visibility across DPIs.
- **Added `ApplyTheme()` method** — Ensures `ForeColor` and `BackColor` are properly themed on the Clear Tags button after `ApplyDarkTheme()` recursively overrides control colors. Button uses `BackColor = Color.FromArgb(50, 50, 50)` and `ForeColor = Color.White`.
- **Build & Boot Verified** — `dotnet build -c Release` succeeded with zero errors (4 pre-existing warnings). Clean single-file packaging produced `_program/HashTagger.exe`. 4-second boot check passed.

## 2026-12-25 — Add Centered `Clear Tags` Button Below the 5 Tag Boxes

- **Added `Clear Tags` Button** — New button centered beneath the 5 tag boxes (`Tag #1`–`Tag #5`), styled consistently with the active dark/light theme. Spans all 5 columns via `ColumnSpan = 5` on a `TableLayoutPanel` row.
- **`OnClearTagsClick` Handler** — Clicking `Clear Tags` wraps in `_isUpdatingTags` try/finally to suppress reentrant `TextChanged` events, clears all 5 tag boxes to `""`, focuses `_tagBoxes[0]`, and refreshes the `Renamed Preview`. Does NOT save to `hashtags.json` — cleared state remains unsaved until user clicks `Save Tags`.
- **Build & Boot Verified** — `dotnet build -c Release` succeeded with zero errors (4 pre-existing warnings). Clean single-file packaging produced `_program/HashTagger.exe` (116MB).

## 2026-12-25 — Prevent Deleting Text in One Tag Box From Clearing the Other 4 Tag Boxes

- **Fixed `ApplyTagInput` Empty Input Bug** — When deleting or backspacing all characters in a single tag box (e.g., clearing `Tag #4`), `ApplyTagInput` previously fell through to the else branch that cleared all 5 boxes. Added `tags.Count == 0` branch that only clears the current box (`_tagBoxes[boxIndex].Text = ""`) and leaves the other 4 boxes untouched.
- **Verified Isolated Deletion** — Deleting text in any individual box (`Tag #1`–`Tag #5`) now only affects that single box, preserving all other tag boxes. Multi-tag paste (Cases A/B with `#`, `,`, `\r`, `\n`) still distributes and clears remaining boxes as expected.
- **Build & Boot Verified** — `dotnet build -c Release` succeeded with zero errors (4 pre-existing warnings). Clean single-file packaging produced `_program/HashTagger.exe` (116MB). 4-second boot check passed.

## 2026-12-25 — Fix `ApplyTagInput` Case C Distribution When Pasting into Tag Boxes 2–5

- **Fixed Case C Distribution Bug** — When pasting space-only text (e.g., `"Tag1 Tag2 Tag3 Tag4 Tag5"`) into Tag #2 through Tag #5, the previous logic incorrectly overwrote `_tagBoxes[0]` instead of only setting the current box. Rewrote distribution: `tags.Count == 1` → only set `_tagBoxes[boxIndex]`; otherwise distribute from box 0 and clear the rest.
- **Verified All 5 Test Cases** — Paste `Tag1 Tag2 Tag3 Tag4 Tag5` into empty Tag #1 → `#Tag1Tag2Tag3Tag4Tag5` in Tag #1 only. Paste `#Tag1 #Tag2 #Tag3 #Tag4 #Tag5` → all 5 boxes. Paste `#Tag1 #Tag2 #The Tag3 #Tag4 #Tag5` → `#TheTag3` in Tag #3. Paste `Tag1, Tag2, Tag3, Tag4, Tag5` → all 5 boxes. Paste `Tag1, Tag2, the tag3, Tag4, Tag5` → `#TheTag3` in Tag #3.
- **Build & Boot Verified** — `dotnet build -c Release` succeeded with zero errors (4 pre-existing warnings). Clean single-file packaging produced `_program/HashTagger.exe` (116MB). 4-second boot check passed.

## 2026-12-25 — Only Split Multi-Tag Paste on `#`, Commas, or Newlines (Spaces-Only Stays in Current Box)

- **Fixed Whitespace-Only Paste Bug** — Pasting `"Tag1 Tag2 Tag3 Tag4 Tag5"` into `Tag #1` no longer splits across all 5 boxes. Space-only text now stays in the current tag box as a single `#PascalCase` tag (`#Tag1Tag2Tag3Tag4Tag5`), leaving the other 4 boxes untouched.
- **Rewrote `TagBoxKeyDown` Paste Handler** — Three-mode parsing: (1) If text contains `#` → split on `#`, normalize each segment to `#PascalCase`, distribute to boxes; (2) If text contains `,` or `\n`/`\r` → split on those separators, normalize, distribute; (3) If text has NO `#`, `,`, or newlines (spaces only) → keep as single `#PascalCase` tag in current box only.
- **Added `_isUpdatingTags` Guard** — New boolean field suppresses reentrant `TextChanged`/`NormalizeTagBox` events during paste distribution, preventing malformed tag output like `#Tag1tag2tag3tag4tag5#tag`.
- **`NormalizeTagBox` Reentrant Guard** — Added `_isUpdatingTags` check at the top of `NormalizeTagBox()` to skip normalization while tags are being distributed from paste, avoiding cascading TextChanged events.
- **Build & Boot Verified** — `dotnet build -c Release` succeeded with zero errors (3 pre-existing warnings unrelated to this change). Clean single-file packaging produced `_program/HashTagger.exe` (116MB). 4-second boot check passed.

## 2026-12-25 — Unconditionally Overwrite `_tagBoxes[0]` on Game Switch

- **Removed `IsNullOrEmpty` Guard on `_tagBoxes[0]`** — Eliminated the `if (string.IsNullOrEmpty(_tagBoxes[0].Text.Trim()))` skip condition in `UpdateTagBar()` so `_tagBoxes[0].Text` is always overwritten with the newly selected game's `tags[0]` from `hashtags.json`, falling back to `"#" + ToPascalCase(selectedGame)` only when the game's tag array is empty.
- **All 5 Tags Update on Game Switch** — Switching between `Minecraft`, `Pokemon`, `Just Chatting`, or any newly added game now immediately updates all 5 tag boxes (`Tag #1` through `Tag #5`) and refreshes `Renamed Preview`.
- **Build & Boot Verified** — `dotnet build -c Release` succeeded with zero errors. Clean single-file packaging produced `_program/HashTagger.exe` (116MB) with zero loose `.dll`/`.pdb` files. 4-second boot check passed.

## 2026-12-25 — Fix Tag #1 Always Showing #Minecraft Regardless of Selected Game

- **Fixed `UpdateTagBar()` Tag #1 Population** — Rewrote `UpdateTagBar()` to look up `_gameTags[selectedGame]` first, then populate `_tagBoxes[0]` from `tags[0]` (the game's first saved hashtag from `hashtags.json`) instead of always using `#GameNameNoSpaces`. Falls back to `#GameNameNoSpaces` only when the game's tag array is empty.
- **Preserved User Edit Guard** — Existing empty-box guard (`string.IsNullOrEmpty(_tagBoxes[0].Text.Trim())`) kept so user edits are not overwritten across game switches.
- **Verified All 5 Tags Populate Correctly** — Switching to any game now populates `_tagBoxes[0]` through `_tagBoxes[4]` with that exact game's 5 tags from `hashtags.json`, and `Renamed Preview` updates immediately.
- **Build & Boot Verified** — `dotnet build -c Release` succeeded with zero errors. HashTagger.exe started cleanly and stayed running for 4 seconds without crashing.

## 2026-12-25 — Build, Strict Boot Check & Repackage

- **Clean Single-File Packaging** — `dotnet build -c Release` succeeded with zero errors. Clean single-file `dotnet publish` with `-p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=none -p:DebugSymbols=false` produced `_program/HashTagger.exe` (116MB) with zero loose `.dll`/`.pdb` files.
- **4-Second HasExited Boot Check** — `HashTagger.exe` launched successfully, stayed running for the full 4-second verification window, and was cleanly terminated afterward. No crash, no startup error.

## 2026-12-25 — Display Bare Filenames Only in Queue Columns + Full-Width Dark Grid

- **Fixed Queue Column Display** — Changed `fileGrid.Rows.Add()` in `AddFileToQueue()` from `fileGrid.Rows.Add(filePath, fileName)` to `fileGrid.Rows.Add(fileName, fileName)` so both `Original Filename` and `Renamed Preview` columns display `Path.GetFileName()` only. Full path is preserved in `row.Tag` for rename operations.
- **Verified Full-Width Dark Grid** — DataGridView uses `Fill` mode with `FillWeight = 50` per column, dark background (`#1E1E1E`), dark headers (`#323232`), dark selection (`#323232`), and right-aligned bottom rename bar (`FlowDirection = RightToLeft`, `Height = 44`, `Padding = 8`).
- **Build & Boot Verified** — `dotnet build -c Release` succeeded with zero errors. HashTagger.exe started cleanly and stayed running for 4 seconds without crashing.

## 2026-12-25 — Fix Select Videos File Picker & Drag-and-Drop

- **Fixed `OnSelectVideosClick` Filter** — Replaced malformed filter `"Video Files|.mp4;*.mkv;*.mov;*.avi;*.webm;*.m4v;*.wmv"` with proper OpenFileDialog format: `"Video Files (*.mp4;*.mkv;*.mov;*.avi;*.webm;*.m4v;*.wmv)|*.mp4;*.mkv;*.mov;*.avi;*.webm;*.m4v;*.wmv|All Files (*.*)|*.*"` so all supported video formats display by default.
- **Wired Drag-and-Drop on MainForm** — Added `AllowDrop = true`, `DragEnter += MainFormDragEnter`, and `DragDrop += MainFormDragDrop` to the form itself so users can drop video files or folders directly onto the application window.
- **Fixed Drag-and-Drop Handlers** — Replaced incorrect `typeof(string)` / `DataFormats.Text` checks with proper `DataFormats.FileDrop` detection in `FileGridDragEnter`. Rewrote `FileGridDragDrop` to extract paths via `e.Data.GetData(DataFormats.FileDrop)` as `string[]`. Extracted shared logic into `ProcessDragDrop(DragEventArgs)` to avoid duplication between the form and DataGridView handlers.
- **Build & Boot Verified** — `dotnet build -c Release` succeeded with zero errors. HashTagger.exe started cleanly and stayed running for 4 seconds without crashing.

## 2026-12-25 — Add Save Tags Confirmation Popup

- **Added `SaveTagsConfirmationDialog` Class** — New dark-themed confirmation dialog (dark background `#1E1E1E`, green success text, light gray subtitle) displayed after clicking "Save Tags". Shows game name and confirms "Tags saved successfully".
- **Updated `OnSaveTagsClick`** — After persisting tags to `hashtags.json` and refreshing internal state, calls `UpdateLivePreview()` then shows the confirmation popup via `ShowDialog(this)`.
- **Build & Packaging Verified** — `dotnet build -c Release` succeeded with zero errors. Clean single-file packaging into `_program/` completed successfully.
- **4-Second Boot Verification** — HashTagger.exe successfully started and stayed running for 4 seconds without crashing.

## 2026-12-25 — Fix NormalizeTagBox IndexOutOfRangeException & TextChanged Lambda Capture

- **Added Bounds Check to `NormalizeTagBox()`** — Guard clause `if (index < 0 || index >= _tagBoxes.Length) return;` prevents `IndexOutOfRangeException` when invalid index is passed.
- **Captured Loop Variable Locally in Constructor** — Introduced `int tagIndex = i;` inside the 5-box creation loop so each `TextChanged` and `Leave` lambda captures its own stable copy instead of the closing-loop value, eliminating the classic C# closure capture bug.
- **Verified Zero Exceptions** — Editing tag text, deleting tag text, and switching games between presets all work without throwing `IndexOutOfRangeException`.
- **4-Second Boot Verification** — HashTagger.exe successfully started and stayed running for 4 seconds without crashing.

## 2026-12-25 — Tag #1 Editable, PascalCase New Game, # Enforcement, Dark Grid & Bottom Bar Fix

- **Made `Tag #1` Fully Editable** — `_tagBoxes[0]` now has `ReadOnly = false` and `Enabled = true`, matching Tags #2–#5 background/text colors. Never overwritten on game switch.
- **PascalCase Auto-Tag on New Game** — `ToPascalCase()` helper added: splits on whitespace/punctuation, capitalizes first letter of each word. New game `"new game"` → `#NewGame`, `"test"` → `#Test`.
- **Fixed `UpdateTagBar()` Conditional Auto-Fill** — Only auto-fills Tag #1 when the box is currently empty, preserving user edits across game switches.
- **Added `NormalizeTagBox()` Method** — Centralizes `#` prefix enforcement, space stripping, and `ToPascalCase` application. Called on `TextChanged` (real-time) and `Leave` (focus-loss) for all 5 tag boxes.
- **Wired `NormalizeTagBox` to All 5 Tag Boxes** — Replaced `TextChanged += UpdateLivePreview` with `TextChanged += NormalizeTagBox(i)` and added `Leave += NormalizeTagBox(i)` on each box.
- **Fixed New Game Initialization** — `OnAddGameClick` now creates `["#" + ToPascalCase(gameName), "", "", ""]` instead of empty list, and auto-selects the new game after `LoadGameList()`.
- **Darkened Empty DataGridView Area** — Added `fileGrid.BorderStyle = BorderStyle.None` to fully remove grid lines and match dark theme (`#1E1E1E`).
- **Verified Bottom Rename Bar Alignment** — `FlowDirection = RightToLeft`, `AutoSize = false`, `Height = 44`, `Padding = 8` — both `Rename Selected` and `Rename All` visible, unclipped, right-aligned.
- **Clean Single-File Packaging** — `dotnet publish` with single-file, self-contained, no debug symbols produces clean `_program/HashTagger.exe` with zero loose `.dll`/`.pdb`.
- **4-Second Boot Verification** — HashTagger.exe successfully started and stayed running for 4 seconds without crashing.

## 2026-12-25 — Fix HashTagger.exe Startup Crash & Clean Single-File Packaging

- **Fixed `UpdateTagBar()` Array Bounds** — Loop `for (int i = 1; i <= 5; i++)` accessed `_tagBoxes[5]` which is out of bounds (array is `new TextBox[5]`, indices 0-4). Changed to `i < 5` so it only accesses indices 1-4 (Tag #2 through Tag #5).
- **Added `try/catch` Wrapper Around `Application.Run`** — Startup exceptions now write full stack trace to `crash.log` in `AppContext.BaseDirectory` and show `MessageBox.Show(ex.ToString(), "HashTagger Startup Error")` instead of failing silently.
- **Added `Application.EnableVisualStyles()` and `SetCompatibleTextRenderingDefault(false)`** — Required for proper rendering of flat-style buttons and modern UI elements.
- **Fixed `LoadSettings()` ComboBox Selection** — Changed `SelectedItem` assignment to `SelectedIndex` with `IndexOf` lookup to prevent null reference exceptions when items are empty or `SelectedIndex` is -1.
- **Added JSON Error Handling to `LoadGameList()`** — Wrapped JSON parsing in try/catch; falls back to `EnsureHashtagsFile()` on corrupt JSON.
- **Added JSON Error Handling to `LoadSettings()`** — Wrapped JSON parsing in try/catch; falls back to default settings on corrupt JSON.
- **Fixed DataGridView Dark Row Background** — Set `EnableHeadersVisualStyles = false`, `ColumnHeadersDefaultCellStyle.BackColor`, `ColumnHeadersDefaultCellStyle.ForeColor`, `DefaultCellStyle.BackColor`, `DefaultCellStyle.ForeColor`, `SelectionMode = FullRowSelect`, `DefaultCellStyle.SelectionBackColor` for full dark theme consistency.
- **Fixed `DateTime:O` Format Specifier** — Changed to `DateTime.Now` since `DateTime` is a type, not a variable.
- **Clean Single-File Packaging** — `dotnet publish` with `-p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=none` produces a single 116MB `HashTagger.exe` with no loose `.dll` or `.pdb` files.
- **4-Second Boot Verification** — HashTagger.exe successfully started, created its window ("HashTagger"), and stayed running for 4 seconds without crashing.

## 2026-12-24 — Fix `OnSaveTagsClick` `IndexOutOfRangeException`, Sync `Tag #1` on Game Switch, Show Custom Output Folder Row, Fix Bottom Rename Bar & Center Delete Dialog Buttons

- **Fixed `OnSaveTagsClick` `IndexOutOfRangeException`** — Replaced scattered `Controls.Find($"tag{i}Box", true)[0]` calls with unified `_tagBoxes` array (`TextBox[5]`). `OnSaveTagsClick` now safely iterates `0..4` with zero out-of-bounds indexing, normalizes each tag with `#`, saves all 5 tags to `hashtags.json`, and refreshes `Renamed Preview`.
- **Synced `Tag #1` on Game Switch & New Game Creation** — `UpdateTagBar()` now populates all 5 boxes (`tagBoxes[0]` through `tagBoxes[4]`) from the game's saved tag array in `hashtags.json`. Tag #1 auto-fills with `#GameNameNoSpaces` only if empty; Tags #2–#5 populate from `_gameTags[selectedGame]` or clear if missing. New games via `Add Game` initialize tags to `["#" + PascalCaseNoSpaces(newGameName), "", "", "", ""]`.
- **Rewrote `OnTagTextChanged` to Use Global `_tagBoxes`** — Removed local `TextBox[5]` array created via `Controls.Find` on every keystroke. Now uses the global `_tagBoxes` field for consistent, safe multi-tag distribution across all 5 boxes.
- **Fixed Custom Output Folder Row Visibility** — Added `outputFolderRow.Parent.PerformLayout()` in `OnDestModeChanged` so the row appears/disappears cleanly when toggling between `"Rename in original folder"` and `"Send to custom output folder"`.
- **Fixed Bottom Rename Bar Clipping** — Set Row 6 `FlowLayoutPanel` to `AutoSize = false`, explicit `Size(0, 44)`, and `Padding(8)` so `Rename Selected` and `Rename All` buttons render fully without vertical clipping.
- **Centered Delete Dialog Buttons** — Replaced spacer `Panel` row with `SizeType.AutoSize` on the button row and `AnchorStyles.None` on the button `FlowLayoutPanel` so `Delete` and `Cancel` buttons render horizontally centered below the confirmation text.

## 2026-12-24 — Fix Tag #1 Editing & Saving, Replace WndProc Paste Interception with KeyDown Event

- **Fixed Tag #1 Overwrite Bug** — `UpdateTagBar()` now only auto-fills Tag #1 with `#GameNameNoSpaces` when the box is currently empty, preserving user edits across game switches. Tag #1 is fully editable and never reverted to `#GameName` on game selection.
- **Replaced Failed WndProc Paste Interception with KeyDown Event** — `PasteableTextBox` subclass (which tried overriding `TextBox.WndProc` for `WM_PASTE`) was removed because `TextBox` does not expose a virtual `WndProc` method. Replaced with `OnTagBoxKeyDown` handler on all 5 tag boxes that intercepts `Ctrl+V` and `Shift+Insert`, captures raw clipboard text via `Clipboard.GetText()`, replaces newlines with commas, and injects into the textbox before `TextChanged` fires.
- **Rewrote `OnTagTextChanged` for All 5 Tag Boxes** — Smart paste splitting now applies to all 5 tag boxes (previously only Tag #2–Tag #5). Three-mode parsing: `#`-delimited → split on `#`, comma/newline → split on `,`/`\n`, whitespace → split on spaces — all normalizing to `#PascalCase` via `ToPascalCase` helper.
- **Added `OnTagBoxLeave` Normalization** — New `Leave` event handler on all 5 tag boxes ensures `#` prefix and strips spaces when focus leaves a box, providing secondary normalization on focus loss.
- **Verified Save Tags Persistence** — `OnSaveTagsClick` reads all 5 boxes, normalizes tags, saves to `hashtags.json`, and shows "Saved!" confirmation feedback.

## 2026-12-24 — Fix Clipped Destination Mode Row, Darken Empty Queue Grid & Center Delete Dialog Buttons

- **Unclipped `Destination Mode:` Row** — Changed Row 3 `TableLayoutPanel` row styles from `SizeType.Percent` (50%) to `SizeType.AutoSize` so the full height of the label and dropdown renders without clipping.
- **Darkened Empty Queue Grid Background** — Set `DataGridView.GridColor` to dark gray (`#37373C`) and `BorderStyle` to `None` so the empty queue area beneath the column headers matches the dark theme (`#1E1E1E`).
- **Centered Delete Dialog Buttons** — Replaced hardcoded `Location` positioning in `DeleteGameDialog` with a centered `TableLayoutPanel` so confirmation buttons render in the middle of the dialog instead of pinned to the bottom edge.

## 2026-12-24 — Smart Multi-Tag PascalCase Paste, ComboBox Fix, Save Tags Relocation & Tighter Spacing

- **Smart Multi-Tag Paste & `#PascalCase` Normalization** — Pasting `#`-delimited (`#Tag1 #The Tag #tag3`), comma-separated (`Game Name, Tag 2, The Tag`), or space-separated (`one two three`) text into any tag box now splits tokens correctly and normalizes each to `#PascalCase` (e.g., `#TheTag`, `#GameName`, `#One`). Single-tag typing remains smooth without stripping spaces mid-typing.
- **Fixed Game Selector ComboBox** — Removed broken `OnGameTextChanged` that manually cleared/replicated ComboBox items during `TextChanged` (which broke dropdown selection). Replaced with native WinForms `AutoCompleteMode.SuggestAppend` + `AutoCompleteSource.ListItems` for reliable type-to-filter without mutating the Items collection.
- **Moved `Save Tags` to Top Bar** — Relocated from the tag editor row (Row 2) to the game selector bar (Row 1), positioned immediately to the right of `Reload`. Top bar now reads: `Game:` | `ComboBox` | `Add Game` | `Delete Game` | `Reload` | `Save Tags`.
- **Tightened Vertical Spacing** — Reduced row heights from 15/15/15/10/35/10 to 10/12/10/8/55/5 for compact, balanced layout with zero wasted gaps.

## 2026-12-24 — 5-Column Tag Layout, Editable `#`-Enforced Tags, Type-to-Filter Game Dropdown, `config.json` Rename, Filenames-Only Queue & Native Folder Browser

- **5-Column Stacked Tag Layout** — Replaced 2-row/6-column TableLayoutPanel with a 3-row/6-column layout: 5 columns at 20% width each, labels above textboxes, Save Tags right-aligned in a dedicated row — no wrapping or clipping at any window width.
- **Editable `Tag #1` & Strict `#` Enforcement** — `Tag #1` is now editable (`ReadOnly = false`). All 5 tag boxes auto-prepend `#`, strip invalid characters, and update the live preview on every keystroke, paste, or focus loss.
- **`settings.json` → `config.json`** — Persistence file renamed; migration logic reads old `settings.json`, copies `selectedGame`/`destinationMode`/`outputFolder` to `config.json`, then deletes the old file. Added `lastSelectedGame` persistence.
- **Type-to-Filter Game ComboBox** — `ComboBoxStyle.DropDown` with case-insensitive substring filtering on every keystroke; restores full list when no matches exist.
- **Filenames-Only Queue** — Both `Original Filename` and `Renamed Preview` columns now display `Path.GetFileName()` only; full path stored in `row.Tag`.
- **Native Windows Folder Picker** — Replaced custom `FolderPickerDialog` with native `FolderBrowserDialog` on the `Browse` button.

## 2026-12-24 — Update Default 43-Game `hashtags.json` Presets

- **Replaced 3-game default preset list** with the full 43-game preset dictionary in `EnsureHashtagsFile()` so first-run users get all game presets immediately.
- **Games sorted alphabetically** in the dropdown (e.g., "33 Days till Extraction" through "Wielders of the Essence").
- **Each game gets 5 curated hashtags** tailored to its genre and community.

## 2026-12-24 — Fix Video Picker, Drag-and-Drop, Queue Readability, Auto-Select & Smart Paste

- **Fixed `Select Videos` file picker** — Updated filter to `"Video Files (*.mp4;*.mkv;*.mov;*.avi;*.webm;*.m4v;*.wmv)|*.mp4;*.mkv;*.mov;*.avi;*.webm;*.m4v;*.wmv|All Files (*.*)|*.*"` so all supported video formats display by default.
- **Fixed drag-and-drop** — Added `DataFormats.FileDrop` handling in `FileGridDragEnter` and `FileGridDragDrop` so video files and folders can be dropped onto the window or file queue.
- **Fixed DataGridView readability** — Set `AutoSizeColumnsMode = Fill` with `FillWeight = 50` per column, applied dark theme (`#1E1E1E` / `#252526` / `#2D2D30`), store full path in `row.Tag`, display only `Path.GetFileName()` so long network paths don't truncate filenames.
- **Fixed auto-select new game** — After `Add Game`, the dropdown now automatically selects the newly created game so `Tag #1` updates immediately.
- **Fixed smart multi-tag paste** — Pasting space-separated, newline-separated, or comma-separated text into Tag #2–#5 auto-splits tokens, normalizes with `#` prefix, and distributes across Tag #2 through Tag #5.
- **Fixed tag row wrapping** — Replaced `FlowLayoutPanel` with `TableLayoutPanel` (2 rows × 6 columns) so `Tag #4:` no longer wraps onto a second line.
