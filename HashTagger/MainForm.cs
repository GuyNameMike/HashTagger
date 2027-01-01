using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace HashTagger
{
    public partial class MainForm : Form
    {
        private Dictionary<string, List<string>> _gameTags = new();
        private TextBox[] _tagBoxes = new TextBox[5];  // 5-element array, indices 0..4 for Tag #1..#5
        private bool _isUpdatingTags;  // suppresses reentrant TextChanged/NormalizeTagBox during paste distribution

        private string ToPascalCase(string input)
        {
            if (string.IsNullOrEmpty(input)) return "";
            var words = Regex.Split(input.Trim(), @"[^A-Za-z0-9]+");
            var result = new StringBuilder();
            foreach (var w in words)
            {
                if (string.IsNullOrEmpty(w)) continue;
                result.Append(char.ToUpperInvariant(w[0])).Append(w.Substring(1));
            }
            return result.ToString();
        }
        private TableLayoutPanel _mainLayout;
        private TableLayoutPanel _tagRowLayout;

        private Label CreateLabel(string text)
        {
            return new Label
            {
                Text = text,
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
            };
        }

        private Button CreateButton(string text)
        {
            return new Button
            {
                Text = text,
                Size = new Size(120, 28),
                BackColor = Color.FromArgb(50, 50, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
            };
        }

        private void ApplyDarkTheme(Control control)
        {
            control.BackColor = Color.FromArgb(30, 30, 30);
            control.ForeColor = Color.White;

            foreach (Control child in control.Controls)
            {
                ApplyDarkTheme(child);
            }
        }

        private void ApplyTheme()
        {
            // Apply proper theming to the Clear Tags / Find Tags buttons after ApplyDarkTheme overrides their colors
            foreach (var btnName in new[] { "clearTagsBtn", "findTagsBtn" })
            {
                var btn = (Button?)Controls.Find(btnName, true)[0];
                if (btn != null)
                {
                    btn.BackColor = Color.FromArgb(50, 50, 50);
                    btn.ForeColor = Color.White;
                }
            }

            // Ensure DataGridView background and GridColor stay dark after ApplyDarkTheme
            var fileGrid = (DataGridView)Controls.Find("fileGrid", true)[0];
            if (fileGrid != null)
            {
                fileGrid.BackgroundColor = Color.FromArgb(30, 30, 30);
                fileGrid.GridColor = Color.FromArgb(55, 55, 58);
            }
        }

        private string GetDataPath() => Path.Combine(AppContext.BaseDirectory, "hashtags.json");

        // Returns a copy of the game dictionary sorted alphabetically (case-insensitive)
        // so serialized JSON and the dropdown stay in alphabetical order.
        private Dictionary<string, List<string>> SortedGames(Dictionary<string, List<string>> games) =>
            games.OrderBy(kvp => kvp.Key, StringComparer.OrdinalIgnoreCase)
                 .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
        private string GetConfigPath() => Path.Combine(AppContext.BaseDirectory, "config.json");

        private void EnsureConfigFile()
        {
            var path = GetConfigPath();
            if (!File.Exists(path) || File.ReadAllText(path).Trim() == "")
            {
                var settings = new { lastSelectedGame = "", destinationMode = "Rename in original folder", outputFolder = "" };
                var options = new JsonSerializerOptions { WriteIndented = true };
                File.WriteAllText(path, JsonSerializer.Serialize(settings, options));
            }
        }

        private void LoadConfig()
        {
            try
            {
                var path = GetConfigPath();
                if (!File.Exists(path)) { EnsureConfigFile(); }

                var json = File.ReadAllText(path);
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                var gameComboBox = (ComboBox)Controls.Find("gameComboBox", true)[0];
                var lastGame = root.TryGetProperty("lastSelectedGame", out var lsg) ? lsg.GetString() ?? "" : "";
                if (!string.IsNullOrEmpty(lastGame))
                {
                    var items = gameComboBox.Items.Cast<object>().ToList();
                    var idx = items.IndexOf(lastGame);
                    if (idx >= 0) gameComboBox.SelectedIndex = idx;
                }

                var destModeComboBox = (ComboBox)Controls.Find("destModeComboBox", true)[0];
                var destMode = root.TryGetProperty("destinationMode", out var dm) ? dm.GetString() ?? "Rename in original folder" : "Rename in original folder";
                var items2 = destModeComboBox.Items.Cast<object>().ToList();
                var idx2 = items2.IndexOf(destMode);
                if (idx2 >= 0) destModeComboBox.SelectedIndex = idx2;

                var outputFolderBox = (TextBox)Controls.Find("outputFolderBox", true)[0];
                var outputFolder = root.TryGetProperty("outputFolder", out var of) ? of.GetString() ?? "" : "";
                outputFolderBox.Text = outputFolder;

                OnDestModeChanged(sender: null, e: EventArgs.Empty);
            }
            catch (Exception)
            {
                // Corrupt config.json — fall back to defaults
                var gameComboBox = (ComboBox)Controls.Find("gameComboBox", true)[0];
                var destModeComboBox = (ComboBox)Controls.Find("destModeComboBox", true)[0];
                if (gameComboBox.Items.Count > 0) gameComboBox.SelectedIndex = 0;
                destModeComboBox.SelectedIndex = 0;
            }
        }

        private void SaveConfig()
        {
            var gameComboBox = (ComboBox)Controls.Find("gameComboBox", true)[0];
            var destModeComboBox = (ComboBox)Controls.Find("destModeComboBox", true)[0];
            var outputFolderBox = (TextBox)Controls.Find("outputFolderBox", true)[0];

            var settings = new {
                lastSelectedGame = gameComboBox.SelectedItem?.ToString() ?? "",
                destinationMode = destModeComboBox.SelectedItem?.ToString() ?? "Rename in original folder",
                outputFolder = outputFolderBox.Text ?? ""
            };
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(GetConfigPath(), JsonSerializer.Serialize(settings, options));
        }

        private void EnsureHashtagsFile()
        {
            var path = GetDataPath();
            if (!File.Exists(path) || File.ReadAllText(path).Trim() == "")
            {
                var data = new { games = new Dictionary<string, List<string>> {
                    { "Minecraft", new List<string> { "#Minecraft", "#Gaming", "#Gameplay", "#Shorts", "#YouTube" } },
                    { "Pokemon", new List<string> { "#Pokemon", "#Gaming", "#Gameplay", "#Shorts", "#YouTube" } },
                    { "Just Chatting", new List<string> { "#JustChatting", "#Live", "#Stream", "#Clips", "#YouTube" } }
                } };
                var options = new JsonSerializerOptions { WriteIndented = true };
                File.WriteAllText(path, JsonSerializer.Serialize(data, options));
            }
        }

        private void LoadGameList()
        {
            var path = GetDataPath();
            if (!File.Exists(path)) { EnsureHashtagsFile(); }

            string json;
            try { json = File.ReadAllText(path); }
            catch { EnsureHashtagsFile(); json = File.ReadAllText(path); }

            JsonDocument doc;
            try { doc = JsonDocument.Parse(json); }
            catch { EnsureHashtagsFile(); doc = JsonDocument.Parse(File.ReadAllText(path)); }

            _gameTags = new Dictionary<string, List<string>>();
            var gameComboBox = (ComboBox)Controls.Find("gameComboBox", true)[0];
            gameComboBox.Items.Clear();

            try
            {
                foreach (var gameProp in doc.RootElement.GetProperty("games").EnumerateObject())
                {
                    var gameName = gameProp.Name;
                    var tags = new List<string>();
                    foreach (var tag in gameProp.Value.EnumerateArray())
                    {
                        tags.Add(tag.GetString() ?? "");
                    }
                    _gameTags[gameName] = tags;
                    gameComboBox.Items.Add(gameName);
                }

                if (gameComboBox.Items.Count > 0)
                {
                    gameComboBox.SelectedIndex = 0;
                }
            }
            catch
            {
                EnsureHashtagsFile();
                LoadGameList();
            }
        }

        private void OnAddGameClick(object? sender, EventArgs e)
        {
            using var dialog = new GameInputDialog();
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                var rawInput = dialog.GameName.Trim();
                if (string.IsNullOrEmpty(rawInput)) return;

                // Inline tags: "GameName #Tag1 #Tag2 ..." — text before the first '#' is the game name,
                // each '#' token becomes a normalized tag (first 5 kept).
                string gameName;
                var tags = new List<string>();
                int hashIndex = rawInput.IndexOf('#');
                if (hashIndex >= 0)
                {
                    gameName = rawInput.Substring(0, hashIndex).Trim();
                    foreach (var token in rawInput.Substring(hashIndex + 1).Split('#'))
                    {
                        var pascal = ToPascalCase(token.Trim());
                        if (string.IsNullOrEmpty(pascal)) continue;
                        if (tags.Count >= 5) break;
                        tags.Add("#" + pascal);
                    }
                }
                else
                {
                    gameName = rawInput;
                    tags.Add("#" + ToPascalCase(gameName));
                }
                if (string.IsNullOrEmpty(gameName)) return;

                var path = GetDataPath();
                using var doc = JsonDocument.Parse(File.ReadAllText(path));

                if (!doc.RootElement.TryGetProperty(gameName, out _))
                {
                    var newGames = new Dictionary<string, List<string>>(_gameTags);
                    while (tags.Count < 5) tags.Add("");
                    newGames[gameName] = tags;
                    var rebuilt = JsonSerializer.Serialize(new { games = SortedGames(newGames) }, new JsonSerializerOptions { WriteIndented = true });
                    File.WriteAllText(path, rebuilt);
                }

                LoadGameList();

                // Auto-select the newly added game
                var gameComboBox = (ComboBox)Controls.Find("gameComboBox", true)[0];
                if (gameComboBox.Items.Contains(gameName))
                {
                    gameComboBox.SelectedItem = gameName;
                }
            }
        }

        private void OnDeleteGameClick(object? sender, EventArgs e)
        {
            var gameComboBox = (ComboBox)Controls.Find("gameComboBox", true)[0];
            var selectedGame = gameComboBox.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedGame)) return;

            using var confirm = new DeleteGameDialog(selectedGame);
            if (confirm.ShowDialog(this) == DialogResult.OK)
            {
                var path = GetDataPath();
                var newGames = new Dictionary<string, List<string>>(_gameTags);
                newGames.Remove(selectedGame);

                var newJson = JsonSerializer.Serialize(new { games = SortedGames(newGames) }, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(path, newJson);

                _gameTags.Remove(selectedGame);
                gameComboBox.Items.Remove(selectedGame);

                if (gameComboBox.Items.Count > 0)
                {
                    gameComboBox.SelectedIndex = 0;
                }
            }
        }

        private void OnReloadClick(object? sender, EventArgs e)
        {
            LoadGameList();
        }

        private void OnGameSelectedChanged(object? sender, EventArgs e)
        {
            UpdateTagBar();
            UpdateLivePreview();
        }

        private void UpdateTagBar()
        {
            var gameComboBox = (ComboBox)Controls.Find("gameComboBox", true)[0];
            var selectedGame = gameComboBox.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedGame)) return;

            // Look up the game's hashtag array
            var tags = new List<string>();
            if (_gameTags.ContainsKey(selectedGame))
            {
                tags = _gameTags[selectedGame];
            }

            // Populate Tag #1 from the game's first saved tag (or #GameNameNoSpaces fallback)
            if (tags.Count > 0)
            {
                _tagBoxes[0].Text = tags[0];
            }
            else
            {
                _tagBoxes[0].Text = "#" + ToPascalCase(selectedGame);
            }

            // Populate Tag #2 through Tag #5 from the game's hashtag array
            for (int i = 1; i < 5; i++)
            {
                if (i < tags.Count)
                {
                    _tagBoxes[i].Text = tags[i];
                }
                else
                {
                    _tagBoxes[i].Text = "";
                }
            }
        }

        private void TagBoxKeyDown(object? sender, KeyEventArgs e)
        {
            if ((e.Control && e.KeyCode == Keys.V) || (e.Shift && e.KeyCode == Keys.Insert))
            {
                try
                {
                    var clipboardText = Clipboard.GetText();
                    if (!string.IsNullOrEmpty(clipboardText))
                    {
                        var tb = (TextBox)sender;
                        int boxIndex = Array.IndexOf(_tagBoxes, tb);
                        ApplyTagInput(boxIndex, clipboardText);
                        e.Handled = true;
                        e.SuppressKeyPress = true;
                    }
                }
                catch { }
            }
        }

        private void ApplyTagInput(int boxIndex, string rawText)
        {
            var tags = new List<string>();

            // Case A: Contains '#' — split on '#', normalize each segment
            if (rawText.Contains('#'))
            {
                var parts = rawText.Split('#');
                foreach (var part in parts)
                {
                    var trimmed = part.Trim();
                    if (string.IsNullOrEmpty(trimmed)) continue;
                    var pascal = ToPascalCase(trimmed);
                    if (!string.IsNullOrEmpty(pascal))
                    {
                        tags.Add("#" + pascal);
                    }
                }
            }
            // Case B: Contains ',', '\r', or '\n' — split on those separators
            else if (rawText.Contains(',') || rawText.Contains('\n') || rawText.Contains('\r'))
            {
                var separators = new[] { ',', '\n', '\r' };
                var parts = rawText.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                foreach (var part in parts)
                {
                    var trimmed = part.Trim();
                    if (string.IsNullOrEmpty(trimmed)) continue;
                    var pascal = ToPascalCase(trimmed);
                    if (!string.IsNullOrEmpty(pascal))
                    {
                        tags.Add("#" + pascal);
                    }
                }
            }
            // Case C: No '#', ',', '\r', or '\n' (spaces only) — keep as single tag in current box
            else
            {
                var trimmed = rawText.Trim();
                if (!string.IsNullOrEmpty(trimmed))
                {
                    var pascal = ToPascalCase(trimmed);
                    if (!string.IsNullOrEmpty(pascal))
                    {
                        tags.Add("#" + pascal);
                    }
                }
            }

            // Distribute into _tagBoxes[0..4] (suppress reentrant TextChanged/NormalizeTagBox)
            _isUpdatingTags = true;
            if (tags.Count == 0)
            {
                // Empty input (user deleted all text) — only clear the current box, leave others untouched
                _tagBoxes[boxIndex].Text = "";
            }
            else if (tags.Count == 1 && boxIndex >= 0 && boxIndex < 5)
            {
                // Case C: only set the current box, leave others untouched
                _tagBoxes[boxIndex].Text = tags[0];
            }
            else
            {
                // Cases A/B: distribute from box 0, clear remaining
                for (int i = 0; i < 5; i++)
                {
                    _tagBoxes[i].Text = i < tags.Count ? tags[i] : "";
                }
            }
            _isUpdatingTags = false;
            UpdateLivePreview();
        }

        private void OnTagTextChanged(int boxIndex)
        {
            if (_isUpdatingTags) return;

            var tb = _tagBoxes[boxIndex];
            var text = tb.Text;

            // Handle multi-tag paste via right-click mouse Paste (when text contains #, comma, or newline)
            if (text.Contains('#') || text.Contains(',') || text.Contains('\n') || text.Contains('\r'))
            {
                ApplyTagInput(boxIndex, text);
            }
        }

        private void NormalizeTagBox(int index)
        {
            if (_isUpdatingTags) return;  // suppress reentrant normalization during paste distribution
            if (index < 0 || index >= _tagBoxes.Length) return;
            var tb = _tagBoxes[index];
            var text = tb.Text.Trim();
            if (string.IsNullOrEmpty(text))
            {
                tb.Text = "";
                UpdateLivePreview();
                return;
            }

            // Auto-prepend # if missing
            if (!text.StartsWith("#"))
            {
                text = "#" + text;
            }

            // Strip spaces and apply PascalCase to the content after #
            var content = text.Substring(1).Trim();
            if (string.IsNullOrEmpty(content))
            {
                tb.Text = "#";
                UpdateLivePreview();
                return;
            }

            var pascal = ToPascalCase(content);
            tb.Text = "#" + pascal;
            UpdateLivePreview();
        }

        private void OnSaveTagsClick(object? sender, EventArgs e)
        {
            var gameComboBox = (ComboBox)Controls.Find("gameComboBox", true)[0];
            var selectedGame = gameComboBox.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedGame)) return;

            // Collect tags from Tag #1 through Tag #5 using _tagBoxes array
            var tags = new List<string>();
            for (int i = 0; i < 5; i++)
            {
                var tag = _tagBoxes[i].Text.Trim();
                if (!string.IsNullOrEmpty(tag))
                {
                    // Auto-prepend # if missing
                    if (!tag.StartsWith("#"))
                    {
                        tag = "#" + tag;
                    }
                    // Strip internal spaces
                    tag = string.Concat(tag.Split(new char[] { ' ' }));
                    tags.Add(tag);
                }
            }

            // Save back to hashtags.json
            var path = GetDataPath();
            var existingGames = new Dictionary<string, List<string>>(_gameTags);
            existingGames[selectedGame] = tags;
            var newJson = JsonSerializer.Serialize(new { games = SortedGames(existingGames) }, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, newJson);

            // Refresh internal state
            _gameTags[selectedGame] = tags;

            // Refresh live preview and show confirmation popup
            UpdateLivePreview();
            using var confirmPopup = new SaveTagsConfirmationDialog(selectedGame);
            confirmPopup.ShowDialog(this);
        }

        private void OnClearTagsClick(object? sender, EventArgs e)
        {
            _isUpdatingTags = true;
            try
            {
                for (int i = 0; i < 5; i++)
                {
                    _tagBoxes[i].Text = "";
                }
                _tagBoxes[0].Focus();
            }
            finally
            {
                _isUpdatingTags = false;
            }

            // Refresh live preview (do NOT save to hashtags.json)
            UpdateLivePreview();
        }

        private void OnFindTagsClick(object? sender, EventArgs e)
        {
            var gameComboBox = (ComboBox)Controls.Find("gameComboBox", true)[0];
            var selectedGame = gameComboBox.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(selectedGame))
            {
                MessageBox.Show(this, "Select or add a game first.", "Find Tags",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var prompt = $"Find the 5 best hashtags for a youtube short or tiktok video for the game {selectedGame}. " +
                "Only reply with the 5 hashtags in this format #Tag1 #Tag2 #Tag3 #Tag4 #Tag5";
            var query = Uri.EscapeDataString(prompt);
            try
            {
                Process.Start(new ProcessStartInfo($"https://www.google.com/search?q={query}")
                {
                    UseShellExecute = true,
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Could not open browser: {ex.Message}", "Find Tags",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BuildRenamedPreview(DataGridView fileGrid)
        {
            var gameComboBox = (ComboBox)Controls.Find("gameComboBox", true)[0];
            var selectedGame = gameComboBox.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedGame)) return;

            // Collect all non-empty tags from Tag #1 through Tag #5 using _tagBoxes array
            var tags = new List<string>();
            for (int i = 0; i < 5; i++)
            {
                var tag = _tagBoxes[i].Text.Trim();
                if (!string.IsNullOrEmpty(tag))
                {
                    tags.Add(tag);
                }
            }

            // Update Renamed Preview for each row
            foreach (DataGridViewRow row in fileGrid.Rows)
            {
                var originalFilename = row.Cells["originalFilename"].Value?.ToString() ?? "";
                if (string.IsNullOrEmpty(originalFilename)) continue;

                // Parse filename and extension
                var dotIndex = originalFilename.LastIndexOf('.');
                if (dotIndex <= 0) continue;
                var fileNameWithoutExt = originalFilename.Substring(0, dotIndex);
                var extension = originalFilename.Substring(dotIndex); // includes the dot

                // Strip existing #... hashtag tokens from filename (preserves w/, @mentions, and all other symbols)
                var strippedFilename = Regex.Replace(fileNameWithoutExt, @"#[A-Za-z0-9]+", "");
                // Clean up trailing spaces left by hashtag removal
                strippedFilename = strippedFilename.TrimEnd();

                // Build the renamed preview: append all non-empty tags from Tag #1 through Tag #5 in order
                var preview = strippedFilename;
                foreach (var tag in tags)
                {
                    preview += " " + tag;
                }
                preview += extension;

                row.Cells["renamedPreview"].Value = preview;
            }
        }

        private void UpdateLivePreview()
        {
            var fileGrid = (DataGridView)Controls.Find("fileGrid", true)[0];
            BuildRenamedPreview(fileGrid);
        }

        private void OnDestModeChanged(object? sender, EventArgs e)
        {
            var destModeComboBox = (ComboBox)Controls.Find("destModeComboBox", true)[0];
            var outputFolderRow = (FlowLayoutPanel)Controls.Find("outputFolderRow", true)[0];

            bool isCustomFolder = destModeComboBox.SelectedItem?.ToString() == "Send to custom output folder";

            // Hide/collapse output folder sub-row when "Rename in original folder" is selected
            outputFolderRow.Visible = isCustomFolder;
            _mainLayout.PerformLayout();

            // Save settings on change
            SaveConfig();
        }

        private void OnBrowseClick(object? sender, EventArgs e)
        {
            using var dlg = new FolderBrowserDialog();
            dlg.Description = "Choose a folder";
            dlg.ShowNewFolderButton = true;
            dlg.RootFolder = Environment.SpecialFolder.MyComputer;
            if (dlg.ShowDialog(this) == DialogResult.OK && !string.IsNullOrEmpty(dlg.SelectedPath))
            {
                var outputFolderBox = (TextBox)Controls.Find("outputFolderBox", true)[0];
                outputFolderBox.Text = dlg.SelectedPath;
                SaveConfig();
            }
        }

        private class GameInputDialog : Form
        {
            private TextBox _nameBox;
            private Button _okButton, _cancelButton;

            public string GameName => _nameBox?.Text ?? "";

            public GameInputDialog()
            {
                this.Text = "Add New Game";
                this.Size = new Size(350, 160);
                this.StartPosition = FormStartPosition.CenterParent;
                this.FormBorderStyle = FormBorderStyle.FixedDialog;
                this.MaximizeBox = false;
                this.MinimizeBox = false;
                this.BackColor = Color.FromArgb(30, 30, 30);
                this.ForeColor = Color.White;

                var label = new Label
                {
                    Text = "Game Name:",
                    Location = new Point(10, 15),
                    Size = new Size(80, 25),
                    ForeColor = Color.White,
                    BackColor = Color.Transparent,
                };
                this.Controls.Add(label);

                _nameBox = new TextBox
                {
                    Location = new Point(10, 40),
                    Size = new Size(300, 25),
                    BackColor = Color.FromArgb(50, 50, 50),
                    ForeColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                };
                this.Controls.Add(_nameBox);

                // Bottom button row — centered, auto-sized, no hardcoded coordinates
                var buttonRow = new FlowLayoutPanel
                {
                    Dock = DockStyle.Bottom,
                    AutoSize = true,
                    FlowDirection = FlowDirection.LeftToRight,
                    Margin = new Padding(0, 12, 0, 4),
                    Padding = new Padding(5),
                    BackColor = Color.FromArgb(30, 30, 30),
                };
                var spacer = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoSize = true,
                    BackColor = Color.FromArgb(30, 30, 30),
                };
                var mainLayout2 = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    RowCount = 2,
                    ColumnCount = 1,
                    BackColor = Color.FromArgb(30, 30, 30),
                };
                mainLayout2.ColumnStyles.Add(new ColumnStyle { SizeType = SizeType.Percent, Width = 100 });
                mainLayout2.RowStyles.Add(new RowStyle { SizeType = SizeType.Percent, Height = 100 });
                mainLayout2.RowStyles.Add(new RowStyle { SizeType = SizeType.AutoSize });
                mainLayout2.Controls.Add(spacer, 0, 0);
                mainLayout2.Controls.Add(buttonRow, 0, 1);
                this.Controls.Add(mainLayout2);

                _okButton = CreateStyledButton("OK");
                buttonRow.Controls.Add(_okButton);
                _okButton.Click += (s, e) => { this.DialogResult = DialogResult.OK; this.Close(); };

                _cancelButton = CreateStyledButton("Cancel");
                buttonRow.Controls.Add(_cancelButton);
                _cancelButton.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

                _nameBox.Focus();
            }

            private Button CreateStyledButton(string text)
            {
                return new Button
                {
                    Text = text,
                    Size = new Size(75, 28),
                    BackColor = Color.FromArgb(50, 50, 50),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                };
            }
        }

        private class DeleteGameDialog : Form
        {
            public DeleteGameDialog(string gameName)
            {
                this.Text = "Delete Game";
                this.Size = new Size(380, 200);
                this.StartPosition = FormStartPosition.CenterParent;
                this.FormBorderStyle = FormBorderStyle.FixedDialog;
                this.MaximizeBox = false;
                this.MinimizeBox = false;
                this.BackColor = Color.FromArgb(30, 30, 30);
                this.ForeColor = Color.White;

                var label = new Label
                {
                    Text = $"Are you sure you want to delete '{gameName}'?",
                    Location = new Point(10, 20),
                    Size = new Size(350, 40),
                    ForeColor = Color.White,
                    BackColor = Color.Transparent,
                    AutoSize = false,
                    TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                };
                this.Controls.Add(label);

                // Centered button panel
                var buttonPanel = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    RowCount = 2,
                    ColumnCount = 1,
                    BackColor = Color.FromArgb(30, 30, 30),
                };
                buttonPanel.ColumnStyles.Add(new ColumnStyle { Width = 100, SizeType = SizeType.Percent });
                buttonPanel.RowStyles.Add(new RowStyle { Height = 50, SizeType = SizeType.Percent });
                buttonPanel.RowStyles.Add(new RowStyle { Height = 50, SizeType = SizeType.Percent });

                var spacerRow = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoSize = true,
                    BackColor = Color.FromArgb(30, 30, 30),
                };
                buttonPanel.Controls.Add(spacerRow, 0, 0);

                var buttonRow = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoSize = true,
                    FlowDirection = FlowDirection.RightToLeft,
                    Anchor = AnchorStyles.None,
                    Margin = new Padding(0, 12, 0, 0),
                    BackColor = Color.FromArgb(30, 30, 30),
                    Padding = new Padding(5),
                };
                var okBtn = new Button
                {
                    Text = "Delete",
                    Size = new Size(75, 28),
                    BackColor = Color.FromArgb(180, 50, 50),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                };
                buttonRow.Controls.Add(okBtn);
                okBtn.Click += (s, e) => { this.DialogResult = DialogResult.OK; this.Close(); };

                var cancelBtn = new Button
                {
                    Text = "Cancel",
                    Size = new Size(75, 28),
                    BackColor = Color.FromArgb(50, 50, 50),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                };
                buttonRow.Controls.Add(cancelBtn);
                cancelBtn.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
                buttonPanel.Controls.Add(buttonRow, 0, 1);
                this.Controls.Add(buttonPanel);
            }
        }



        public MainForm()
        {
            this.Text = "HashTagger";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Create the 6-row docked TableLayoutPanel
            _mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 6,
                ColumnCount = 1,
                BackColor = Color.FromArgb(30, 30, 30),
            };

            // Set column to 100% width
            _mainLayout.ColumnStyles.Add(new ColumnStyle { Width = 100, SizeType = SizeType.Percent });

            // Set row heights proportionally
            _mainLayout.RowStyles.Add(new RowStyle { SizeType = SizeType.AutoSize });
            _mainLayout.RowStyles.Add(new RowStyle { SizeType = SizeType.AutoSize });
            _mainLayout.RowStyles.Add(new RowStyle { SizeType = SizeType.AutoSize });
            _mainLayout.RowStyles.Add(new RowStyle { SizeType = SizeType.AutoSize });
            _mainLayout.RowStyles.Add(new RowStyle { Height = 35, SizeType = SizeType.Percent });
            _mainLayout.RowStyles.Add(new RowStyle { SizeType = SizeType.AutoSize });

            // --- Row 1: Game Selector Bar ---
            var row1 = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                BackColor = Color.FromArgb(30, 30, 30),
                Padding = new Padding(5, 4, 5, 4),
            };
            row1.Controls.Add(CreateLabel("Game:"));
            var gameComboBox = new ComboBox { Name = "gameComboBox", Width = 200, DropDownStyle = ComboBoxStyle.DropDown, AutoCompleteMode = AutoCompleteMode.SuggestAppend, AutoCompleteSource = AutoCompleteSource.ListItems };
            gameComboBox.SelectedIndexChanged += OnGameSelectedChanged;
            row1.Controls.Add(gameComboBox);
            var addGameBtn = CreateButton("Add Game");
            row1.Controls.Add(addGameBtn);
            addGameBtn.Click += OnAddGameClick;

            var deleteGameBtn = CreateButton("Delete Game");
            row1.Controls.Add(deleteGameBtn);
            deleteGameBtn.Click += OnDeleteGameClick;

            var reloadBtn = CreateButton("Reload");
            row1.Controls.Add(reloadBtn);
            reloadBtn.Click += OnReloadClick;

            var saveTagsBtn1 = CreateButton("Save Tags");
            row1.Controls.Add(saveTagsBtn1);
            saveTagsBtn1.Click += OnSaveTagsClick;

            _mainLayout.Controls.Add(row1, 0, 0);

            // --- Row 2: 5-Column Tag Editor Bar ---
            _tagRowLayout = new TableLayoutPanel
            {
                Name = "tagRowLayout",
                Dock = DockStyle.Top,
                RowCount = 3,
                ColumnCount = 5,
                BackColor = Color.FromArgb(30, 30, 30),
                Padding = new Padding(4, 4, 4, 4),
                MinimumSize = new Size(0, 72),
            };
            _tagRowLayout.ColumnStyles.Add(new ColumnStyle { SizeType = SizeType.Percent, Width = 20 });
            _tagRowLayout.ColumnStyles.Add(new ColumnStyle { SizeType = SizeType.Percent, Width = 20 });
            _tagRowLayout.ColumnStyles.Add(new ColumnStyle { SizeType = SizeType.Percent, Width = 20 });
            _tagRowLayout.ColumnStyles.Add(new ColumnStyle { SizeType = SizeType.Percent, Width = 20 });
            _tagRowLayout.ColumnStyles.Add(new ColumnStyle { SizeType = SizeType.Percent, Width = 20 });
            _tagRowLayout.RowStyles.Add(new RowStyle { SizeType = SizeType.AutoSize });
            _tagRowLayout.RowStyles.Add(new RowStyle { SizeType = SizeType.AutoSize });
            _tagRowLayout.RowStyles.Add(new RowStyle { SizeType = SizeType.AutoSize });

            for (int i = 0; i < 5; i++)
            {
                int tagIndex = i;
                // Label row
                var label = new Label
                {
                    Text = $"Tag #{tagIndex + 1}:",
                    ForeColor = Color.White,
                    BackColor = Color.Transparent,
                    AutoSize = true,
                    TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                    Margin = new Padding(0, 2, 0, 0),
                };
                _tagRowLayout.Controls.Add(label, tagIndex, 0);

                // TextBox row
                var tagBox = new TextBox
                {
                    Name = $"tagBox{tagIndex}",
                    Dock = DockStyle.Top,
                    Height = 28,
                    ReadOnly = false,
                    BackColor = Color.FromArgb(50, 50, 50),
                    ForeColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Margin = new Padding(1),
                };
                _tagBoxes[tagIndex] = tagBox;
                tagBox.TextChanged += (s, e) => OnTagTextChanged(tagIndex);
                tagBox.KeyDown += TagBoxKeyDown;
                tagBox.Leave += (s, e) => NormalizeTagBox(tagIndex);
                _tagRowLayout.Controls.Add(tagBox, tagIndex, 1);
            }

            // Clear Tags + Find Tags buttons — centered below the 5 tag boxes
            var buttonRow = new FlowLayoutPanel
            {
                Name = "tagButtonRow",
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = false,
                Margin = new Padding(0, 10, 0, 4),
                Anchor = AnchorStyles.None,
                BackColor = Color.FromArgb(30, 30, 30),
            };

            var clearTagsBtn = new Button
            {
                Name = "clearTagsBtn",
                Text = "Clear Tags",
                AutoSize = true,
                MinimumSize = new Size(110, 32),
                Padding = new Padding(12, 4, 12, 4),
                Margin = new Padding(4, 0, 4, 0),
                BackColor = Color.FromArgb(50, 50, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleCenter,
            };
            clearTagsBtn.Click += OnClearTagsClick;
            buttonRow.Controls.Add(clearTagsBtn);

            var findTagsBtn = new Button
            {
                Name = "findTagsBtn",
                Text = "Find Tags",
                AutoSize = true,
                MinimumSize = new Size(110, 32),
                Padding = new Padding(12, 4, 12, 4),
                Margin = new Padding(4, 0, 4, 0),
                BackColor = Color.FromArgb(50, 50, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleCenter,
            };
            findTagsBtn.Click += OnFindTagsClick;
            buttonRow.Controls.Add(findTagsBtn);

            _tagRowLayout.Controls.Add(buttonRow, 0, 2);
            _tagRowLayout.SetColumnSpan(buttonRow, 5);

            _mainLayout.Controls.Add(_tagRowLayout, 0, 1);

            // --- Row 3: Destination Mode & Collapsible Output Folder ---
            var row3 = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 1,
                BackColor = Color.FromArgb(30, 30, 30),
                Padding = new Padding(5, 4, 5, 4),
            };
            row3.ColumnStyles.Add(new ColumnStyle { Width = 100, SizeType = SizeType.Percent });
            row3.RowStyles.Add(new RowStyle { Height = 50, SizeType = SizeType.Percent });
            row3.RowStyles.Add(new RowStyle { Height = 50, SizeType = SizeType.Percent });

            var destModeRow = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                BackColor = Color.FromArgb(30, 30, 30),
                Padding = new Padding(2),
            };
            destModeRow.Controls.Add(CreateLabel("Destination Mode:"));
            var destModeComboBox = new ComboBox
            {
                Name = "destModeComboBox",
                Width = 250,
                DropDownStyle = ComboBoxStyle.DropDown,
            };
            destModeComboBox.Items.Add("Rename in original folder");
            destModeComboBox.Items.Add("Send to custom output folder");
            destModeComboBox.SelectedIndexChanged += OnDestModeChanged;
            destModeRow.Controls.Add(destModeComboBox);
            row3.Controls.Add(destModeRow, 0, 0);

            var outputFolderRow = new FlowLayoutPanel
            {
                Name = "outputFolderRow",
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                BackColor = Color.FromArgb(30, 30, 30),
                Padding = new Padding(2, 2, 2, 4),
            };
            outputFolderRow.Controls.Add(CreateLabel("Output Folder:"));
            var outputFolderBox = new TextBox
            {
                Name = "outputFolderBox",
                Width = 300,
                ReadOnly = true,
                BackColor = Color.FromArgb(50, 50, 50),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
            };
            outputFolderRow.Controls.Add(outputFolderBox);
            var browseBtn = CreateButton("Browse");
            browseBtn.Click += OnBrowseClick;
            outputFolderRow.Controls.Add(browseBtn);
            row3.Controls.Add(outputFolderRow, 0, 1);
            _mainLayout.Controls.Add(row3, 0, 2);

            // --- Row 4: File Import Controls ---
            var row4 = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                BackColor = Color.FromArgb(30, 30, 30),
                Padding = new Padding(5, 4, 5, 4),
            };
            var selectVideosBtn = CreateButton("Select Videos");
            row4.Controls.Add(selectVideosBtn);
            selectVideosBtn.Click += OnSelectVideosClick;
            var selectFolderBtn = CreateButton("Select Folder");
            row4.Controls.Add(selectFolderBtn);
            selectFolderBtn.Click += OnSelectFolderClick;
            var clearListBtn = CreateButton("Clear List");
            row4.Controls.Add(clearListBtn);
            clearListBtn.Click += OnClearListClick;
            _mainLayout.Controls.Add(row4, 0, 3);

            // --- Row 5: Main File Queue ---
            var fileGrid = new DataGridView
            {
                Name = "fileGrid",
                Dock = DockStyle.Fill,
                AllowDrop = true,
                EnableHeadersVisualStyles = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                BackColor = Color.FromArgb(30, 30, 30),
                GridColor = Color.FromArgb(55, 55, 58),
                ForeColor = Color.White,
                RowHeadersVisible = false,
                CellBorderStyle = DataGridViewCellBorderStyle.None,
                BorderStyle = BorderStyle.None,
            };
            fileGrid.RowTemplate.Height = 25;
            fileGrid.EnableHeadersVisualStyles = false;
            fileGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(50, 50, 50);
            fileGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            fileGrid.DefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30);
            fileGrid.DefaultCellStyle.ForeColor = Color.White;
            fileGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            fileGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(50, 50, 50);
            fileGrid.BorderStyle = BorderStyle.None;
            fileGrid.Columns.Add("originalFilename", "Original Filename");
            fileGrid.Columns.Add("renamedPreview", "Renamed Preview");
            foreach (DataGridViewColumn col in fileGrid.Columns)
            {
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                col.FillWeight = 50;
            }
            fileGrid.DragEnter += FileGridDragEnter;
            fileGrid.DragDrop += FileGridDragDrop;
            _mainLayout.Controls.Add(fileGrid, 0, 4);

            // --- Row 6: Bottom Action Bar ---
            var row6 = new TableLayoutPanel
            {
                Name = "bottomBar",
                Dock = DockStyle.Fill,
                RowCount = 1,
                ColumnCount = 3,
                BackColor = Color.FromArgb(30, 30, 30),
                Padding = new Padding(8),
            };
            row6.ColumnStyles.Add(new ColumnStyle { SizeType = SizeType.Percent, Width = 33.33f });
            row6.ColumnStyles.Add(new ColumnStyle { SizeType = SizeType.Percent, Width = 33.34f });
            row6.ColumnStyles.Add(new ColumnStyle { SizeType = SizeType.Percent, Width = 33.33f });
            row6.RowStyles.Add(new RowStyle { SizeType = SizeType.AutoSize });

            var buttonPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 1,
                ColumnCount = 3,
                BackColor = Color.FromArgb(30, 30, 30),
                Padding = new Padding(5),
                Anchor = AnchorStyles.None,
            };
            buttonPanel.ColumnStyles.Add(new ColumnStyle { SizeType = SizeType.Percent, Width = 33.33f });
            buttonPanel.ColumnStyles.Add(new ColumnStyle { SizeType = SizeType.Percent, Width = 33.34f });
            buttonPanel.ColumnStyles.Add(new ColumnStyle { SizeType = SizeType.Percent, Width = 33.33f });
            var renameAllBtn = new Button
            {
                Name = "renameAllBtn",
                Text = "Rename All",
                MinimumSize = new Size(140, 34),
                Size = new Size(140, 34),
                BackColor = Color.FromArgb(50, 50, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleCenter,
                Anchor = AnchorStyles.None,
            };
            buttonPanel.Controls.Add(renameAllBtn, 0, 0);
            buttonPanel.SetColumnSpan(renameAllBtn, 3);
            renameAllBtn.Click += OnRenameAllClick;

            row6.Controls.Add(buttonPanel, 1, 0);
            _mainLayout.Controls.Add(row6, 0, 5);

            this.Controls.Add(_mainLayout);

            // Wire drag-and-drop on the MainForm itself (for dropping files/folders onto the form background)
            this.AllowDrop = true;
            this.DragEnter += MainFormDragEnter;
            this.DragDrop += MainFormDragDrop;

            // Ensure hashtags.json exists and load game list
            EnsureHashtagsFile();
            LoadGameList();
            UpdateTagBar();

            // Load persisted settings
            LoadConfig();

            // Apply dark theme to all controls recursively
            ApplyDarkTheme(this);
            // Apply button-specific theming after dark theme overrides
            ApplyTheme();
        }

        private static readonly HashSet<string> VideoExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".mp4", ".mkv", ".mov", ".avi", ".webm", ".m4v", ".wmv"
        };

        private static bool IsVideoFile(string path)
        {
            return VideoExtensions.Contains(Path.GetExtension(path));
        }

        private void OnSelectVideosClick(object? sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Multiselect = true,
                Filter = "Video Files (*.mp4;*.mkv;*.mov;*.avi;*.webm;*.m4v;*.wmv)|*.mp4;*.mkv;*.mov;*.avi;*.webm;*.m4v;*.wmv|All Files (*.*)|*.*",
                Title = "Select Video Files",
            };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                foreach (var fileName in dlg.FileNames)
                {
                    AddFileToQueue(fileName);
                }
            }
        }

        private void OnSelectFolderClick(object? sender, EventArgs e)
        {
            using var dlg = new FolderBrowserDialog();
            dlg.Description = "Select a folder containing video files";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                var dir = dlg.SelectedPath;
                var files = Directory.EnumerateFiles(dir, "*.*", SearchOption.AllDirectories)
                    .Where(f => IsVideoFile(f))
                    .ToArray();
                foreach (var file in files)
                {
                    AddFileToQueue(file);
                }
            }
        }

        private void OnClearListClick(object? sender, EventArgs e)
        {
            var fileGrid = (DataGridView)Controls.Find("fileGrid", true)[0];
            fileGrid.Rows.Clear();
            UpdateLivePreview();
        }

        private void AddFileToQueue(string filePath)
        {
            var fileGrid = (DataGridView)Controls.Find("fileGrid", true)[0];

            // Prevent duplicate file paths
            foreach (DataGridViewRow row in fileGrid.Rows)
            {
                if (row.Tag?.ToString() == filePath)
                {
                    return;
                }
            }

            var fileName = Path.GetFileName(filePath);
            var rowIdx = fileGrid.Rows.Add(fileName, fileName);
            fileGrid.Rows[rowIdx].Tag = filePath;

            // Auto-populate Renamed Preview
            UpdateLivePreview();
        }

        private void MainFormDragEnter(object? sender, DragEventArgs e)
        {
            // Accept drag if data contains file paths or text (filenames)
            try
            {
                if (e.Data?.GetDataPresent(DataFormats.FileDrop) == true)
                {
                    e.Effect = DragDropEffects.Copy;
                }
                else
                {
                    e.Effect = DragDropEffects.None;
                }
            }
            catch
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void MainFormDragDrop(object? sender, DragEventArgs e)
        {
            ProcessDragDrop(e);
        }

        private void FileGridDragEnter(object sender, DragEventArgs e)
        {
            // Accept drag if data contains file paths or text (filenames)
            try
            {
                if (e.Data?.GetDataPresent(DataFormats.FileDrop) == true)
                {
                    e.Effect = DragDropEffects.Copy;
                }
                else
                {
                    e.Effect = DragDropEffects.None;
                }
            }
            catch
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void FileGridDragDrop(object sender, DragEventArgs e)
        {
            ProcessDragDrop(e);
        }

        private void ProcessDragDrop(DragEventArgs e)
        {
            // Extract file paths from drag data
            var paths = new List<string>();

            // Try getting file paths via DataFormats.FileDrop (standard Windows file drag)
            if (e.Data?.GetDataPresent(DataFormats.FileDrop) == true)
            {
                var files = e.Data.GetData(DataFormats.FileDrop) as string[];
                if (files != null)
                {
                    foreach (var path in files)
                    {
                        if (!string.IsNullOrEmpty(path))
                        {
                            paths.Add(path);
                        }
                    }
                }
            }

            foreach (var path in paths)
            {
                if (File.Exists(path) && IsVideoFile(path))
                {
                    AddFileToQueue(path);
                }
                else if (Directory.Exists(path))
                {
                    // It's a folder — scan recursively for video files
                    var dirFiles = Directory.EnumerateFiles(path, "*.*", SearchOption.AllDirectories)
                        .Where(f => IsVideoFile(f))
                        .ToArray();
                    foreach (var file in dirFiles)
                    {
                        AddFileToQueue(file);
                    }
                }
            }
        }

        private void OnRenameAllClick(object? sender, EventArgs e)
        {
            var fileGrid = (DataGridView)Controls.Find("fileGrid", true)[0];
            var rows = new List<DataGridViewRow>();
            foreach (DataGridViewRow row in fileGrid.Rows)
            {
                rows.Add(row);
            }
            if (rows.Count == 0) return;
            ExecuteRename(rows);
        }

        private void ExecuteRename(List<DataGridViewRow> rows)
        {
            var destModeComboBox = (ComboBox)Controls.Find("destModeComboBox", true)[0];
            var outputFolderBox = (TextBox)Controls.Find("outputFolderBox", true)[0];
            var destMode = destModeComboBox.SelectedItem?.ToString() ?? "Rename in original folder";
            var outputFolder = outputFolderBox.Text?.Trim() ?? "";

            int renamedCount = 0;
            int skippedCount = 0;
            int failedCount = 0;
            var skippedFiles = new List<string>();
            var failedFiles = new List<string>();
            var pathUpdates = new Dictionary<string, string>();
            var successfullyRenamedRows = new List<DataGridViewRow>();

            // Deduplicate rows by path before processing
            var seenPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var uniqueRows = new List<DataGridViewRow>();
            foreach (var row in rows)
            {
                var path = row.Tag?.ToString() ?? "";
                if (!string.IsNullOrEmpty(path) && !seenPaths.Contains(path))
                {
                    seenPaths.Add(path);
                    uniqueRows.Add(row);
                }
            }

            foreach (var row in uniqueRows)
            {
                var originalPath = row.Tag?.ToString() ?? row.Cells["originalFilename"].Value?.ToString() ?? "";
                var renamedPreview = row.Cells["renamedPreview"].Value?.ToString() ?? "";

                // Skip empty/null rows without incrementing skipped count
                if (string.IsNullOrEmpty(originalPath))
                {
                    continue;
                }

                if (!File.Exists(originalPath))
                {
                    skippedCount++;
                    skippedFiles.Add($"{Path.GetFileName(originalPath)} (file not found)");
                    continue;
                }

                string targetPath;
                try
                {
                    if (destMode == "Send to custom output folder")
                    {
                        string destDir;
                        if (string.IsNullOrWhiteSpace(outputFolder))
                        {
                            destDir = Path.GetDirectoryName(originalPath)!;
                        }
                        else
                        {
                            destDir = outputFolder;
                            if (!Directory.Exists(destDir))
                            {
                                skippedCount++;
                                skippedFiles.Add($"{Path.GetFileName(originalPath)} (output folder missing)");
                                continue;
                            }
                        }
                        targetPath = ResolveCollision(destDir, renamedPreview);
                        if (destDir == Path.GetDirectoryName(originalPath))
                        {
                            if (targetPath != originalPath)
                            {
                                File.Move(originalPath, targetPath);
                            }
                        }
                        else
                        {
                            File.Copy(originalPath, targetPath, true);
                        }
                        pathUpdates[originalPath] = targetPath;
                    }
                    else
                    {
                        var dir = Path.GetDirectoryName(originalPath);
                        targetPath = ResolveCollision(dir, renamedPreview);
                        if (targetPath != originalPath)
                        {
                            File.Move(originalPath, targetPath);
                        }
                        pathUpdates[originalPath] = targetPath;
                    }
                    renamedCount++;
                    successfullyRenamedRows.Add(row);
                }
                catch (Exception)
                {
                    failedCount++;
                    failedFiles.Add($"{Path.GetFileName(originalPath)} (rename failed)");
                }
            }

            // Update the queue with new paths
            foreach (var row in rows)
            {
                var originalPath = row.Tag?.ToString() ?? row.Cells["originalFilename"].Value?.ToString() ?? "";
                if (pathUpdates.ContainsKey(originalPath))
                {
                    row.Tag = pathUpdates[originalPath];
                    row.Cells["originalFilename"].Value = Path.GetFileName(pathUpdates[originalPath]);
                }
            }

            // Remove successfully renamed rows from the queue
            var fileGrid = (DataGridView)Controls.Find("fileGrid", true)[0];
            var rowsToRemove = new List<DataGridViewRow>();
            foreach (var row in successfullyRenamedRows)
            {
                rowsToRemove.Add(row);
            }
            foreach (DataGridViewRow row in rowsToRemove)
            {
                fileGrid.Rows.Remove(row);
            }

            // Show completion popup
            using var popup = new CompletionPopup(renamedCount, skippedCount, failedCount);
            popup.ShowDialog(this);
        }

        private string ResolveCollision(string directory, string fileName)
        {
            var targetPath = Path.Combine(directory, fileName);

            if (!File.Exists(targetPath))
            {
                return targetPath;
            }

            var dotIndex = fileName.LastIndexOf('.');
            var nameWithoutExt = dotIndex > 0 ? fileName.Substring(0, dotIndex) : fileName;
            var extension = dotIndex > 0 ? fileName.Substring(dotIndex) : "";

            int counter = 1;
            while (true)
            {
                var newName = $"{nameWithoutExt} ({counter}){extension}";
                targetPath = Path.Combine(directory, newName);
                if (!File.Exists(targetPath))
                {
                    return targetPath;
                }
                counter++;
            }
        }

        private class SaveTagsConfirmationDialog : Form
        {
            private readonly string _gameName;

            public SaveTagsConfirmationDialog(string gameName)
            {
                _gameName = gameName;

                this.Text = "Save Tags";
                this.Size = new Size(380, 180);
                this.StartPosition = FormStartPosition.CenterParent;
                this.FormBorderStyle = FormBorderStyle.FixedDialog;
                this.MaximizeBox = false;
                this.MinimizeBox = false;
                this.BackColor = Color.FromArgb(30, 30, 30);
                this.ForeColor = Color.White;

                // Success icon / message
                var messageLabel = new Label
                {
                    Text = $"Tags saved for '{_gameName}'",
                    Location = new Point(10, 20),
                    Size = new Size(350, 40),
                    ForeColor = Color.Green,
                    BackColor = Color.Transparent,
                    Font = new Font(this.Font.FontFamily, 11, FontStyle.Bold),
                    TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                };
                this.Controls.Add(messageLabel);

                var subLabel = new Label
                {
                    Text = "Your hashtags have been updated successfully.",
                    Location = new Point(10, 65),
                    Size = new Size(350, 30),
                    ForeColor = Color.LightGray,
                    BackColor = Color.Transparent,
                    TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                };
                this.Controls.Add(subLabel);

                // Close button
                var closeBtn = new Button
                {
                    Text = "OK",
                    Size = new Size(75, 28),
                    Location = new Point(150, 110),
                    BackColor = Color.FromArgb(50, 50, 50),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                };
                closeBtn.Click += (s, e) => { this.DialogResult = DialogResult.OK; this.Close(); };
                this.Controls.Add(closeBtn);
            }
        }

        private class CompletionPopup : Form
        {
            private readonly int _renamedCount;
            private readonly int _skippedCount;
            private readonly int _failedCount;

            public CompletionPopup(int renamedCount, int skippedCount, int failedCount)
            {
                _renamedCount = renamedCount;
                _skippedCount = skippedCount;
                _failedCount = failedCount;

                this.Text = "Rename Complete";
                this.AutoSize = true;
                this.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                this.MinimumSize = new Size(360, 185);
                this.Padding = new Padding(24, 20, 24, 20);
                this.StartPosition = FormStartPosition.CenterParent;
                this.FormBorderStyle = FormBorderStyle.FixedDialog;
                this.MaximizeBox = false;
                this.MinimizeBox = false;
                this.BackColor = Color.FromArgb(30, 30, 30);
                this.ForeColor = Color.White;

                // 2-row auto-size TableLayoutPanel for responsive, unclipped layout
                var layout = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    RowCount = 2,
                    ColumnCount = 1,
                    BackColor = Color.FromArgb(30, 30, 30),
                    Padding = new Padding(28, 22, 28, 24),
                };
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
                layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

                // Summary label — conditional text based on counts
                var summaryText = _skippedCount == 0 && _failedCount == 0
                    ? $"Rename Successful! ({_renamedCount} {(_renamedCount == 1 ? "file" : "files")})"
                    : $"Renamed: {_renamedCount}"
                      + (_skippedCount > 0 ? $" | Skipped: {_skippedCount}" : "")
                      + (_failedCount > 0 ? $" | Errors: {_failedCount}" : "");
                var summaryLabel = new Label
                {
                    Text = summaryText,
                    ForeColor = Color.White,
                    BackColor = Color.Transparent,
                    Font = new Font(this.Font.FontFamily, 12, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Anchor = AnchorStyles.None,
                    AutoSize = true,
                    MaximumSize = new Size(420, 0),
                };
                layout.Controls.Add(summaryLabel, 0, 0);

                // OK button — centered, auto-sized, with proper margin and anchor
                var okBtn = new Button
                {
                    Text = "OK",
                    Size = new Size(100, 34),
                    Margin = new Padding(0, 16, 0, 8),
                    BackColor = Color.FromArgb(50, 50, 50),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Anchor = AnchorStyles.None,
                };
                okBtn.Click += (s, e) => { this.DialogResult = DialogResult.OK; this.Close(); };
                layout.Controls.Add(okBtn, 0, 1);

                this.Controls.Add(layout);
            }
        }
    }
}
