using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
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
        private string GetSettingsPath() => Path.Combine(AppContext.BaseDirectory, "settings.json");

        private void EnsureSettingsFile()
        {
            var path = GetSettingsPath();
            if (!File.Exists(path) || File.ReadAllText(path).Trim() == "")
            {
                var settings = new { selectedGame = "", destinationMode = "Rename in original folder", outputFolder = "" };
                var options = new JsonSerializerOptions { WriteIndented = true };
                File.WriteAllText(path, JsonSerializer.Serialize(settings, options));
            }
        }

        private void LoadSettings()
        {
            var path = GetSettingsPath();
            if (!File.Exists(path)) { EnsureSettingsFile(); }

            var json = File.ReadAllText(path);
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var destModeComboBox = (ComboBox)Controls.Find("destModeComboBox", true)[0];
            var destMode = root.TryGetProperty("destinationMode", out var dm) ? dm.GetString() ?? "Rename in original folder" : "Rename in original folder";
            destModeComboBox.SelectedItem = destModeComboBox.Items.Cast<object>().FirstOrDefault(i => i.ToString() == destMode) ?? destMode;

            var outputFolderBox = (TextBox)Controls.Find("outputFolderBox", true)[0];
            var outputFolder = root.TryGetProperty("outputFolder", out var of) ? of.GetString() ?? "" : "";
            outputFolderBox.Text = outputFolder;

            OnDestModeChanged(null, EventArgs.Empty);
        }

        private void SaveSettings()
        {
            var destModeComboBox = (ComboBox)Controls.Find("destModeComboBox", true)[0];
            var outputFolderBox = (TextBox)Controls.Find("outputFolderBox", true)[0];

            var settings = new {
                destinationMode = destModeComboBox.SelectedItem?.ToString() ?? "Rename in original folder",
                outputFolder = outputFolderBox.Text ?? ""
            };
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(GetSettingsPath(), JsonSerializer.Serialize(settings, options));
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

        private void OnDestModeChanged(object sender, EventArgs e)
        {
            var destModeComboBox = (ComboBox)Controls.Find("destModeComboBox", true)[0];
            var outputFolderRow = (FlowLayoutPanel)Controls.Find("outputFolderRow", true)[0];

            bool isCustomFolder = destModeComboBox.SelectedItem?.ToString() == "Send to custom output folder";

            // Hide/collapse output folder sub-row when "Rename in original folder" is selected
            outputFolderRow.Visible = isCustomFolder;

            // Save settings on change
            SaveSettings();
        }

        private void OnBrowseClick(object sender, EventArgs e)
        {
            using var picker = new FolderPickerDialog();
            if (picker.ShowDialog(this) == DialogResult.OK)
            {
                var outputFolderBox = (TextBox)Controls.Find("outputFolderBox", true)[0];
                outputFolderBox.Text = picker.SelectedFolder;
                SaveSettings();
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

        private class FolderPickerDialog : Form
        {
            private ListView _folderListView;
            private Button _okButton, _cancelButton;
            private string _selectedFolder = "";

            public string SelectedFolder => _selectedFolder;

            public FolderPickerDialog()
            {
                this.Text = "Select Output Folder";
                this.Size = new Size(500, 440);
                this.StartPosition = FormStartPosition.CenterParent;
                this.FormBorderStyle = FormBorderStyle.FixedDialog;
                this.MaximizeBox = false;
                this.MinimizeBox = false;
                this.BackColor = Color.FromArgb(30, 30, 30);
                this.ForeColor = Color.White;

                var label = new Label
                {
                    Text = "Browse for output folder:",
                    Location = new Point(10, 10),
                    Size = new Size(460, 25),
                    ForeColor = Color.White,
                    BackColor = Color.Transparent,
                    AutoSize = false,
                };
                this.Controls.Add(label);

                _folderListView = new ListView
                {
                    Location = new Point(10, 40),
                    Size = new Size(460, 300),
                    View = View.Details,
                    FullRowSelect = true,
                    BackColor = Color.FromArgb(50, 50, 50),
                    ForeColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Sorting = SortOrder.Ascending,
                };
                _folderListView.Columns.Add("Path", 400, HorizontalAlignment.Left);
                _folderListView.SelectedIndexChanged += (s, e) =>
                {
                    if (_folderListView.SelectedItems.Count > 0)
                    {
                        _selectedFolder = _folderListView.SelectedItems[0].Text;
                    }
                };

                // Populate with common root drives and user folders
                PopulateFolderList();

                this.Controls.Add(_folderListView);

                // Add "Browse..." button for navigating deeper
                var browseBtn = new Button
                {
                    Text = "... Browse ...",
                    Size = new Size(460, 25),
                    Location = new Point(10, 345),
                    BackColor = Color.FromArgb(50, 50, 50),
                    ForeColor = Color.LightGray,
                    FlatStyle = FlatStyle.Flat,
                };
                this.Controls.Add(browseBtn);
                browseBtn.Click += (s, e) =>
                {
                    using var bDialog = new FolderBrowserDialog();
                    bDialog.Description = "Choose a folder";
                    bDialog.RootFolder = Environment.SpecialFolder.MyComputer;
                    if (bDialog.ShowDialog() == DialogResult.OK && !string.IsNullOrEmpty(bDialog.SelectedPath))
                    {
                        AddFolderToTree(bDialog.SelectedPath);
                    }
                };

                _okButton = CreateStyledButton("OK");
                _okButton.Location = new Point(320, 380);
                this.Controls.Add(_okButton);
                _okButton.Click += (s, e) => { this.DialogResult = DialogResult.OK; this.Close(); };

                _cancelButton = CreateStyledButton("Cancel");
                _cancelButton.Location = new Point(400, 380);
                this.Controls.Add(_cancelButton);
                _cancelButton.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            }

            private void PopulateFolderList()
            {
                _folderListView.Items.Clear();

                // Add root drives
                foreach (var drive in DriveInfo.GetDrives())
                {
                    if (drive.DriveType == DriveType.Removable || drive.DriveType == DriveType.Fixed)
                    {
                        var item = new ListViewItem(drive.Name)
                        {
                            Tag = drive.RootDirectory,
                        };
                        _folderListView.Items.Add(item);
                    }
                }

                // Add common user folders
                var userFolders = new[] { "Desktop", "Documents", "Downloads", "Videos" };
                var userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                foreach (var folder in userFolders)
                {
                    var fullPath = Path.Combine(userProfile, folder);
                    if (Directory.Exists(fullPath))
                    {
                        var item = new ListViewItem(fullPath)
                        {
                            Tag = new DirectoryInfo(fullPath),
                        };
                        _folderListView.Items.Add(item);
                    }
                }

                // Add "Browse..." button for navigating deeper
                var browseBtn = new Button
                {
                    Text = "... Browse ...",
                    Size = new Size(460, 25),
                    Location = new Point(10, 345),
                    BackColor = Color.FromArgb(50, 50, 50),
                    ForeColor = Color.LightGray,
                    FlatStyle = FlatStyle.Flat,
                };
                this.Controls.Add(browseBtn);
                browseBtn.Click += (s, e) =>
                {
                    using var bDialog = new FolderBrowserDialog();
                    bDialog.Description = "Choose a folder";
                    bDialog.RootFolder = Environment.SpecialFolder.MyComputer;
                    if (bDialog.ShowDialog() == DialogResult.OK && !string.IsNullOrEmpty(bDialog.SelectedPath))
                    {
                        AddFolderToTree(bDialog.SelectedPath);
                    }
                };
            }

            private void AddFolderToTree(string path)
            {
                // Check if already in list
                foreach (ListViewItem existing in _folderListView.Items)
                {
                    if (existing.Text == path) return;
                }

                var item = new ListViewItem(path)
                {
                    Tag = new DirectoryInfo(path),
                };
                _folderListView.Items.Add(item);
                _folderListView.Items[_folderListView.Items.Count - 1].Selected = true;
                _selectedFolder = path;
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
            var browseBtn = CreateButton("Browse");
            browseBtn.Click += OnBrowseClick;
            outputFolderRow.Controls.Add(browseBtn);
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
            var selectVideosBtn = CreateButton("Select Videos");
            row4.Controls.Add(selectVideosBtn);
            selectVideosBtn.Click += OnSelectVideosClick;
            var selectFolderBtn = CreateButton("Select Folder");
            row4.Controls.Add(selectFolderBtn);
            selectFolderBtn.Click += OnSelectFolderClick;
            var removeSelectedBtn = CreateButton("Remove Selected");
            row4.Controls.Add(removeSelectedBtn);
            removeSelectedBtn.Click += OnRemoveSelectedClick;
            var clearListBtn = CreateButton("Clear List");
            row4.Controls.Add(clearListBtn);
            clearListBtn.Click += OnClearListClick;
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
            fileGrid.DragEnter += FileGridDragEnter;
            fileGrid.DragDrop += FileGridDragDrop;
            mainLayout.Controls.Add(fileGrid, 0, 4);

            // --- Row 6: Bottom Action Bar ---
            var row6 = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.RightToLeft,
                AutoSize = true,
                BackColor = Color.FromArgb(30, 30, 30),
                Padding = new Padding(5),
            };
            var renameSelectedBtn = CreateButton("Rename Selected");
            row6.Controls.Add(renameSelectedBtn);
            renameSelectedBtn.Click += OnRenameSelectedClick;
            var renameAllBtn = CreateButton("Rename All");
            row6.Controls.Add(renameAllBtn);
            renameAllBtn.Click += OnRenameAllClick;
            mainLayout.Controls.Add(row6, 0, 5);

            this.Controls.Add(mainLayout);

            // Ensure hashtags.json exists and load game list
            EnsureHashtagsFile();
            LoadGameList();
            UpdateTagBar();

            // Load persisted settings
            LoadSettings();

            // Apply dark theme to all controls recursively
            ApplyDarkTheme(this);
        }

        private static readonly HashSet<string> VideoExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".mp4", ".mkv", ".mov", ".avi", ".webm"
        };

        private static bool IsVideoFile(string path)
        {
            return VideoExtensions.Contains(Path.GetExtension(path));
        }

        private void OnSelectVideosClick(object sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Multiselect = true,
                Filter = "Video Files|.mp4|.mkv|.mov|.avi|.webm",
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

        private void OnSelectFolderClick(object sender, EventArgs e)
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

        private void OnRemoveSelectedClick(object sender, EventArgs e)
        {
            var fileGrid = (DataGridView)Controls.Find("fileGrid", true)[0];
            var rowsToRemove = new List<DataGridViewRow>();
            foreach (DataGridViewRow row in fileGrid.Rows)
            {
                if (row.Selected)
                {
                    rowsToRemove.Add(row);
                }
            }
            foreach (DataGridViewRow row in rowsToRemove)
            {
                fileGrid.Rows.Remove(row);
            }
            UpdateLivePreview();
        }

        private void OnClearListClick(object sender, EventArgs e)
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
                var existingPath = row.Cells["originalFilename"].Value?.ToString() ?? "";
                if (existingPath.Equals(filePath, StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }
            }

            var fileName = Path.GetFileName(filePath);
            fileGrid.Rows.Add(filePath, fileName);

            // Auto-populate Renamed Preview
            UpdateLivePreview();
        }

        private void FileGridDragEnter(object sender, DragEventArgs e)
        {
            // Accept drag if data contains file paths or text (filenames)
            try
            {
                if (e.Data.GetDataPresent(typeof(string)) || e.Data.GetDataPresent(DataFormats.Text))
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
            // Extract file paths from drag data
            var paths = new List<string>();

            // Try getting file paths via DataFormats.Text (standard Windows file drag)
            var textData = e.Data.GetData(DataFormats.Text);
            if (textData is string filePaths)
            {
                foreach (var line in filePaths.Split('\n'))
                {
                    var path = line.Trim().Trim('\r', '\0');
                    if (!string.IsNullOrEmpty(path))
                    {
                        paths.Add(path);
                    }
                }
            }

            // Try Text format as fallback
            var textData2 = e.Data.GetData(DataFormats.Text);
            if (textData2 is string text && paths.Count == 0)
            {
                foreach (var line in text.Split('\n'))
                {
                    var path = line.Trim().Trim('\r', '\0');
                    if (!string.IsNullOrEmpty(path))
                    {
                        paths.Add(path);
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
                    var files = Directory.EnumerateFiles(path, "*.*", SearchOption.AllDirectories)
                        .Where(f => IsVideoFile(f))
                        .ToArray();
                    foreach (var file in files)
                    {
                        AddFileToQueue(file);
                    }
                }
            }
        }

        private void OnRenameSelectedClick(object sender, EventArgs e)
        {
            var fileGrid = (DataGridView)Controls.Find("fileGrid", true)[0];
            var rows = new List<DataGridViewRow>();
            foreach (DataGridViewRow row in fileGrid.Rows)
            {
                if (row.Selected)
                {
                    rows.Add(row);
                }
            }
            if (rows.Count == 0) return;
            ExecuteRename(rows);
        }

        private void OnRenameAllClick(object sender, EventArgs e)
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

            foreach (var row in rows)
            {
                var originalPath = row.Cells["originalFilename"].Value?.ToString() ?? "";
                var renamedPreview = row.Cells["renamedPreview"].Value?.ToString() ?? "";

                if (string.IsNullOrEmpty(originalPath) || !File.Exists(originalPath))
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
                        var destDir = outputFolder;
                        if (string.IsNullOrEmpty(destDir) || !Directory.Exists(destDir))
                        {
                            skippedCount++;
                            skippedFiles.Add($"{Path.GetFileName(originalPath)} (output folder missing)");
                            continue;
                        }
                        targetPath = ResolveCollision(destDir, renamedPreview);
                        File.Copy(originalPath, targetPath, true);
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
                var originalPath = row.Cells["originalFilename"].Value?.ToString() ?? "";
                if (pathUpdates.ContainsKey(originalPath))
                {
                    row.Cells["originalFilename"].Value = pathUpdates[originalPath];
                }
            }

            // Show completion popup
            using var popup = new CompletionPopup(renamedCount, skippedCount, failedCount, skippedFiles, failedFiles);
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

        private class CompletionPopup : Form
        {
            private readonly int _renamedCount;
            private readonly int _skippedCount;
            private readonly int _failedCount;
            private readonly List<string> _skippedFiles;
            private readonly List<string> _failedFiles;

            public CompletionPopup(int renamedCount, int skippedCount, int failedCount, List<string> skippedFiles, List<string> failedFiles)
            {
                _renamedCount = renamedCount;
                _skippedCount = skippedCount;
                _failedCount = failedCount;
                _skippedFiles = skippedFiles;
                _failedFiles = failedFiles;

                this.Text = "Rename Complete";
                this.Size = new Size(450, 300);
                this.StartPosition = FormStartPosition.CenterParent;
                this.FormBorderStyle = FormBorderStyle.FixedDialog;
                this.MaximizeBox = false;
                this.MinimizeBox = false;
                this.BackColor = Color.FromArgb(30, 30, 30);
                this.ForeColor = Color.White;

                // Summary label
                var summaryLabel = new Label
                {
                    Text = $"Renamed: {_renamedCount} | Skipped: {_skippedCount} | Failed: {_failedCount}",
                    Location = new Point(10, 15),
                    Size = new Size(420, 30),
                    ForeColor = Color.White,
                    BackColor = Color.Transparent,
                    Font = new Font(this.Font.FontFamily, 11, FontStyle.Bold),
                    TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                };
                this.Controls.Add(summaryLabel);

                // Skipped files section
                var skippedLabel = new Label
                {
                    Text = "Skipped Files:",
                    Location = new Point(10, 50),
                    Size = new Size(420, 25),
                    ForeColor = Color.Yellow,
                    BackColor = Color.Transparent,
                    Font = new Font(this.Font.FontFamily, 9, FontStyle.Bold),
                };
                this.Controls.Add(skippedLabel);

                var skippedList = new ListView
                {
                    Location = new Point(10, 75),
                    Size = new Size(420, 100),
                    View = View.List,
                    BackColor = Color.FromArgb(50, 50, 50),
                    ForeColor = Color.Yellow,
                    BorderStyle = BorderStyle.FixedSingle,
                    Sorting = SortOrder.Ascending,
                };
                foreach (var file in _skippedFiles)
                {
                    skippedList.Items.Add(file);
                }
                this.Controls.Add(skippedList);

                // Failed files section
                var failY = 185;
                var failedLabel = new Label
                {
                    Text = "Failed Files:",
                    Location = new Point(10, failY),
                    Size = new Size(420, 25),
                    ForeColor = Color.Red,
                    BackColor = Color.Transparent,
                    Font = new Font(this.Font.FontFamily, 9, FontStyle.Bold),
                };
                this.Controls.Add(failedLabel);

                var failedList = new ListView
                {
                    Location = new Point(10, failY + 25),
                    Size = new Size(420, 100),
                    View = View.List,
                    BackColor = Color.FromArgb(50, 50, 50),
                    ForeColor = Color.Red,
                    BorderStyle = BorderStyle.FixedSingle,
                    Sorting = SortOrder.Ascending,
                };
                foreach (var file in _failedFiles)
                {
                    failedList.Items.Add(file);
                }
                this.Controls.Add(failedList);

                // Close button
                var closeBtn = new Button
                {
                    Text = "OK",
                    Size = new Size(75, 28),
                    Location = new Point(185, 250),
                    BackColor = Color.FromArgb(50, 50, 50),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                };
                closeBtn.Click += (s, e) => { this.DialogResult = DialogResult.OK; this.Close(); };
                this.Controls.Add(closeBtn);
            }
        }
    }
}
