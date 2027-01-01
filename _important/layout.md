# HashTagger — Architecture, UI Blueprint & Toolchain

## Stack & LTS Version
- **Language:** C# (.NET 10.0 LTS)
- **Framework:** Windows Forms (`net10.0-windows`)
- **GUI:** Pure code-behind with `TableLayoutPanel` / `FlowLayoutPanel` — zero `.Designer.cs` pixel coordinates.
- **Target:** `net10.0-windows`

## Folder Tree
```
HashTagger/
├── _important/
│   ├── DefaultPrompt.md
│   ├── layout.md
│   ├── CheckList.md
│   └── BatchTasks.ps1
├── HashTagger/
│   ├── HashTagger.csproj
│   ├── Program.cs
│   └── MainForm.cs
├── _program/
│   ├── HashTagger.exe
│   ├── hashtags.json
│   └── settings.json
├── bin/
├── obj/
└── .gitignore
```

## Source File Responsibilities

### `HashTagger.csproj`
- .NET 10.0 Windows Forms project file.
- Outputs `HashTagger.exe` with `OutputType="WinExe"`.
- `<OutputType>WinExe</OutputType>`, `<UseWindowsForms>true</UseWindowsForms>`, `<TargetFramework>net10.0-windows</TargetFramework>`.

### `Program.cs`
- Application entry point.
- Sets up application-wide defaults (single-instance, theme).
- Calls `Application.Run(new MainForm())`.

### `MainForm.cs`
- Main application window and all UI logic.
- Contains the 6-row docked `TableLayoutPanel` layout.
- Manages game presets, hashtag editing, file queue, drag-and-drop, and rename operations.
- Handles `hashtags.json` and `settings.json` persistence.
- Contains inner dialog classes: `GameInputDialog`, `DeleteGameDialog`, `SaveTagsConfirmationDialog`, and `CompletionPopup`.

## UI Layout Blueprint (Row-by-Row)

All rows are children of a single `TableLayoutPanel` with `Dock = DockStyle.Fill`, `RowCount = 6`, `ColumnCount = 1`, and `Dock = DockStyle.Fill`.

### Row 1 — Game Selector Bar (`SizeType.AutoSize`)
- **Container:** `FlowLayoutPanel` (horizontal, auto-size)
- **Controls:**
  - `Label` ("Game:")
  - `ComboBox` (`gameComboBox`) — auto-selects first game on startup
  - `Button` ("Add Game")
  - `Button` ("Delete Game")
  - `Button` ("Reload")

### Row 2 — 5-Tag Editor Bar (`SizeType.AutoSize` rows 0 & 1)
- **Container:** `TableLayoutPanel` (3-row × 5-column, `MinimumSize = new Size(0, 72)`, `Padding = new Padding(4, 4, 4, 4)`)
- **Row 0 (labels):** `SizeType.AutoSize` — `Label` ("Tag #1:") + `Label` ("Tag #2:") + `Label` ("Tag #3:") + `Label` ("Tag #4:") + `Label` ("Tag #5:")
- **Row 1 (text boxes):** `SizeType.AutoSize` — `TextBox` (`_tagBoxes[0]`) + `TextBox` (`_tagBoxes[1]`) + `TextBox` (`_tagBoxes[2]`) + `TextBox` (`_tagBoxes[3]`) + `TextBox` (`_tagBoxes[4]`)
- **Row 2 (Clear Tags + Find Tags):** `FlowLayoutPanel` (`tagButtonRow`, horizontal, `AutoSize`, `WrapContents = false`, `Margin = new Padding(0, 10, 0, 4)`, `Anchor = AnchorStyles.None`, `ColumnSpan = 5`, center-aligned) containing:
  - `Button` ("Clear Tags") — `AutoSize = true`, `MinimumSize = new Size(110, 32)`, `Padding = new Padding(12, 4, 12, 4)`, `Margin = new Padding(4, 0, 4, 0)`, wired to `OnClearTagsClick`
  - `Button` ("Find Tags") — same sizing/styling, wired to `OnFindTagsClick` (opens a Google search for `Find the 5 best hashtags for a youtube short or tiktok video for the game {selectedGame}. Only reply with the 5 hashtags in this format #Tag1 #Tag2 #Tag3 #Tag4 #Tag5` in the default browser; no popup after launching)
- **Button** ("Save Tags") — positioned on the top bar (Row 1) next to Reload

### Row 3 — Destination Mode & Collapsible Output Folder (`SizeType.AutoSize`)
- **Container:** `TableLayoutPanel` (2-row nested, `Padding = new Padding(5, 4, 5, 4)`)
- **Row A:**
  - `Label` ("Destination Mode:") + `ComboBox` (`destModeComboBox`)
- **Row B (hidden when "Rename in original folder" is selected):**
  - `Label` ("Output Folder:") + `TextBox` (`outputFolderBox`) — read-only + `Button` ("Browse") — `Padding = new Padding(2, 2, 2, 4)`

### Row 4 — File Import Controls (`SizeType.AutoSize`)
- **Container:** `FlowLayoutPanel` (horizontal, auto-size, `Padding = new Padding(5, 4, 5, 4)`)
- **Controls:**
  - `Button` ("Select Videos")
  - `Button` ("Select Folder")
  - `Button` ("Clear List")

### Row 5 — Main File Queue
- **Control:** `DataGridView` (`fileGrid`)
  - `Dock = DockStyle.Fill`
  - `EnableHeadersVisualStyles = false` (dark column headers)
  - `AllowEdit = false`, `AllowSelect = true`, `SelectionMode = FullRowSelect`
  - `AllowDrop = true`
  - 2 columns: `Original Filename` (string), `Renamed Preview` (string)
  - Dark theme: dark column headers, dark row selection, dark background, `GridColor = Color.FromArgb(55, 55, 58)`

### Row 6 — Bottom Action Bar
- **Container:** `TableLayoutPanel` (1-row × 3-column, `Dock = DockStyle.Fill`)
  - Column 1: spacer (33.33%)
  - Column 2: centered button panel (33.34%)
  - Column 3: spacer (33.33%)
- **Row 5 (main layout):** `SizeType.AutoSize` so the bottom bar sizes to fit its content
- **Button Panel:** `TableLayoutPanel` (1-row × 3-column, `Dock = DockStyle.Fill`)
  - Column 1: spacer (33.33%)
  - Column 2: centered button (33.34%)
  - Column 3: spacer (33.33%)
- **Controls:**
  - `Button` ("Rename All") — `SizeType.AutoSize` row, `MinimumSize = new Size(140, 34)`, `Size = new Size(140, 34)`, `FlatStyle = FlatStyle.Flat`, `BackColor = #323232`, `ForeColor = #FFFFFF`, `TextAlign = MiddleCenter`, `Anchor = AnchorStyles.None`, `ColumnSpan = 3` in button panel
- Buttons are horizontally centered within the bottom bar

## Config / Data Schemas

### `hashtags.json` (relative to `AppContext.BaseDirectory`)
```json
{
  "games": {
    "Minecraft": ["#Minecraft", "#Gaming", "#Gameplay", "#Shorts", "#YouTube"],
    "Pokemon": ["#Pokemon", "#Gaming", "#Gameplay", "#Shorts", "#YouTube"],
    "Just Chatting": ["#JustChatting", "#Live", "#Stream", "#Clips", "#YouTube"]
  }
}
```

### `settings.json` (relative to `AppContext.BaseDirectory`)
```json
{
  "selectedGame": "Minecraft",
  "destinationMode": "Rename in original folder",
  "outputFolder": ""
}
```

## Dark Theme Support
- Apply dark theme to all controls on form load.
- `DataGridView`: set `EnableHeadersVisualStyles = false`, then manually set column header back color to dark, selection back color to dark, row back color to dark.
- Custom modal dialogs must also use dark theme.
- Use `ApplicationThemeHelper` or manual `BackColor` / `ForeColor` overrides on all controls.

## Toolchain Commands

### Setup / Dependency Command
No external package installs required — .NET 10.0 SDK is already installed.

### Build / Run Command
```powershell
dotnet build -c Release
```

### 4-Second Smoke Test Command
```powershell
$p = Start-Process "$PWD\_program\HashTagger.exe" -PassThru; Start-Sleep 4; if (!$p.HasExited) { Stop-Process -Id $p.Id -Force }
```

### Clean Single-File Packaging Command
```powershell
Remove-Item -Force -Recurse -Path "_program" -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Path "_program" -Force | Out-Null
dotnet publish HashTagger/HashTagger.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=none -p:DebugSymbols=false -p:Win32GenerateMetadataFiles=false -o "_program"
```

This produces a clean `_program/HashTagger.exe` with zero loose `.dll` or `.pdb` files. On first run, `HashTagger.exe` auto-creates `hashtags.json` and `settings.json` with default presets in `_program/`.
