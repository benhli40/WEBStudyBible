using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using WEBStudyBible.Helpers;
using WEBStudyBible.Services;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace WEBStudyBible.Views
{
    public static class ToolsView
    {
        public static Panel Build(Action? onOpenExportBuilder = null)
        {
            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.MainBack,
                Padding = new Padding(24)
            };

            Label title = new Label
            {
                Text = "Tools",
                Dock = DockStyle.Top,
                Height = 55,
                Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold),
                ForeColor = Theme.DarkText
            };

            Label subtitle = new Label
            {
                Text = "Utility tools for testing references, checking saved data, and exporting study material.",
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI", 11F),
                ForeColor = Theme.MutedText
            };

            TabControl tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F)
            };

            TabPage tabReferenceParser = new TabPage("Reference Parser");
            TabPage tabStorage = new TabPage("Storage");
            TabPage tabExport = new TabPage("Export");

            BuildReferenceParserTab(tabReferenceParser);
            BuildStorageTab(tabStorage);
            BuildExportTab(tabExport, onOpenExportBuilder);

            tabs.TabPages.Add(tabReferenceParser);
            tabs.TabPages.Add(tabStorage);
            tabs.TabPages.Add(tabExport);

            panel.Controls.Add(tabs);
            panel.Controls.Add(subtitle);
            panel.Controls.Add(title);

            return panel;
        }

        private static void BuildReferenceParserTab(TabPage tab)
        {
            tab.BackColor = Theme.MainBack;
            tab.Padding = new Padding(16);

            Label lblInfo = new Label
            {
                Text = "Test whether a typed Bible reference can be parsed correctly.",
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI", 10.5F),
                ForeColor = Theme.MutedText
            };

            TextBox txtReference = new TextBox
            {
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI", 11F),
                PlaceholderText = "Example: Genesis 1, John 3:16, 1 Corinthians 13, Song of Solomon 1"
            };

            Button btnTest = CreateButton("Test Reference");
            btnTest.Dock = DockStyle.Top;
            btnTest.Height = 36;

            RichTextBox txtResult = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 10.5F),
                BackColor = Color.White,
                ForeColor = Color.Black,
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true
            };

            btnTest.Click += (s, e) =>
            {
                string input = txtReference.Text.Trim();

                if (string.IsNullOrWhiteSpace(input))
                {
                    MessageBox.Show("Type a Bible reference first.");
                    txtReference.Focus();
                    return;
                }

                var parsed = BibleReferenceParser.TryParse(input);

                if (parsed == null)
                {
                    txtResult.Text =
                        "Could not parse reference.\n\n" +
                        "Try examples like:\n" +
                        "Genesis 1\n" +
                        "John 3:16\n" +
                        "Romans 8:28\n" +
                        "1 Corinthians 13\n" +
                        "Song of Solomon 1";
                    return;
                }

                txtResult.Text =
                    $"Parsed Successfully\n" +
                    $"-------------------\n" +
                    $"Book: {parsed.BookName}\n" +
                    $"Chapter: {parsed.ChapterNumber}\n" +
                    $"Verse Start: {(parsed.VerseStart.HasValue ? parsed.VerseStart.ToString() : "none")}\n" +
                    $"Verse End: {(parsed.VerseEnd.HasValue ? parsed.VerseEnd.ToString() : "none")}\n" +
                    $"Reference: {parsed}";
            };

            tab.Controls.Add(txtResult);
            tab.Controls.Add(btnTest);
            tab.Controls.Add(txtReference);
            tab.Controls.Add(lblInfo);
        }

        private static void BuildStorageTab(TabPage tab)
        {
            tab.BackColor = Theme.MainBack;
            tab.Padding = new Padding(16);

            Label lblInfo = new Label
            {
                Text = "Saved data locations and current study-data counts.",
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI", 10.5F),
                ForeColor = Theme.MutedText
            };

            Button btnOpenFolder = CreateButton("Open AppData Folder");
            btnOpenFolder.Dock = DockStyle.Top;
            btnOpenFolder.Height = 36;

            Button btnRefresh = CreateButton("Refresh Counts");
            btnRefresh.Dock = DockStyle.Top;
            btnRefresh.Height = 36;

            RichTextBox txtStorage = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 10F),
                BackColor = Color.White,
                ForeColor = Color.Black,
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true
            };

            void RefreshStorageInfo()
            {
                txtStorage.Text =
                    "Storage Paths\n" +
                    "-------------\n" +
                    $"Chapter Sections: {ChapterSectionService.GetStoragePath()}\n" +
                    $"Notes: {NoteService.GetStoragePath()}\n" +
                    $"References: {ReferenceService.GetStoragePath()}\n" +
                    $"Word Studies: {WordStudyService.GetStoragePath()}\n" +
                    $"Topical Studies: {TopicalStudyService.GetStoragePath()}\n" +
                    $"Thematic Studies: {ThematicStudyService.GetStoragePath()}\n" +
                    $"Curriculum Lessons: {CurriculumService.GetStoragePath()}\n\n" +

                    "Current Data Counts\n" +
                    "-------------------\n" +
                    $"Chapter Sections: {ChapterSectionService.GetAllSections().Count}\n" +
                    $"Notes: {NoteService.GetAllNotes().Count}\n" +
                    $"References: {ReferenceService.GetAllReferences().Count}\n" +
                    $"Word Studies: {WordStudyService.GetAllEntries().Count}\n" +
                    $"Topical Studies: {TopicalStudyService.GetAllEntries().Count}\n" +
                    $"Thematic Studies: {ThematicStudyService.GetAllEntries().Count}\n" +
                    $"Curriculum Lessons: {CurriculumService.GetAllLessons().Count}\n";
            }

            btnRefresh.Click += (s, e) => RefreshStorageInfo();

            btnOpenFolder.Click += (s, e) =>
            {
                string appFolder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "WEBStudyBible"
                );

                Directory.CreateDirectory(appFolder);

                Process.Start(new ProcessStartInfo
                {
                    FileName = appFolder,
                    UseShellExecute = true
                });
            };

            tab.Controls.Add(txtStorage);
            tab.Controls.Add(btnRefresh);
            tab.Controls.Add(btnOpenFolder);
            tab.Controls.Add(lblInfo);

            RefreshStorageInfo();
        }

        private static void BuildExportTab(TabPage tab, Action? onOpenExportBuilder)
        {
            tab.BackColor = Theme.MainBack;
            tab.Padding = new Padding(16);

            Label lblInfo = new Label
            {
                Text = "Export current study data or open the Export Builder for more control.",
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI", 10.5F),
                ForeColor = Theme.MutedText
            };

            Panel buttonPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 45,
                BackColor = Theme.MainBack
            };

            Button btnExport = CreateButton("Export All Study Data");
            btnExport.SetBounds(0, 5, 180, 34);

            Button btnExportBuilder = CreateButton("Open Export Builder");
            btnExportBuilder.SetBounds(190, 5, 180, 34);

            RichTextBox txtPreview = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 10F),
                BackColor = Color.White,
                ForeColor = Color.Black,
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true
            };

            btnExport.Click += (s, e) =>
            {
                string exportText = BuildExportText();

                using SaveFileDialog saveDialog = new SaveFileDialog
                {
                    Title = "Export Study Data",
                    Filter = "Text Files (*.txt)|*.txt",
                    FileName = $"WEBStudyBible_Export_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
                };

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(saveDialog.FileName, exportText);
                    txtPreview.Text = exportText;
                    MessageBox.Show("Study data exported.");
                }
            };

            btnExportBuilder.Click += (s, e) =>
            {
                onOpenExportBuilder?.Invoke();
            };

            txtPreview.Text = BuildExportText();

            buttonPanel.Controls.Add(btnExport);
            buttonPanel.Controls.Add(btnExportBuilder);

            tab.Controls.Add(txtPreview);
            tab.Controls.Add(buttonPanel);
            tab.Controls.Add(lblInfo);
        }

        private static string BuildExportText()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("WEB Study Bible Export");
            sb.AppendLine("======================");
            sb.AppendLine($"Exported: {DateTime.Now}");
            sb.AppendLine();

            sb.AppendLine("Chapter Sections");
            sb.AppendLine("----------------");
            foreach (var section in ChapterSectionService.GetAllSections())
            {
                sb.AppendLine(section.ToString());
            }
            sb.AppendLine();

            sb.AppendLine("Notes");
            sb.AppendLine("-----");
            foreach (var note in NoteService.GetAllNotes())
            {
                sb.AppendLine(note.ToString());
                if (!string.IsNullOrWhiteSpace(note.Body))
                    sb.AppendLine(note.Body);
                sb.AppendLine();
            }

            sb.AppendLine("References");
            sb.AppendLine("----------");
            foreach (var reference in ReferenceService.GetAllReferences())
            {
                sb.AppendLine(reference.ToString());
            }
            sb.AppendLine();

            sb.AppendLine("Word Studies");
            sb.AppendLine("------------");
            foreach (var word in WordStudyService.GetAllEntries())
            {
                sb.AppendLine(word.ToString());
                if (!string.IsNullOrWhiteSpace(word.Definition))
                    sb.AppendLine($"Definition: {word.Definition}");
                if (!string.IsNullOrWhiteSpace(word.Notes))
                    sb.AppendLine(word.Notes);
                sb.AppendLine();
            }

            sb.AppendLine("Topical Studies");
            sb.AppendLine("---------------");
            foreach (var topic in TopicalStudyService.GetAllEntries())
            {
                sb.AppendLine(topic.ToString());
                if (!string.IsNullOrWhiteSpace(topic.Note))
                    sb.AppendLine(topic.Note);
                sb.AppendLine();
            }

            sb.AppendLine("Thematic Studies");
            sb.AppendLine("----------------");
            foreach (var theme in ThematicStudyService.GetAllEntries())
            {
                sb.AppendLine(theme.ToString());
                if (!string.IsNullOrWhiteSpace(theme.Note))
                    sb.AppendLine(theme.Note);
                sb.AppendLine();
            }

            sb.AppendLine("Curriculum Lessons");
            sb.AppendLine("------------------");
            foreach (var lesson in CurriculumService.GetAllLessons())
            {
                sb.AppendLine(lesson.ToString());
                if (!string.IsNullOrWhiteSpace(lesson.LessonBody))
                    sb.AppendLine(lesson.LessonBody);
                sb.AppendLine();
            }

            return sb.ToString();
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
