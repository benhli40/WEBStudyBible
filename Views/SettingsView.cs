using System.Drawing;
using System.IO;
using System.Windows.Forms;
using WEBStudyBible.Helpers;
using WEBStudyBible.Models;
using WEBStudyBible.Services;

namespace WEBStudyBible.Views
{
    public static class SettingsView
    {
        public static Panel Build()
        {
            AppSettings settings = SettingsService.GetSettings();

            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.MainBack,
                Padding = new Padding(24)
            };

            Label title = new Label
            {
                Text = "Settings",
                Dock = DockStyle.Top,
                Height = 55,
                Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold),
                ForeColor = Theme.DarkText
            };

            Label subtitle = new Label
            {
                Text = "Configure reader behavior, Bible import defaults, export preferences, and Smart Assistant preparation.",
                Dock = DockStyle.Top,
                Height = 34,
                Font = new Font("Segoe UI", 10.5F),
                ForeColor = Theme.MutedText
            };

            Label storageInfo = new Label
            {
                Text = $"Saved to: {SettingsService.GetStoragePath()}",
                Dock = DockStyle.Top,
                Height = 26,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(100, 100, 100)
            };

            TabControl tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F)
            };

            TabPage tabReader = new TabPage("Reader");
            TabPage tabBible = new TabPage("Bible / USFM");
            TabPage tabExport = new TabPage("Export");
            TabPage tabAssistant = new TabPage("Smart Assistant");
            TabPage tabStorage = new TabPage("Storage");

            BuildReaderTab(tabReader, settings);
            BuildBibleTab(tabBible, settings);
            BuildExportTab(tabExport, settings);
            BuildAssistantTab(tabAssistant, settings);
            BuildStorageTab(tabStorage);

            tabs.TabPages.Add(tabReader);
            tabs.TabPages.Add(tabBible);
            tabs.TabPages.Add(tabExport);
            tabs.TabPages.Add(tabAssistant);
            tabs.TabPages.Add(tabStorage);

            Panel buttonPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 52,
                BackColor = Theme.MainBack
            };

            Button btnSave = CreateButton("Save Settings");
            btnSave.SetBounds(0, 8, 130, 34);

            Button btnReset = CreateButton("Reset Defaults");
            btnReset.SetBounds(140, 8, 130, 34);

            btnSave.Click += (s, e) =>
            {
                SettingsService.SaveSettings(settings);
                MessageBox.Show("Settings saved.");
            };

            btnReset.Click += (s, e) =>
            {
                DialogResult result = MessageBox.Show(
                    "Reset all settings to defaults?",
                    "Confirm Reset",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    SettingsService.ResetDefaults();
                    MessageBox.Show("Settings reset. Reopen Settings to see the defaults.");
                }
            };

            buttonPanel.Controls.Add(btnSave);
            buttonPanel.Controls.Add(btnReset);

            panel.Controls.Add(tabs);
            panel.Controls.Add(buttonPanel);
            panel.Controls.Add(storageInfo);
            panel.Controls.Add(subtitle);
            panel.Controls.Add(title);

            return panel;
        }

        private static void BuildReaderTab(TabPage tab, AppSettings settings)
        {
            tab.BackColor = Theme.MainBack;
            tab.Padding = new Padding(16);

            Label lblFont = CreateLabel("Reader Font Family:");
            TextBox txtFont = CreateTextBox(settings.ReaderFontFamily);

            Label lblSize = CreateLabel("Reader Font Size:");
            NumericUpDown numSize = new NumericUpDown
            {
                Minimum = 8,
                Maximum = 32,
                DecimalPlaces = 1,
                Increment = 0.5M,
                Value = (decimal)settings.ReaderFontSize,
                Font = new Font("Segoe UI", 10F),
                Width = 100
            };

            CheckBox chkInlineVerses = CreateCheckBox(
                "Show verse numbers inline",
                settings.ShowVerseNumbersInline
            );

            CheckBox chkDebug = CreateCheckBox(
                "Show Bible debug info when text is missing",
                settings.ShowBibleDebugInfo
            );

            Label lblNote = CreateMutedLabel(
                "Reader font changes apply when you reload a Bible chapter."
            );

            int y = 15;

            lblFont.SetBounds(0, y, 180, 28);
            txtFont.SetBounds(190, y, 240, 30);

            y += 42;

            lblSize.SetBounds(0, y, 180, 28);
            numSize.SetBounds(190, y, 100, 30);

            y += 45;

            chkInlineVerses.SetBounds(190, y, 260, 28);

            y += 35;

            chkDebug.SetBounds(190, y, 360, 28);

            y += 45;

            lblNote.SetBounds(190, y, 520, 40);

            txtFont.TextChanged += (s, e) =>
            {
                settings.ReaderFontFamily = string.IsNullOrWhiteSpace(txtFont.Text)
                    ? "Georgia"
                    : txtFont.Text.Trim();
            };

            numSize.ValueChanged += (s, e) =>
            {
                settings.ReaderFontSize = (float)numSize.Value;
            };

            chkInlineVerses.CheckedChanged += (s, e) =>
            {
                settings.ShowVerseNumbersInline = chkInlineVerses.Checked;
            };

            chkDebug.CheckedChanged += (s, e) =>
            {
                settings.ShowBibleDebugInfo = chkDebug.Checked;
            };

            tab.Controls.Add(lblFont);
            tab.Controls.Add(txtFont);
            tab.Controls.Add(lblSize);
            tab.Controls.Add(numSize);
            tab.Controls.Add(chkInlineVerses);
            tab.Controls.Add(chkDebug);
            tab.Controls.Add(lblNote);
        }

        private static void BuildBibleTab(TabPage tab, AppSettings settings)
        {
            tab.BackColor = Theme.MainBack;
            tab.Padding = new Padding(16);

            Label lblUsfmFolder = CreateLabel("Default USFM Folder:");
            TextBox txtUsfmFolder = CreateTextBox(settings.DefaultUsfmFolder);
            Button btnBrowseUsfm = CreateButton("Browse");

            CheckBox chkAutoLoad = CreateCheckBox(
                "Auto-load Bible library on startup",
                settings.AutoLoadBibleOnStartup
            );

            Label lblImportInfo = CreateMutedLabel(
                $"Loaded Books: {BibleLibraryService.GetLoadedBookCount()}"
            );

            Button btnShowLoaded = CreateButton("Show Loaded Books");

            RichTextBox txtLoadedBooks = new RichTextBox
            {
                Font = new Font("Consolas", 9.5F),
                BackColor = Color.White,
                ForeColor = Color.Black,
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true
            };

            int y = 15;

            lblUsfmFolder.SetBounds(0, y, 180, 28);
            txtUsfmFolder.SetBounds(190, y, 430, 30);
            btnBrowseUsfm.SetBounds(630, y, 90, 30);

            y += 42;

            chkAutoLoad.SetBounds(190, y, 280, 28);

            y += 42;

            lblImportInfo.SetBounds(190, y, 300, 28);
            btnShowLoaded.SetBounds(500, y, 150, 32);

            y += 45;

            txtLoadedBooks.SetBounds(190, y, 530, 220);

            btnBrowseUsfm.Click += (s, e) =>
            {
                using FolderBrowserDialog folderDialog = new FolderBrowserDialog
                {
                    Description = "Select default USFM folder"
                };

                if (!string.IsNullOrWhiteSpace(txtUsfmFolder.Text) &&
                    Directory.Exists(txtUsfmFolder.Text))
                {
                    folderDialog.SelectedPath = txtUsfmFolder.Text;
                }

                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    txtUsfmFolder.Text = folderDialog.SelectedPath;
                    settings.DefaultUsfmFolder = folderDialog.SelectedPath;
                }
            };

            txtUsfmFolder.TextChanged += (s, e) =>
            {
                settings.DefaultUsfmFolder = txtUsfmFolder.Text.Trim();
            };

            chkAutoLoad.CheckedChanged += (s, e) =>
            {
                settings.AutoLoadBibleOnStartup = chkAutoLoad.Checked;
            };

            btnShowLoaded.Click += (s, e) =>
            {
                txtLoadedBooks.Text = BibleLibraryService.GetLoadedBooksDebugText();
            };

            tab.Controls.Add(lblUsfmFolder);
            tab.Controls.Add(txtUsfmFolder);
            tab.Controls.Add(btnBrowseUsfm);
            tab.Controls.Add(chkAutoLoad);
            tab.Controls.Add(lblImportInfo);
            tab.Controls.Add(btnShowLoaded);
            tab.Controls.Add(txtLoadedBooks);
        }

        private static void BuildExportTab(TabPage tab, AppSettings settings)
        {
            tab.BackColor = Theme.MainBack;
            tab.Padding = new Padding(16);

            Label lblExportFolder = CreateLabel("Default Export Folder:");
            TextBox txtExportFolder = CreateTextBox(settings.DefaultExportFolder);
            Button btnBrowseExport = CreateButton("Browse");

            Label lblDefaultType = CreateLabel("Default Export Type:");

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

            if (cboExportType.Items.Contains(settings.DefaultExportType))
                cboExportType.SelectedItem = settings.DefaultExportType;
            else
                cboExportType.SelectedItem = "Everything";

            int y = 15;

            lblExportFolder.SetBounds(0, y, 180, 28);
            txtExportFolder.SetBounds(190, y, 430, 30);
            btnBrowseExport.SetBounds(630, y, 90, 30);

            y += 42;

            lblDefaultType.SetBounds(0, y, 180, 28);
            cboExportType.SetBounds(190, y, 220, 30);

            btnBrowseExport.Click += (s, e) =>
            {
                using FolderBrowserDialog folderDialog = new FolderBrowserDialog
                {
                    Description = "Select default export folder"
                };

                if (!string.IsNullOrWhiteSpace(txtExportFolder.Text) &&
                    Directory.Exists(txtExportFolder.Text))
                {
                    folderDialog.SelectedPath = txtExportFolder.Text;
                }

                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    txtExportFolder.Text = folderDialog.SelectedPath;
                    settings.DefaultExportFolder = folderDialog.SelectedPath;
                }
            };

            txtExportFolder.TextChanged += (s, e) =>
            {
                settings.DefaultExportFolder = txtExportFolder.Text.Trim();
            };

            cboExportType.SelectedIndexChanged += (s, e) =>
            {
                settings.DefaultExportType = cboExportType.SelectedItem?.ToString() ?? "Everything";
            };

            tab.Controls.Add(lblExportFolder);
            tab.Controls.Add(txtExportFolder);
            tab.Controls.Add(btnBrowseExport);
            tab.Controls.Add(lblDefaultType);
            tab.Controls.Add(cboExportType);
        }

        private static void BuildAssistantTab(TabPage tab, AppSettings settings)
        {
            tab.BackColor = Theme.MainBack;
            tab.Padding = new Padding(16);

            CheckBox chkEnableAssistant = CreateCheckBox(
                "Enable Smart Assistant features",
                settings.EnableSmartAssistant
            );

            Label lblName = CreateLabel("Assistant Name:");
            TextBox txtName = CreateTextBox(settings.AssistantName);

            Label lblTone = CreateLabel("Assistant Tone:");
            TextBox txtTone = CreateTextBox(settings.AssistantTone);

            CheckBox chkUseOllama = CreateCheckBox(
                "Use Ollama local AI",
                settings.UseOllamaAi
            );

            Label lblOllamaUrl = CreateLabel("Ollama Base URL:");
            TextBox txtOllamaUrl = CreateTextBox(settings.OllamaBaseUrl);

            Label lblOllamaModel = CreateLabel("Ollama Model:");
            TextBox txtOllamaModel = CreateTextBox(settings.OllamaModel);

            GroupBox contextBox = new GroupBox
            {
                Text = "Assistant Context Sources",
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                ForeColor = Theme.DarkText
            };

            CheckBox chkNotes = CreateCheckBox("Include Notes", settings.IncludeNotesInAssistantContext);
            CheckBox chkRefs = CreateCheckBox("Include References", settings.IncludeReferencesInAssistantContext);
            CheckBox chkWords = CreateCheckBox("Include Word Studies", settings.IncludeWordStudiesInAssistantContext);
            CheckBox chkTopics = CreateCheckBox("Include Topical Studies", settings.IncludeTopicalStudiesInAssistantContext);
            CheckBox chkThemes = CreateCheckBox("Include Thematic Studies", settings.IncludeThematicStudiesInAssistantContext);
            CheckBox chkCurriculum = CreateCheckBox("Include Curriculum Lessons", settings.IncludeCurriculumInAssistantContext);

            GroupBox boundariesBox = new GroupBox
            {
                Text = "Study Boundaries",
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                ForeColor = Theme.DarkText
            };

            CheckBox chkGrounding = CreateCheckBox(
                "Require Scripture-grounded answers",
                settings.RequireScriptureGrounding
            );

            CheckBox chkDisclaimer = CreateCheckBox(
                "Show assistant study disclaimer",
                settings.ShowAssistantDisclaimer
            );

            Label lblNote = CreateMutedLabel(
                "These settings prepare the app for the AI-driven Bible Study phase. They do not call an AI service yet."
            );

            int y = 15;

            chkEnableAssistant.SetBounds(190, y, 280, 28);

            y += 40;

            lblName.SetBounds(0, y, 180, 28);
            txtName.SetBounds(190, y, 240, 30);

            y += 42;

            lblTone.SetBounds(0, y, 180, 28);
            txtTone.SetBounds(190, y, 420, 30);

            y += 42;

            chkUseOllama.SetBounds(190, y, 220, 28);

            y += 38;

            lblOllamaUrl.SetBounds(0, y, 180, 28);
            txtOllamaUrl.SetBounds(190, y, 300, 30);

            y += 42;

            lblOllamaModel.SetBounds(0, y, 180, 28);
            txtOllamaModel.SetBounds(190, y, 300, 30);

            y += 50;

            contextBox.SetBounds(190, y, 360, 185);

            chkNotes.SetBounds(15, 28, 250, 24);
            chkRefs.SetBounds(15, 52, 250, 24);
            chkWords.SetBounds(15, 76, 250, 24);
            chkTopics.SetBounds(15, 100, 250, 24);
            chkThemes.SetBounds(15, 124, 250, 24);
            chkCurriculum.SetBounds(15, 148, 250, 24);

            contextBox.Controls.Add(chkNotes);
            contextBox.Controls.Add(chkRefs);
            contextBox.Controls.Add(chkWords);
            contextBox.Controls.Add(chkTopics);
            contextBox.Controls.Add(chkThemes);
            contextBox.Controls.Add(chkCurriculum);

            y += 200;

            boundariesBox.SetBounds(190, y, 360, 90);

            chkGrounding.SetBounds(15, 28, 300, 24);
            chkDisclaimer.SetBounds(15, 52, 300, 24);

            boundariesBox.Controls.Add(chkGrounding);
            boundariesBox.Controls.Add(chkDisclaimer);

            y += 105;

            lblNote.SetBounds(190, y, 560, 44);

            chkEnableAssistant.CheckedChanged += (s, e) => settings.EnableSmartAssistant = chkEnableAssistant.Checked;
            txtName.TextChanged += (s, e) => settings.AssistantName = txtName.Text.Trim();
            txtTone.TextChanged += (s, e) => settings.AssistantTone = txtTone.Text.Trim();

            chkUseOllama.CheckedChanged += (s, e) =>
            {
                settings.UseOllamaAi = chkUseOllama.Checked;
            };

            txtOllamaUrl.TextChanged += (s, e) =>
            {
                settings.OllamaBaseUrl = string.IsNullOrWhiteSpace(txtOllamaUrl.Text)
                    ? "http://localhost:11434"
                    : txtOllamaUrl.Text.Trim();
            };

            txtOllamaModel.TextChanged += (s, e) =>
            {
                settings.OllamaModel = txtOllamaModel.Text.Trim();
            };

            chkNotes.CheckedChanged += (s, e) => settings.IncludeNotesInAssistantContext = chkNotes.Checked;
            chkRefs.CheckedChanged += (s, e) => settings.IncludeReferencesInAssistantContext = chkRefs.Checked;
            chkWords.CheckedChanged += (s, e) => settings.IncludeWordStudiesInAssistantContext = chkWords.Checked;
            chkTopics.CheckedChanged += (s, e) => settings.IncludeTopicalStudiesInAssistantContext = chkTopics.Checked;
            chkThemes.CheckedChanged += (s, e) => settings.IncludeThematicStudiesInAssistantContext = chkThemes.Checked;
            chkCurriculum.CheckedChanged += (s, e) => settings.IncludeCurriculumInAssistantContext = chkCurriculum.Checked;

            chkGrounding.CheckedChanged += (s, e) => settings.RequireScriptureGrounding = chkGrounding.Checked;
            chkDisclaimer.CheckedChanged += (s, e) => settings.ShowAssistantDisclaimer = chkDisclaimer.Checked;

            tab.Controls.Add(chkEnableAssistant);
            tab.Controls.Add(lblName);
            tab.Controls.Add(txtName);
            tab.Controls.Add(lblTone);
            tab.Controls.Add(txtTone);
            tab.Controls.Add(chkUseOllama);
            tab.Controls.Add(lblOllamaUrl);
            tab.Controls.Add(txtOllamaUrl);
            tab.Controls.Add(lblOllamaModel);
            tab.Controls.Add(txtOllamaModel);
            tab.Controls.Add(contextBox);
            tab.Controls.Add(boundariesBox);
            tab.Controls.Add(lblNote);
        }

        private static void BuildStorageTab(TabPage tab)
        {
            tab.BackColor = Theme.MainBack;
            tab.Padding = new Padding(16);

            RichTextBox txtStorage = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 10F),
                BackColor = Color.White,
                ForeColor = Color.Black,
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true
            };

            txtStorage.Text =
                "Storage Files\n" +
                "-------------\n" +
                $"Settings: {SettingsService.GetStoragePath()}\n" +
                $"Bible Library: {BibleLibraryStorageService.GetStoragePath()}\n" +
                $"Chapter Sections: {ChapterSectionService.GetStoragePath()}\n" +
                $"Notes: {NoteService.GetStoragePath()}\n" +
                $"References: {ReferenceService.GetStoragePath()}\n" +
                $"Word Studies: {WordStudyService.GetStoragePath()}\n" +
                $"Topical Studies: {TopicalStudyService.GetStoragePath()}\n" +
                $"Thematic Studies: {ThematicStudyService.GetStoragePath()}\n" +
                $"Curriculum Lessons: {CurriculumService.GetStoragePath()}";

            tab.Controls.Add(txtStorage);
        }

        private static Label CreateLabel(string text)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                ForeColor = Theme.DarkText,
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        private static Label CreateMutedLabel(string text)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Theme.MutedText,
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        private static TextBox CreateTextBox(string text)
        {
            return new TextBox
            {
                Text = text,
                Font = new Font("Segoe UI", 10F),
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        private static CheckBox CreateCheckBox(string text, bool isChecked)
        {
            return new CheckBox
            {
                Text = text,
                Checked = isChecked,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Theme.DarkText,
                AutoSize = true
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

            button.MouseEnter += (s, e) => button.BackColor = Theme.DarkSideHover;
            button.MouseLeave += (s, e) => button.BackColor = Theme.DarkSide;

            return button;
        }
    }
}
