using System;
using System.Drawing;
using System.Windows.Forms;
using WEBStudyBible.Helpers;
using WEBStudyBible.Services;

namespace WEBStudyBible.Views
{
    public static class BibleBookChapterView
    {
        public static Panel Build(
            string bookName,
            int chapterCount,
            int startingChapter = 0,
            Action<string>? onAddNoteRequested = null,
            Action<string>? onAddReferenceRequested = null,
            Action<string>? onAddTopicRequested = null,
            Action<string>? onAddThemeRequested = null,
            Action<string>? onAddWordRequested = null,
            Action<string>? onBuildLessonRequested = null,
            Action<string>? onExportRequested = null,
            Action<string>? onAssistantRequested = null)
        {
            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.MainBack,
                Padding = new Padding(24)
            };

            Label lblBookTitle = new Label
            {
                Text = bookName,
                Dock = DockStyle.Top,
                Height = 52,
                Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold),
                ForeColor = Theme.DarkText
            };

            Label lblSubTitle = new Label
            {
                Text = $"Select a chapter from {bookName}.",
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Segoe UI", 11F),
                ForeColor = Theme.MutedText
            };

            FlowLayoutPanel chapterPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 145,
                AutoScroll = true,
                WrapContents = true,
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = Color.FromArgb(232, 234, 238),
                Padding = new Padding(10)
            };

            Panel readerHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 48,
                BackColor = Color.White,
                Padding = new Padding(10, 7, 10, 7)
            };

            Button btnPrevious = CreateReaderButton("Previous");
            Button btnAddNote = CreateReaderButton("Add Note");
            Button btnAddReference = CreateReaderButton("Add Reference");
            Button btnAddTopic = CreateReaderButton("Add Topic");
            Button btnAddTheme = CreateReaderButton("Add Theme");
            Button btnAddWord = CreateReaderButton("Add Word");
            Button btnBuildLesson = CreateReaderButton("Build Lesson");
            Button btnExport = CreateReaderButton("Export");
            Button btnAssistant = CreateReaderButton("Assistant");
            Button btnNext = CreateReaderButton("Next");

            Label lblCurrentReference = new Label
            {
                Text = $"{bookName}",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold),
                ForeColor = Theme.DarkText
            };

            btnPrevious.Dock = DockStyle.Left;
            btnPrevious.Width = 110;

            btnNext.Dock = DockStyle.Right;
            btnNext.Width = 110;

            btnAssistant.Dock = DockStyle.Right;
            btnAssistant.Width = 110;

            btnExport.Dock = DockStyle.Right;
            btnExport.Width = 90;

            btnBuildLesson.Dock = DockStyle.Right;
            btnBuildLesson.Width = 130;

            btnAddWord.Dock = DockStyle.Right;
            btnAddWord.Width = 120;

            btnAddTheme.Dock = DockStyle.Right;
            btnAddTheme.Width = 120;

            btnAddTopic.Dock = DockStyle.Right;
            btnAddTopic.Width = 120;

            btnAddReference.Dock = DockStyle.Right;
            btnAddReference.Width = 130;

            btnAddNote.Dock = DockStyle.Right;
            btnAddNote.Width = 120;

            readerHeader.Controls.Add(lblCurrentReference);
            readerHeader.Controls.Add(btnPrevious);
            readerHeader.Controls.Add(btnAddNote);
            readerHeader.Controls.Add(btnAddReference);
            readerHeader.Controls.Add(btnAddTopic);
            readerHeader.Controls.Add(btnAddTheme);
            readerHeader.Controls.Add(btnAddWord);
            readerHeader.Controls.Add(btnBuildLesson);
            readerHeader.Controls.Add(btnExport);
            readerHeader.Controls.Add(btnAssistant);
            readerHeader.Controls.Add(btnNext);

            var settings = SettingsService.GetSettings();

            RichTextBox bibleText = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font(settings.ReaderFontFamily, settings.ReaderFontSize),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(30, 30, 30),
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                DetectUrls = false,
                Text = $"Select a chapter from {bookName} above."
            };

            int currentChapter = 0;
            Button activeChapterButton = null;

            btnAddNote.Click += (s, e) =>
            {
                if (currentChapter <= 0)
                {
                    MessageBox.Show("Select a chapter first.");
                    return;
                }

                string reference = $"{bookName} {currentChapter}";
                onAddNoteRequested?.Invoke(reference);
            };

            btnAddReference.Click += (s, e) =>
            {
                if (currentChapter <= 0)
                {
                    MessageBox.Show("Select a chapter first.");
                    return;
                }

                string reference = $"{bookName} {currentChapter}";
                onAddReferenceRequested?.Invoke(reference);
            };

            btnAddWord.Click += (s, e) =>
            {
                if (currentChapter <= 0)
                {
                    MessageBox.Show("Select a chapter first.");
                    return;
                }

                string reference = $"{bookName} {currentChapter}";
                onAddWordRequested?.Invoke(reference);
            };

            btnAddTopic.Click += (s, e) =>
            {
                if (currentChapter <= 0)
                {
                    MessageBox.Show("Select a chapter first.");
                    return;
                }

                string reference = $"{bookName} {currentChapter}";
                onAddTopicRequested?.Invoke(reference);
            };

            btnAddTheme.Click += (s, e) =>
            {
                if (currentChapter <= 0)
                {
                    MessageBox.Show("Select a chapter first.");
                    return;
                }

                string reference = $"{bookName} {currentChapter}";
                onAddThemeRequested?.Invoke(reference);
            };

            btnBuildLesson.Click += (s, e) =>
            {
                if (currentChapter <= 0)
                {
                    MessageBox.Show("Select a chapter first.");
                    return;
                }

                string reference = $"{bookName} {currentChapter}";
                onBuildLessonRequested?.Invoke(reference);
            };

            btnExport.Click += (s, e) =>
            {
                if (currentChapter <= 0)
                {
                    MessageBox.Show("Select a chapter first.");
                    return;
                }

                string reference = $"{bookName} {currentChapter}";
                onExportRequested?.Invoke(reference);
            };

            btnAssistant.Click += (s, e) =>
            {
                if (currentChapter <= 0)
                {
                    MessageBox.Show("Select a chapter first.");
                    return;
                }

                string reference = $"{bookName} {currentChapter}";
                onAssistantRequested?.Invoke(reference);
            };

            Action<int> loadChapter = chapterNumber =>
            {
                if (chapterNumber < 1 || chapterNumber > chapterCount)
                    return;

                currentChapter = chapterNumber;
                lblCurrentReference.Text = $"{bookName} {currentChapter}";

                foreach (Control control in chapterPanel.Controls)
                {
                    if (control is Button chapterButton)
                    {
                        bool isActive = chapterButton.Text == currentChapter.ToString();

                        chapterButton.BackColor = isActive ? Theme.Gold : Color.White;
                        chapterButton.ForeColor = Color.Black;

                        if (isActive)
                            activeChapterButton = chapterButton;
                    }
                }

                var chapter = BibleTextService.GetChapter(bookName, currentChapter);
                bibleText.Text = chapter.Text;
            };

            btnPrevious.Click += (s, e) =>
            {
                if (currentChapter > 1)
                    loadChapter(currentChapter - 1);
            };

            btnNext.Click += (s, e) =>
            {
                if (currentChapter < chapterCount)
                    loadChapter(currentChapter + 1);
            };

            for (int i = 1; i <= chapterCount; i++)
            {
                int chapterNumber = i;

                Button chapterButton = new Button
                {
                    Text = chapterNumber.ToString(),
                    Width = 45,
                    Height = 35,
                    Margin = new Padding(4),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.White,
                    ForeColor = Color.Black,
                    Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };

                chapterButton.FlatAppearance.BorderSize = 1;
                chapterButton.FlatAppearance.BorderColor = Color.FromArgb(190, 190, 190);

                chapterButton.MouseEnter += (s, e) =>
                {
                    if (chapterButton != activeChapterButton)
                        chapterButton.BackColor = Color.FromArgb(245, 245, 245);
                };

                chapterButton.MouseLeave += (s, e) =>
                {
                    if (chapterButton != activeChapterButton)
                        chapterButton.BackColor = Color.White;
                };

                chapterButton.Click += (s, e) => loadChapter(chapterNumber);

                chapterPanel.Controls.Add(chapterButton);
            }

            panel.Controls.Add(bibleText);
            panel.Controls.Add(readerHeader);
            panel.Controls.Add(chapterPanel);
            panel.Controls.Add(lblSubTitle);
            panel.Controls.Add(lblBookTitle);

            if (startingChapter > 0 && startingChapter <= chapterCount)
            {
                loadChapter(startingChapter);
            }

            return panel;
        }

        private static Button CreateReaderButton(string text)
        {
            Button button = new Button
            {
                Text = text,
                Height = 34,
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