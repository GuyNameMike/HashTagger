using System;
using System.Drawing;
using System.Windows.Forms;

namespace HashTagger
{
    public partial class MainForm : Form
    {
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
            row1.Controls.Add(gameComboBox);
            row1.Controls.Add(CreateButton("Add Game"));
            row1.Controls.Add(CreateButton("Delete Game"));
            row1.Controls.Add(CreateButton("Reload"));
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
                row2.Controls.Add(tagBox);
            }
            row2.Controls.Add(CreateButton("Save Tags"));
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

            // Apply dark theme to all controls recursively
            ApplyDarkTheme(this);
        }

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
    }
}
