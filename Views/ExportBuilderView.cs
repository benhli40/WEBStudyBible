using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using WEBStudyBible.Helpers;
using WEBStudyBible.Services;

namespace WEBStudyBible.Views
{
    public static class ExportBuilderView
    {
        public static Panel Build(string prefilledScope = "")
        {
            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.MainBack,
                Padding = new Padding(24)
            };

            Label title = new Label
            {
                Text = "Export Builder",
                Dock = DockStyle.Top,
                Height = 55,
                Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold),
                ForeColor = Theme.DarkText
            };

            Label subtitle = new Label
            {
                Text = "Choose what to export, optionally limit it by reference, topic, theme, or word, then save it as a text file.",
                Dock = DockStyle.Top,
                Height = 36,
                Font = new Font("Segoe UI", 11F),
                ForeColor = Theme.MutedText
            };

            Panel controlsPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 118,
                BackColor = Theme.MainBack
            };

            Label lblType = CreateSmallLabel("Export Type:");
            lblType.SetBounds(0, 6, 100, 25);

            ComboBox cboExportType = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                Width = 220
            };

            cboExportType.Items.Add("Everything");
            cboExportType.Items.Add("Notes");
            cboExportType.Items.Add("References");
            cboExportType.Items.Add("Chapter Sections");
            cboExportType.Items.Add("Word Studies");
            cboExportType.Items.Add("Topical Studies");
            cboExportType.Items.Add("Thematic Studies");
            cboExportType.Items.Add("Curriculum Lessons");

            var settings = SettingsService.GetSettings();

            if (cboExportType.Items.Contains(settings.DefaultExportType))
                cboExportType.SelectedItem = settings.DefaultExportType;
            else
                cboExportType.SelectedItem = "Everything";
            
            cboExportType.SetBounds(105, 4, 220, 30);

            Label lblScope = CreateSmallLabel("Scope:");
            lblScope.SetBounds(0, 44, 100, 25);

            TextBox txtScope = new TextBox
            {
                Font = new Font("Segoe UI", 10F),
                Width = 320,
                PlaceholderText = "Optional: Genesis 1, grace, Creation, Kingdom...",
                Text = prefilledScope
            };
            txtScope.SetBounds(105, 42, 320, 30);

            Button btnPreview = CreateButton("Preview");
            btnPreview.SetBounds(0, 80, 100, 34);

            Button btnExport = CreateButton("Export");
            btnExport.SetBounds(110, 80, 100, 34);

            Button btnClearScope = CreateButton("Clear Scope");
            btnClearScope.SetBounds(220, 80, 110, 34);

            RichTextBox txtPreview = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 10F),
                BackColor = Color.White,
                ForeColor = Color.Black,
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true
            };

            string BuildCurrentExport()
            {
                string exportType = cboExportType.SelectedItem?.ToString() ?? "Everything";
                string scope = txtScope.Text.Trim();

                return ExportBuilderService.BuildExport(exportType, scope);
            }

            btnPreview.Click += (s, e) =>
            {
                txtPreview.Text = BuildCurrentExport();
            };

            btnClearScope.Click += (s, e) =>
            {
                txtScope.Clear();
                txtScope.Focus();
            };

            btnExport.Click += (s, e) =>
            {
                string exportText = BuildCurrentExport();

                using SaveFileDialog saveDialog = new SaveFileDialog
                {
                    Title = "Export Study Data",
                    Filter = "Text Files (*.txt)|*.txt",
                    FileName = $"WEBStudyBible_Export_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
                };

                if (!string.IsNullOrWhiteSpace(settings.DefaultExportFolder) &&
                    Directory.Exists(settings.DefaultExportFolder))
                {
                    saveDialog.InitialDirectory = settings.DefaultExportFolder;
                }

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(saveDialog.FileName, exportText);
                    txtPreview.Text = exportText;
                    MessageBox.Show("Export complete.");
                }
            };

            controlsPanel.Controls.Add(lblType);
            controlsPanel.Controls.Add(cboExportType);
            controlsPanel.Controls.Add(lblScope);
            controlsPanel.Controls.Add(txtScope);
            controlsPanel.Controls.Add(btnPreview);
            controlsPanel.Controls.Add(btnExport);
            controlsPanel.Controls.Add(btnClearScope);

            panel.Controls.Add(txtPreview);
            panel.Controls.Add(controlsPanel);
            panel.Controls.Add(subtitle);
            panel.Controls.Add(title);

            txtPreview.Text = BuildCurrentExport();

            return panel;
        }

        private static Label CreateSmallLabel(string text)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                ForeColor = Theme.DarkText,
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        private static Button CreateButton(string text)
        {
            Button button = new Button
            {
                Text = text,
                FlatStyle = FlatStyle.Flat,
                BackColor = Theme.DarkSide,
                ForeColor = Theme.LightText,
                Font = new Font("Segoe UI", 9.5F),
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;

            button.MouseEnter += (s, e) =>
            {
                button.BackColor = Theme.DarkSideHover;
            };

            button.MouseLeave += (s, e) =>
            {
                button.BackColor = Theme.DarkSide;
            };

            return button;
        }
    }
}
