using System;
using System.IO;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using WEBStudyBible.Services;
using WEBStudyBible.Helpers;
using WEBStudyBible.Views;

namespace WEBStudyBible
{
    public partial class MainForm : Form
    {
        private Panel pnlTopBar;
        private BufferedPanel pnlLeftSideBar;
        private BufferedPanel pnlMainContent;

        private Label lblTitle;
        private TextBox txtSearchBar;

        private Button btnSearch;
        private Button btnUSFM;
        private Button btnSettings;

        private Button btnHome;
        private Button btnNotes;
        private Button btnReferences;
        private Button btnChapterSubs;
        private Button btnTools;
        private Button btnWordStudy;
        private Button btnTopicalStudy;
        private Button btnThematicStudy;
        private Button btnCurriculum;
        private Button btnSmartAssistant;
        private Button btnBible;

        private Panel notesDropDownPanel;
        private Panel chapterSubsDropDownPanel;
        private Panel bibleBooksPanel;

        private Button activeSidebarButton;
        private Button activeTopButton;
        private Button activeBibleBookButton;

        private bool notesExpanded = false;
        private bool chapterSubsExpanded = false;
        private bool bibleMode = false;

        private readonly Dictionary<string, int> bibleChapterCounts = BibleBookService.GetBibleChapterCounts();

        public MainForm()
        {
            InitializeComponent();

            this.Text = "WEB Study Bible";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Normal;
            this.Size = new Size(1400, 830);
            this.MinimumSize = new Size(1100, 700);

            this.DoubleBuffered = true;

            BuildShell();
            BuildTopBar();
            BuildLeftSidebar();

            ShowHome();
        }

        private void BuildShell()
        {
            Text = "WEB Study Bible";
            MinimumSize = new Size(1100, 700);
            WindowState = FormWindowState.Normal;
            BackColor = Theme.MainBack;

            pnlTopBar = new Panel
            {
                Name = "pnlTopBar",
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = Theme.DarkTop
            };

            pnlLeftSideBar = new BufferedPanel
            {
                Name = "pnlLeftSideBar",
                Dock = DockStyle.Left,
                Width = 245,
                BackColor = Theme.DarkSide,
                Padding = new Padding(10)
            };

            pnlMainContent = new BufferedPanel
            {
                Name = "pnlMainContent",
                Dock = DockStyle.Fill,
                BackColor = Theme.MainBack,
                Padding = new Padding(0)
            };

            Controls.Add(pnlMainContent);
            Controls.Add(pnlLeftSideBar);
            Controls.Add(pnlTopBar);
        }

        private void BuildTopBar()
        {
            pnlTopBar.Controls.Clear();

            lblTitle = new Label
            {
                Text = "WEB Study Bible",
                Dock = DockStyle.Left,
                Width = 240,
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 17F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(18, 0, 0, 0)
            };

            Panel topRightPanel = new Panel
            {
                Dock = DockStyle.Right,
                Width = 620,
                Height = pnlTopBar.Height,
                BackColor = Theme.DarkTop
            };

            btnSettings = CreateTopButton("Settings", 105);
            btnUSFM = CreateTopButton("USFM", 80);
            btnSearch = CreateTopButton("Search", 85);

            txtSearchBar = new TextBox
            {
                Name = "txtSearchBar",
                Width = 310,
                Height = 30,
                Font = new Font("Segoe UI", 11F),
                BorderStyle = BorderStyle.FixedSingle,
                Enabled = true,
                ReadOnly = false,
                TabStop = true
            };

            int paddingRight = 12;
            int spacing = 8;
            int top = 15;

            btnSettings.Left = topRightPanel.Width - btnSettings.Width - paddingRight;
            btnSettings.Top = 14;

            btnUSFM.Left = btnSettings.Left - btnUSFM.Width - spacing;
            btnUSFM.Top = 14;

            btnSearch.Left = btnUSFM.Left - btnSearch.Width - spacing;
            btnSearch.Top = 14;

            txtSearchBar.Left = btnSearch.Left - txtSearchBar.Width - spacing;
            txtSearchBar.Top = 17;

            btnSettings.Click += (s, e) =>
            {
                SetActiveTopButton(btnSettings);
                ShowSettings();
            };

            btnUSFM.Click += (s, e) =>
            {
                SetActiveTopButton(btnUSFM);
                ShowUSFM();
            };

            btnSearch.Click += (s, e) =>
            {
                SetActiveTopButton(btnSearch);
                RunSearch();
            };

            txtSearchBar.KeyDown += TxtSearchBar_KeyDown;

            topRightPanel.Controls.Add(txtSearchBar);
            topRightPanel.Controls.Add(btnSearch);
            topRightPanel.Controls.Add(btnUSFM);
            topRightPanel.Controls.Add(btnSettings);

            txtSearchBar.BringToFront();

            pnlTopBar.Controls.Add(topRightPanel);
            pnlTopBar.Controls.Add(lblTitle);
        }

        private void BuildLeftSidebar()
        {
            pnlLeftSideBar.Controls.Clear();

            btnHome = CreateSidebarButton("Home");
            btnNotes = CreateSidebarButton("Notes");
            btnReferences = CreateSidebarButton("References");
            btnChapterSubs = CreateSidebarButton("Chapter Subs");
            btnTools = CreateSidebarButton("Tools");
            btnWordStudy = CreateSidebarButton("Word Study");
            btnTopicalStudy = CreateSidebarButton("Topical Study");
            btnThematicStudy = CreateSidebarButton("Thematic Study");
            btnCurriculum = CreateSidebarButton("Curriculum");
            btnSmartAssistant = CreateSidebarButton("Smart Assistant");
            btnBible = CreateSidebarButton("Bible");

            notesDropDownPanel = BuildNotesDropDown();
            chapterSubsDropDownPanel = BuildChapterSubsDropDown();
            bibleBooksPanel = BuildBibleBooksPanel();

            btnHome.Click += (s, e) => ShowHome();
            btnNotes.Click += (s, e) => ToggleNotes();
            btnReferences.Click += (s, e) => ShowReferencesPage();
            btnChapterSubs.Click += (s, e) => ToggleChapterSubs();
            btnTools.Click += (s, e) => ShowToolsPage();
            btnWordStudy.Click += (s, e) => ShowWordStudyPage();
            btnTopicalStudy.Click += (s, e) => ShowTopicalStudyPage();
            btnThematicStudy.Click += (s, e) => ShowThematicStudyPage();
            btnCurriculum.Click += (s, e) => ShowCurriculumBuilderPage();
            btnSmartAssistant.Click += (s, e) => ShowSmartAssistantPage();
            btnBible.Click += (s, e) => EnterBibleMode();

            RebuildMainSidebar();
        }

        private void ShowHome()
        {
            notesExpanded = false;
            chapterSubsExpanded = false;

            if (bibleMode)
            {
                RebuildMainSidebar();
            }

            RefreshSidebarDropDowns();

            SetActiveSidebarButton(btnHome);
            ClearActiveTopButton();

            LoadPanel(HomeView.Build(
                onBible: EnterBibleMode,
                onChapterSections: ToggleChapterSubs,
                onNotes: ToggleNotes,
                onReferences: () => ShowReferencesPage(),
                onWordStudy: () => ShowWordStudyPage(),
                onTopicalStudy: () => ShowTopicalStudyPage(),
                onThematicStudy: () => ShowThematicStudyPage(),
                onCurriculum: () => ShowCurriculumBuilderPage(),
                onExport: () => ShowExportBuilderPage(),
                onSmartAssistant: () => ShowSmartAssistantPage()
            ));
        }

        private void ToggleNotes()
        {
            if (bibleMode)
            {
                RebuildMainSidebar();
            }

            notesExpanded = !notesExpanded;
            chapterSubsExpanded = false;

            RefreshSidebarDropDowns();

            SetActiveSidebarButton(btnNotes);
            ClearActiveTopButton();

            LoadPanel(NotesView.Build());
        }

        private void ShowReferencesPage(string prefilledSourceReference = "")
        {
            if (bibleMode)
            {
                RebuildMainSidebar();
            }

            notesExpanded = false;
            chapterSubsExpanded = false;

            RefreshSidebarDropDowns();

            SetActiveSidebarButton(btnReferences);
            ClearActiveTopButton();

            LoadPanel(ReferencesView.Build(prefilledSourceReference));
        }

        private void ToggleChapterSubs()
        {
            if (bibleMode)
            {
                RebuildMainSidebar();
            }

            chapterSubsExpanded = !chapterSubsExpanded;
            notesExpanded = false;

            RefreshSidebarDropDowns();

            SetActiveSidebarButton(btnChapterSubs);
            ClearActiveTopButton();

            LoadPanel(ChapterSubheadingsView.Build());
        }

        private void ShowToolsPage()
        {
            if (bibleMode)
            {
                RebuildMainSidebar();
            }

            notesExpanded = false;
            chapterSubsExpanded = false;

            RefreshSidebarDropDowns();

            SetActiveSidebarButton(btnTools);
            ClearActiveTopButton();

            LoadPanel(ToolsView.Build(() => ShowExportBuilderPage()));
        }

        private void ShowExportBuilderPage(string prefilledScope = "")
        {
            if (bibleMode)
            {
                RebuildMainSidebar();
            }

            notesExpanded = false;
            chapterSubsExpanded = false;

            RefreshSidebarDropDowns();

            SetActiveSidebarButton(btnTools);
            ClearActiveTopButton();

            LoadPanel(ExportBuilderView.Build(prefilledScope));
        }

        private void ShowTopicalStudyPage(string prefilledReference = "")
        {
            if (bibleMode)
            {
                RebuildMainSidebar();
            }

            notesExpanded = false;
            chapterSubsExpanded = false;

            RefreshSidebarDropDowns();

            SetActiveSidebarButton(btnTopicalStudy);
            ClearActiveTopButton();

            LoadPanel(TopicalStudyView.Build(prefilledReference));
        }

        private void ShowThematicStudyPage(string prefilledReference = "")
        {
            if (bibleMode)
            {
                RebuildMainSidebar();
            }

            notesExpanded = false;
            chapterSubsExpanded = false;

            RefreshSidebarDropDowns();

            SetActiveSidebarButton(btnThematicStudy);
            ClearActiveTopButton();

            LoadPanel(ThematicStudyView.Build(prefilledReference));
        }

        private void ShowWordStudyPage(string prefilledReference = "")
        {
            if (bibleMode)
            {
                RebuildMainSidebar();
            }

            notesExpanded = false;
            chapterSubsExpanded = false;

            RefreshSidebarDropDowns();

            SetActiveSidebarButton(btnWordStudy);
            ClearActiveTopButton();

            LoadPanel(WordStudyView.Build(prefilledReference));
        }

        private void ShowCurriculumBuilderPage(string prefilledReference = "")
        {
            if (bibleMode)
            {
                RebuildMainSidebar();
            }

            notesExpanded = false;
            chapterSubsExpanded = false;

            RefreshSidebarDropDowns();

            SetActiveSidebarButton(btnCurriculum);
            ClearActiveTopButton();

            LoadPanel(CurriculumBuilderView.Build(prefilledReference));
        }

        private void ShowSmartAssistantPage(string prefilledReference = "")
        {
            if (bibleMode)
            {
                RebuildMainSidebar();
            }

            notesExpanded = false;
            chapterSubsExpanded = false;

            RefreshSidebarDropDowns();

            SetActiveSidebarButton(btnSmartAssistant);
            ClearActiveTopButton();

            LoadPanel(SmartAssistantView.Build(prefilledReference));
        }

        private void EnterBibleMode()
        {
            bibleMode = true;
            notesExpanded = false;
            chapterSubsExpanded = false;
            activeBibleBookButton = null;

            pnlLeftSideBar.SuspendLayout();
            pnlLeftSideBar.Controls.Clear();

            bibleBooksPanel.Visible = true;
            notesDropDownPanel.Visible = false;
            chapterSubsDropDownPanel.Visible = false;

            AddSidebarControl(bibleBooksPanel);
            AddSidebarControl(btnBible);
            AddSidebarControl(btnHome);

            pnlLeftSideBar.ResumeLayout(true);
            pnlLeftSideBar.PerformLayout();

            SetActiveSidebarButton(btnBible);
            ClearActiveTopButton();

            LoadPanel(SimplePageView.Build(
                "Bible",
                "Choose a Bible book from the left sidebar."
            ));
        }

        private void RebuildMainSidebar()
        {
            bibleMode = false;

            pnlLeftSideBar.SuspendLayout();
            pnlLeftSideBar.Controls.Clear();

            notesDropDownPanel.Visible = notesExpanded;
            chapterSubsDropDownPanel.Visible = chapterSubsExpanded;
            bibleBooksPanel.Visible = false;

            AddSidebarControl(btnBible);
            AddSidebarControl(btnCurriculum);
            AddSidebarControl(btnThematicStudy);
            AddSidebarControl(btnTopicalStudy);
            AddSidebarControl(btnWordStudy);
            AddSidebarControl(btnTools);

            AddSidebarControl(chapterSubsDropDownPanel);
            AddSidebarControl(btnChapterSubs);

            AddSidebarControl(btnReferences);

            AddSidebarControl(notesDropDownPanel);
            AddSidebarControl(btnNotes);

            AddSidebarControl(btnSmartAssistant);
            AddSidebarControl(btnHome);

            pnlLeftSideBar.ResumeLayout(true);
        }

        private void AddSidebarControl(Control control)
        {
            control.Dock = DockStyle.Top;
            pnlLeftSideBar.Controls.Add(control);
        }

        private Button CreateSidebarButton(string text)
        {
            Button button = new Button
            {
                Text = text,
                Height = 46,
                FlatStyle = FlatStyle.Flat,
                BackColor = Theme.DarkSide,
                ForeColor = Theme.LightText,
                Font = new Font("Segoe UI", 10.5F),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(14, 0, 0, 0),
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;

            button.MouseEnter += (s, e) =>
            {
                if (button != activeSidebarButton)
                    button.BackColor = Theme.DarkSideHover;
            };

            button.MouseLeave += (s, e) =>
            {
                if (button != activeSidebarButton)
                    button.BackColor = Theme.DarkSide;
            };

            return button;
        }

        private Button CreateTopButton(string text, int width)
        {
            Button button = new Button
            {
                Text = text,
                Width = width,
                Height = 35,
                FlatStyle = FlatStyle.Flat,
                BackColor = Theme.DarkTop,
                ForeColor = Theme.LightText,
                Font = new Font("Segoe UI", 10F),
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;

            button.MouseEnter += (s, e) =>
            {
                if (button != activeTopButton)
                    button.BackColor = Theme.DarkSideHover;
            };

            button.MouseLeave += (s, e) =>
            {
                if (button != activeTopButton)
                    button.BackColor = Theme.DarkTop;
            };

            return button;
        }

        private Button CreateSmallDropDownButton(string text)
        {
            Button button = new Button
            {
                Text = text,
                Width = 62,
                Height = 30,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(54, 61, 72),
                ForeColor = Theme.LightText,
                Font = new Font("Segoe UI", 8.5F),
                Cursor = Cursors.Hand,
                Margin = new Padding(2)
            };

            button.FlatAppearance.BorderSize = 0;

            return button;
        }

        private void OpenNotesForReference(string reference)
        {
            if (bibleMode)
            {
                RebuildMainSidebar();
            }

            notesExpanded = true;
            chapterSubsExpanded = false;

            RefreshSidebarDropDowns();

            SetActiveSidebarButton(btnNotes);
            ClearActiveTopButton();

            LoadPanel(NotesView.Build(reference));
        }

        private void SetActiveBibleBookButton(Button button)
        {
            if (activeBibleBookButton != null)
            {
                activeBibleBookButton.BackColor = Theme.DarkSide;
                activeBibleBookButton.ForeColor = Theme.LightText;
            }

            activeBibleBookButton = button;

            activeBibleBookButton.BackColor = Theme.Gold;
            activeBibleBookButton.ForeColor = Color.Black;
        }

        private void SetActiveSidebarButton(Button button)
        {
            if (activeSidebarButton != null)
            {
                activeSidebarButton.BackColor = Theme.DarkSide;
                activeSidebarButton.ForeColor = Theme.LightText;
            }

            activeSidebarButton = button;
            activeSidebarButton.BackColor = Theme.Gold;
            activeSidebarButton.ForeColor = Color.Black;
        }

        private void SetActiveTopButton(Button button)
        {
            if (activeTopButton != null)
            {
                activeTopButton.BackColor = Theme.DarkTop;
                activeTopButton.ForeColor = Theme.LightText;
            }

            activeTopButton = button;
            activeTopButton.BackColor = Theme.Gold;
            activeTopButton.ForeColor = Color.Black;
        }

        private void ClearActiveTopButton()
        {
            if (activeTopButton != null)
            {
                activeTopButton.BackColor = Theme.DarkTop;
                activeTopButton.ForeColor = Theme.LightText;
                activeTopButton = null;
            }
        }

        private void ClearActiveSidebarButton()
        {
            if (activeSidebarButton != null)
            {
                activeSidebarButton.BackColor = Theme.DarkSide;
                activeSidebarButton.ForeColor = Theme.LightText;
                activeSidebarButton = null;
            }
        }

        private void LoadPanel(Panel panel)
        {
            pnlMainContent.Controls.Clear();
            panel.Dock = DockStyle.Fill;
            pnlMainContent.Controls.Add(panel);
        }

        private Panel BuildNotesDropDown()
        {
            Panel panel = new Panel
            {
                Height = 170,
                BackColor = Color.FromArgb(26, 30, 36),
                Padding = new Padding(8),
                Visible = false
            };

            RichTextBox rtbNotePreview = new RichTextBox
            {
                Dock = DockStyle.Top,
                Height = 85,
                BorderStyle = BorderStyle.None,
                BackColor = Color.White,
                ForeColor = Color.Black,
                Font = new Font("Segoe UI", 9F),
                Text = "Quick note..."
            };

            FlowLayoutPanel buttonRow = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 42,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };

            Button btnSaveNote = CreateSmallDropDownButton("Save");
            Button btnLoadNote = CreateSmallDropDownButton("Load");
            Button btnDeleteNote = CreateSmallDropDownButton("Delete");

            btnSaveNote.Click += (s, e) => MessageBox.Show("Sidebar quick-save note logic will go here.");
            btnLoadNote.Click += (s, e) => MessageBox.Show("Sidebar quick-load note logic will go here.");
            btnDeleteNote.Click += (s, e) => rtbNotePreview.Clear();

            buttonRow.Controls.Add(btnSaveNote);
            buttonRow.Controls.Add(btnLoadNote);
            buttonRow.Controls.Add(btnDeleteNote);

            panel.Controls.Add(buttonRow);
            panel.Controls.Add(rtbNotePreview);

            return panel;
        }

        private Panel BuildChapterSubsDropDown()
        {
            Panel panel = new Panel
            {
                Height = 190,
                BackColor = Color.FromArgb(26, 30, 36),
                Padding = new Padding(8),
                Visible = false
            };

            Label lbl = new Label
            {
                Text = "Build chapter sections:",
                ForeColor = Theme.LightText,
                Dock = DockStyle.Top,
                Height = 24,
                Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold)
            };

            TextBox txtSectionTitle = new TextBox
            {
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 9F),
                PlaceholderText = "Section title..."
            };

            TextBox txtReferenceRange = new TextBox
            {
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 9F),
                PlaceholderText = "Example: Genesis 1:1-5"
            };

            Button btnAddSection = CreateSmallDropDownButton("Add Section");
            btnAddSection.Dock = DockStyle.Top;
            btnAddSection.Height = 32;
            btnAddSection.Width = 120;

            btnAddSection.Click += (s, e) =>
            {
                LoadPanel(SimplePageView.Build(
                    "Chapter Subheadings",
                    $"Section builder logic will appear here.\n\nTitle: {txtSectionTitle.Text}\nRange: {txtReferenceRange.Text}"
                ));
            };

            panel.Controls.Add(btnAddSection);
            panel.Controls.Add(txtReferenceRange);
            panel.Controls.Add(txtSectionTitle);
            panel.Controls.Add(lbl);

            return panel;
        }

        private Panel BuildBibleBooksPanel()
        {
            Panel panel = new Panel
            {
                BackColor = Color.FromArgb(26, 30, 36),
                AutoScroll = true,
                Visible = false,
                Height = 520,
                Padding = new Padding(0, 6, 0, 6)
            };

            int y = 8;

            AddBibleSectionLabel(panel, "Old Testament", ref y);

            foreach (var book in BibleBookService.GetOldTestamentBooks())
            {
                AddBibleBookButton(panel, book, ref y);
            }

            AddBibleSectionLabel(panel, "New Testament", ref y);

            foreach (var book in BibleBookService.GetNewTestamentBooks())
            {
                AddBibleBookButton(panel, book, ref y);
            }

            return panel;
        }

        private void AddBibleSectionLabel(Panel panel, string text, ref int y)
        {
            Label label = new Label
            {
                Text = text,
                Width = 205,
                Height = 30,
                Left = 8,
                Top = y,
                ForeColor = Theme.Gold,
                BackColor = Color.FromArgb(26, 30, 36),
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0)
            };

            panel.Controls.Add(label);
            y += 34;
        }

        private void AddBibleBookButton(Panel panel, string book, ref int y)
        {
            Button bookButton = new Button
            {
                Text = book,
                Width = 205,
                Height = 38,
                Left = 8,
                Top = y,
                FlatStyle = FlatStyle.Flat,
                BackColor = Theme.DarkSide,
                ForeColor = Theme.LightText,
                Font = new Font("Segoe UI", 9.5F),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0),
                Cursor = Cursors.Hand
            };

            bookButton.FlatAppearance.BorderSize = 0;

            bookButton.MouseEnter += (s, e) =>
            {
                if (bookButton != activeBibleBookButton)
                    bookButton.BackColor = Theme.DarkSideHover;
            };

            bookButton.MouseLeave += (s, e) =>
            {
                if (bookButton != activeBibleBookButton)
                    bookButton.BackColor = Theme.DarkSide;
            };

            string selectedBook = book;

            bookButton.Click += (s, e) =>
            {
                SetActiveSidebarButton(btnBible);
                SetActiveBibleBookButton(bookButton);
                ClearActiveTopButton();

                LoadPanel(BibleBookChapterView.Build(
                    selectedBook,
                    bibleChapterCounts[selectedBook],
                    0,
                    OpenNotesForReference,
                    ShowReferencesPage,
                    ShowTopicalStudyPage,
                    ShowThematicStudyPage,
                    ShowWordStudyPage,
                    ShowCurriculumBuilderPage,
                    ShowExportBuilderPage,
                    ShowSmartAssistantPage
                ));
            };

            panel.Controls.Add(bookButton);
            y += 42;
        }

        private void RunSearch()
        {
            string query = txtSearchBar.Text.Trim();

            if (string.IsNullOrWhiteSpace(query))
            {
                MessageBox.Show("Type something into the search box first.");
                txtSearchBar.Focus();
                return;
            }

            SetActiveTopButton(btnSearch);

            var reference = BibleReferenceParser.TryParse(query);

            if (reference != null)
            {
                OpenBibleReference(reference.BookName, reference.ChapterNumber);
                return;
            }

            if (bibleMode)
            {
                RebuildMainSidebar();
            }

            notesExpanded = false;
            chapterSubsExpanded = false;

            RefreshSidebarDropDowns();
            ClearActiveSidebarButton();

            LoadPanel(SearchResultsView.Build(query));
        }

        private void OpenBibleReference(string bookName, int chapterNumber)
        {
            if (!bibleChapterCounts.ContainsKey(bookName))
            {
                MessageBox.Show($"Could not find Bible book: {bookName}");
                return;
            }

            if (!bibleMode)
            {
                EnterBibleMode();
            }

            SetActiveSidebarButton(btnBible);
            SetActiveTopButton(btnSearch);

            LoadPanel(BibleBookChapterView.Build(
                bookName,
                bibleChapterCounts[bookName],
                chapterNumber,
                OpenNotesForReference,
                ShowReferencesPage,
                ShowTopicalStudyPage,
                ShowThematicStudyPage,
                ShowWordStudyPage,
                ShowCurriculumBuilderPage,
                ShowExportBuilderPage,
                ShowSmartAssistantPage
            ));
        }

        private void ShowUSFM()
        {
            var settings = SettingsService.GetSettings();

            string bundledUsfmFolder = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "BibleData",
                "web-eng_usfm"
            );

            string startingFolder = "";

            if (Directory.Exists(bundledUsfmFolder))
            {
                startingFolder = bundledUsfmFolder;
            }
            else if (!string.IsNullOrWhiteSpace(settings.DefaultUsfmFolder) &&
                     Directory.Exists(settings.DefaultUsfmFolder))
            {
                startingFolder = settings.DefaultUsfmFolder;
            }

            using FolderBrowserDialog folderDialog = new FolderBrowserDialog
            {
                Description = "Select the folder containing WEB Bible USFM files"
            };

            if (!string.IsNullOrWhiteSpace(startingFolder))
            {
                folderDialog.SelectedPath = startingFolder;
            }

            if (folderDialog.ShowDialog() == DialogResult.OK)
            {
                BibleLibraryService.ImportUsfmFolder(folderDialog.SelectedPath);

                settings.DefaultUsfmFolder = folderDialog.SelectedPath;
                SettingsService.SaveSettings(settings);

                MessageBox.Show(
                    $"USFM import complete.\n\nBooks loaded: {BibleLibraryService.GetLoadedBookCount()}",
                    "WEB Bible Import"
                );

                SetActiveTopButton(btnUSFM);

                LoadPanel(SimplePageView.Build(
                    "USFM Bible Import",
                    $"Imported {BibleLibraryService.GetLoadedBookCount()} Bible book(s).\n\nStorage:\n{BibleLibraryStorageService.GetStoragePath()}"
                ));
            }
        }

        private void ShowSettings()
        {
            if (bibleMode)
            {
                RebuildMainSidebar();
            }

            notesExpanded = false;
            chapterSubsExpanded = false;

            RefreshSidebarDropDowns();

            SetActiveTopButton(btnSettings);

            LoadPanel(SettingsView.Build());
        }

        private void TxtSearchBar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                RunSearch();
            }
        }

        private void RefreshSidebarDropDowns()
        {
            pnlLeftSideBar.SuspendLayout();

            notesDropDownPanel.Visible = notesExpanded;
            chapterSubsDropDownPanel.Visible = chapterSubsExpanded;

            pnlLeftSideBar.ResumeLayout(true);
            pnlLeftSideBar.PerformLayout();
        }
    }
}
