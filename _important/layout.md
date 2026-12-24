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

## UI Layout Blueprint (Row-by-Row)

All rows are children of a single `TableLayoutPanel` with `Dock = DockStyle.Fill`, `RowCount = 6`, `ColumnCount = 1`, and `Dock = DockStyle.Fill`.

### Row 1 — Game Selector Bar
- **Container:** `FlowLayoutPanel` (horizontal, auto-size)
- **Controls:**
  - `Label` ("Game:")
  - `ComboBox` (`gameComboBox`) — auto-selects first game on startup
  - `Button` ("Add Game")
  - `Button` ("Delete Game")
  - `Button` ("Reload")

### Row 2 — 5-Tag Editor Bar
- **Container:** `FlowLayoutPanel` (horizontal, auto-size)
- **Controls:**
  - `Label` ("Tag #1:") + `TextBox` (`tag1Box`) — read-only
  - `Label` ("Tag #2:") + `TextBox` (`tag2Box`)
  - `Label` ("Tag #3:") + `TextBox` (`tag3Box`)
  - `Label` ("Tag #4:") + `TextBox` (`tag4Box`)
  - `Label` ("Tag #5:") + `TextBox` (`tag5Box`)
  - `Button` ("Save Tags")

### Row 3 — Destination Mode & Collapsible Output Folder
- **Container:** `TableLayoutPanel` (2-row nested)
- **Row A:**
  - `Label` ("Destination Mode:") + `ComboBox` (`destModeComboBox`)
- **Row B (hidden when "Rename in original folder" is selected):**
  - `Label` ("Output Folder:") + `TextBox` (`outputFolderBox`) — read-only + `Button` ("Browse")

### Row 4 — File Import Controls
- **Container:** `FlowLayoutPanel` (horizontal, auto-size)
- **Controls:**
  - `Button` ("Select Videos")
  - `Button` ("Select Folder")
  - `Button` ("Remove Selected")
  - `Button` ("Clear List")

### Row 5 — Main File Queue
- **Control:** `DataGridView` (`fileGrid`)
  - `Dock = DockStyle.Fill`
  - `EnableHeadersVisualStyles = false` (dark column headers)
  - `AllowEdit = false`, `AllowSelect = true`, `SelectionMode = FullRowSelect`
  - `AllowDrop = true`
  - 2 columns: `Original Filename` (string), `Renamed Preview` (string)
  - Dark theme: dark column headers, dark row selection, dark background

### Row 6 — Bottom Action Bar
- **Container:** `FlowLayoutPanel` (horizontal, `FlowDirection = RightToLeft`, `AutoSize = true`)
- **Controls:**
  - `Button` ("Rename Selected")
  - `Button` ("Rename All")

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
