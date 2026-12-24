using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace HashTagger
{
    public partial class MainForm : Form
    {
        private Dictionary<string, List<string>> _gameTags = new();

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

        private string GetDataPath() => Path.Combine(AppContext.BaseDirectory, "hashtags.json");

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

            var json = File.ReadAllText(path);
            using var doc = JsonDocument.Parse(json);

            _gameTags = new Dictionary<string, List<string>>();
            var gameComboBox = (ComboBox)Controls.Find("gameComboBox", true)[0];
            gameComboBox.Items.Clear();

            foreach (var gameProp in doc.RootElement.GetProperty("games").EnumerateObject())
            {
                var gameName = gameProp.Name;
                var tags = new List<string>();
                foreach (var tag in gameProp.Value.EnumerateArray())
                {
                    tags.Add(tag.GetString());
                }
                _gameTags[gameName] = tags;
                gameComboBox.Items.Add(gameName);
            }

            if (gameComboBox.Items.Count > 0)
            {
                gameComboBox.SelectedIndex = 0;
            }
        }

        private void OnAddGameClick(object sender, EventArgs e)
        {
            using var dialog = new GameInputDialog();
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                var gameName = dialog.GameName.Trim();
                if (string.IsNullOrEmpty(gameName)) return;

                var path = GetDataPath();
                using var doc = JsonDocument.Parse(File.ReadAllText(path));

                if (!doc.RootElement.TryGetProperty(gameName, out _))
                {
                    var newGames = new Dictionary<string, List<string>>(_gameTags);
                    newGames[gameName] = new List<string>();
                    var rebuilt = JsonSerializer.Serialize(new { games = newGames }, new JsonSerializerOptions { WriteIndented = true });
                    File.WriteAllText(path, rebuilt);
                }

                LoadGameList();
            }
        }

        private void OnDeleteGameClick(object sender, EventArgs e)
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

                var newJson = JsonSerializer.Serialize(new { games = newGames }, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(path, newJson);

                _gameTags.Remove(selectedGame);
                gameComboBox.Items.Remove(selectedGame);

                if (gameComboBox.Items.Count > 0)
                {
                    gameComboBox.SelectedIndex = 0;
                }
            }
        }

        private void OnReloadClick(object sender, EventArgs e)
        {
            LoadGameList();
        }

        private void OnGameSelectedChanged(object sender, EventArgs e)
        {
            UpdateTagBar();
            UpdateLivePreview();
        }

        private void UpdateTagBar()
        {
            var gameComboBox = (ComboBox)Controls.Find("gameComboBox", true)[0];
            var selectedGame = gameComboBox.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedGame)) return;

            // Derive Tag #1 as #GameNameNoSpaces
            var gameNameNoSpaces = string.Concat(selectedGame.Split(new char[] { ' ' }));
            var tag1Box = (TextBox)Controls.Find("tag1Box", true)[0];
            tag1Box.Text = "#" + gameNameNoSpaces;

            // Populate Tag #2 through Tag #5 from the game's hashtag array
            var tags = new List<string>();
            if (_gameTags.ContainsKey(selectedGame))
            {
                tags = _gameTags[selectedGame];
            }

            for (int i = 2; i <= 5; i++)
            {
                var tagBox = (TextBox)Controls.Find($"tag{i}Box", true)[0];
                if (i - 1 < tags.Count)
                {
                    tagBox.Text = tags[i - 1];
                }
                else
                {
                    tagBox.Text = "";
                }
            }
        }

        private void OnSaveTagsClick(object sender, EventArgs e)
        {
            var gameComboBox = (ComboBox)Controls.Find("gameComboBox", true)[0];
            var selectedGame = gameComboBox.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedGame)) return;

            // Collect tags from Tag #1 through Tag #5
            var tags = new List<string>();
            for (int i = 1; i <= 5; i++)
            {
                var tagBox = (TextBox)Controls.Find($"tag{i}Box", true)[0];
                var tag = tagBox.Text.Trim();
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
            var newJson = JsonSerializer.Serialize(new { games = existingGames }, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, newJson);

            // Refresh internal state
            _gameTags[selectedGame] = tags;
        }

        private void BuildRenamedPreview(DataGridView fileGrid)
        {
            var gameComboBox = (ComboBox)Controls.Find("gameComboBox", true)[0];
            var selectedGame = gameComboBox.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedGame)) return;

            // Collect all non-empty tags from Tag #1 through Tag #5
            var tags = new List<string>();
            for (int i = 1; i <= 5; i++)
            {
                var tagBox = (TextBox)Controls.Find($"tag{i}Box", true)[0];
                var tag = tagBox.Text.Trim();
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

                // Get all non-empty hashtags (up to 5)
                var applicableTags = new List<string>();
                foreach (var tag in tags)
                {
                    // Skip any hashtag already present in the original filename (case-insensitive)
                    if (originalFilename.IndexOf(tag, StringComparison.OrdinalIgnoreCase) >= 0)
                        continue;
                    applicableTags.Add(tag);
                }

                // Build the renamed preview: append hashtags right before the extension
                var preview = fileNameWithoutExt;
                foreach (var tag in applicableTags)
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

                _okButton = CreateStyledButton("OK");
                _okButton.Location = new Point(180, 80);
                this.Controls.Add(_okButton);
                _okButton.Click += (s, e) => { this.DialogResult = DialogResult.OK; this.Close(); };

                _cancelButton = CreateStyledButton("Cancel");
                _cancelButton.Location = new Point(260, 80);
                this.Controls.Add(_cancelButton);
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

                var okBtn = new Button
                {
                    Text = "Delete",
                    Size = new Size(75, 28),
                    Location = new Point(130, 130),
                    BackColor = Color.FromArgb(180, 50, 50),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                };
                this.Controls.Add(okBtn);
                okBtn.Click += (s, e) => { this.DialogResult = DialogResult.OK; this.Close(); };

                var cancelBtn = new Button
                {
                    Text = "Cancel",
                    Size = new Size(75, 28),
                    Location = new Point(210, 130),
                    BackColor = Color.FromArgb(50, 50, 50),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                };
                this.Controls.Add(cancelBtn);
                cancelBtn.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            }
        }

        public MainForm()
        {
            this.Text = "HashTagger";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Create the 6-row docked TableLayoutPanel
            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 6,
                ColumnCount = 1,
                BackColor = Color.FromArgb(30, 30, 30),
            };

            // Set column to 100% width
            mainLayout.ColumnStyles.Add(new ColumnStyle { Width = 100, SizeType = SizeType.Percent });

            // Set row heights proportionally
            mainLayout.RowStyles.Add(new RowStyle { Height = 15, SizeType = SizeType.Percent });
            mainLayout.RowStyles.Add(new RowStyle { Height = 15, SizeType = SizeType.Percent });
            mainLayout.RowStyles.Add(new RowStyle { Height = 15, SizeType = SizeType.Percent });
            mainLayout.RowStyles.Add(new RowStyle { Height = 10, SizeType = SizeType.Percent });
            mainLayout.RowStyles.Add(new RowStyle { Height = 35, SizeType = SizeType.Percent });
            mainLayout.RowStyles.Add(new RowStyle { Height = 10, SizeType = SizeType.Percent });

            // --- Row 1: Game Selector Bar ---
            var row1 = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                BackColor = Color.FromArgb(30, 30, 30),
                Padding = new Padding(5),
            };
            row1.Controls.Add(CreateLabel("Game:"));
            var gameComboBox = new ComboBox { Name = "gameComboBox", Width = 200, DropDownStyle = ComboBoxStyle.DropDown };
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

            mainLayout.Controls.Add(row1, 0, 0);

            // --- Row 2: 5-Tag Editor Bar ---
            var row2 = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                BackColor = Color.FromArgb(30, 30, 30),
                Padding = new Padding(5),
            };
            for (int i = 1; i <= 5; i++)
            {
                row2.Controls.Add(CreateLabel($"Tag #{i}:"));
                var tagBox = new TextBox
                {
                    Name = $"tag{i}Box",
                    Width = 180,
                    ReadOnly = (i == 1),
                    BackColor = Color.FromArgb(50, 50, 50),
                    ForeColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                };
                tagBox.TextChanged += (s, e) => UpdateLivePreview();
                row2.Controls.Add(tagBox);
            }
            var saveTagsBtn = CreateButton("Save Tags");
            row2.Controls.Add(saveTagsBtn);
            saveTagsBtn.Click += OnSaveTagsClick;
            mainLayout.Controls.Add(row2, 0, 1);

            // --- Row 3: Destination Mode & Collapsible Output Folder ---
            var row3 = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 1,
                BackColor = Color.FromArgb(30, 30, 30),
                Padding = new Padding(5),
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
            destModeRow.Controls.Add(destModeComboBox);
            row3.Controls.Add(destModeRow, 0, 0);

            var outputFolderRow = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                BackColor = Color.FromArgb(30, 30, 30),
                Padding = new Padding(2),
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
            outputFolderRow.Controls.Add(CreateButton("Browse"));
            row3.Controls.Add(outputFolderRow, 0, 1);
            mainLayout.Controls.Add(row3, 0, 2);

            // --- Row 4: File Import Controls ---
            var row4 = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                BackColor = Color.FromArgb(30, 30, 30),
                Padding = new Padding(5),
            };
            row4.Controls.Add(CreateButton("Select Videos"));
            row4.Controls.Add(CreateButton("Select Folder"));
            row4.Controls.Add(CreateButton("Remove Selected"));
            row4.Controls.Add(CreateButton("Clear List"));
            mainLayout.Controls.Add(row4, 0, 3);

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
                ForeColor = Color.White,
                RowHeadersVisible = false,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(50, 50, 50),
                    ForeColor = Color.White,
                    Font = new Font(this.Font.FontFamily, 9, FontStyle.Regular),
                },
                CellBorderStyle = DataGridViewCellBorderStyle.None,
            };
            fileGrid.Columns.Add("originalFilename", "Original Filename");
            fileGrid.Columns.Add("renamedPreview", "Renamed Preview");
            mainLayout.Controls.Add(fileGrid, 0, 4);

            // --- Row 6: Bottom Action Bar ---
            var row6 = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.RightToLeft,
                AutoSize = true,
                BackColor = Color.FromArgb(30, 30, 30),
                Padding = new Padding(5),
            };
            row6.Controls.Add(CreateButton("Rename Selected"));
            row6.Controls.Add(CreateButton("Rename All"));
            mainLayout.Controls.Add(row6, 0, 5);

            this.Controls.Add(mainLayout);

            // Ensure hashtags.json exists and load game list
            EnsureHashtagsFile();
            LoadGameList();
            UpdateTagBar();

            // Apply dark theme to all controls recursively
            ApplyDarkTheme(this);
        }
    }
}
