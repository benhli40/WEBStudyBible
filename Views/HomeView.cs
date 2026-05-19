using System;
using System.Drawing;
using System.Windows.Forms;
using WEBStudyBible.Helpers;
using WEBStudyBible.Services;

namespace WEBStudyBible.Views
{
    public static class HomeView
    {
        public static Panel Build(
            Action? onBible = null,
            Action? onChapterSections = null,
            Action? onNotes = null,
            Action? onReferences = null,
            Action? onWordStudy = null,
            Action? onTopicalStudy = null,
            Action? onThematicStudy = null,
            Action? onCurriculum = null,
            Action? onExport = null,
            Action? onSmartAssistant = null)
        {
            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.MainBack,
                Padding = new Padding(28)
            };

            Label title = new Label
            {
                Text = "WEB Study Bible",
                Dock = DockStyle.Top,
                Height = 52,
                Font = new Font("Segoe UI Semibold", 26F, FontStyle.Bold),
                ForeColor = Theme.DarkText
            };

            Label subtitle = new Label
            {
                Text = "A focused Bible study workspace for reading Scripture, taking notes, building references, studying words and themes, preparing curriculum, and using a Smart Assistant grounded in your study data.",
                Dock = DockStyle.Top,
                Height = 58,
                Font = new Font("Segoe UI", 11F),
                ForeColor = Theme.MutedText
            };

            Panel statusPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 82,
                BackColor = Color.White,
                Padding = new Padding(16)
            };

            Label statusTitle = new Label
            {
                Text = "Current Library Status",
                Dock = DockStyle.Top,
                Height = 25,
                Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold),
                ForeColor = Theme.DarkText
            };

            Label statusText = new Label
            {
                Text =
                    $"Loaded Bible Books: {BibleLibraryService.GetLoadedBookCount()}    " +
                    $"Notes: {NoteService.GetAllNotes().Count}    " +
                    $"References: {ReferenceService.GetAllReferences().Count}    " +
                    $"Curriculum Lessons: {CurriculumService.GetAllLessons().Count}",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Theme.MutedText,
                TextAlign = ContentAlignment.MiddleLeft
            };

            statusPanel.Controls.Add(statusText);
            statusPanel.Controls.Add(statusTitle);

            Label featuresTitle = new Label
            {
                Text = "Study Workspace",
                Dock = DockStyle.Top,
                Height = 48,
                Padding = new Padding(0, 16, 0, 0),
                Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold),
                ForeColor = Theme.DarkText
            };

            FlowLayoutPanel cardsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.MainBack,
                AutoScroll = true,
                WrapContents = true,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(0, 4, 0, 0)
            };

            cardsPanel.Controls.Add(CreateFeatureCard(
                "Bible Reader",
                "Read imported WEB Scripture chapter by chapter with inline verses and section headings.",
                onBible
            ));

            cardsPanel.Controls.Add(CreateFeatureCard(
                "Chapter Sections",
                "Break large chapters into readable blocks such as Genesis 1:1-5 — Creation Begins.",
                onChapterSections
            ));

            cardsPanel.Controls.Add(CreateFeatureCard(
                "Notes",
                "Create study notes tied to references like John 3 or Romans 8.",
                onNotes
            ));

            cardsPanel.Controls.Add(CreateFeatureCard(
                "References",
                "Build cross-reference links between passages and keep your own observations.",
                onReferences
            ));

            cardsPanel.Controls.Add(CreateFeatureCard(
                "Word Study",
                "Track important words, definitions, and notes connected to Scripture.",
                onWordStudy
            ));

            cardsPanel.Controls.Add(CreateFeatureCard(
                "Topical Study",
                "Group passages under topics like grace, creation, covenant, faith, or prayer.",
                onTopicalStudy
            ));

            cardsPanel.Controls.Add(CreateFeatureCard(
                "Thematic Study",
                "Trace larger biblical themes across Scripture, such as kingdom, Messiah, resurrection, or new creation.",
                onThematicStudy
            ));

            cardsPanel.Controls.Add(CreateFeatureCard(
                "Curriculum Builder",
                "Turn your study notes, references, themes, and word studies into lesson material.",
                onCurriculum
            ));

            cardsPanel.Controls.Add(CreateFeatureCard(
                "Export Builder",
                "Export notes, references, studies, and lessons into clean text files.",
                onExport
            ));

            cardsPanel.Controls.Add(CreateFeatureCard(
                "Smart Assistant",
                "Use AI-assisted study with Scripture, notes, references, themes, and curriculum as context.",
                onSmartAssistant
            ));

            panel.Controls.Add(cardsPanel);
            panel.Controls.Add(featuresTitle);
            panel.Controls.Add(statusPanel);
            panel.Controls.Add(subtitle);
            panel.Controls.Add(title);

            return panel;
        }

        private static Panel CreateFeatureCard(string heading, string description, Action? onClick)
        {
            Panel card = new Panel
            {
                Width = 250,
                Height = 130,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 14, 14),
                Padding = new Padding(14),
                Cursor = Cursors.Hand
            };

            Label title = new Label
            {
                Text = heading,
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold),
                ForeColor = Theme.DarkText,
                Cursor = Cursors.Hand
            };

            Label body = new Label
            {
                Text = description,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Theme.MutedText,
                Cursor = Cursors.Hand
            };

            Panel accent = new Panel
            {
                Dock = DockStyle.Left,
                Width = 4,
                BackColor = Theme.Gold
            };

            void RunClick()
            {
                onClick?.Invoke();
            }

            card.Click += (s, e) => RunClick();
            title.Click += (s, e) => RunClick();
            body.Click += (s, e) => RunClick();
            accent.Click += (s, e) => RunClick();

            card.MouseEnter += (s, e) =>
            {
                card.BackColor = Color.FromArgb(248, 248, 248);
            };

            card.MouseLeave += (s, e) =>
            {
                card.BackColor = Color.White;
            };

            card.Controls.Add(body);
            card.Controls.Add(title);
            card.Controls.Add(accent);

            return card;
        }
    }
}
