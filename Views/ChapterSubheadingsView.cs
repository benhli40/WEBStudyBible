using System;
using System.Drawing;
using System.Windows.Forms;
using WEBStudyBible.Helpers;
using WEBStudyBible.Models;
using WEBStudyBible.Services;

namespace WEBStudyBible.Views
{
    public static class ChapterSubheadingsView
    {
        public static Panel Build()
        {
            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.MainBack,
                Padding = new Padding(24)
            };

            Label title = new Label
            {
                Text = "Chapter Subheadings",
                Dock = DockStyle.Top,
                Height = 55,
                Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold),
                ForeColor = Theme.DarkText
            };

            Label subtitle = new Label
            {
                Text = "Create paragraph-style Scripture sections so long Bible chapters do not read like one massive wall of text.",
                Dock = DockStyle.Top,
                Height = 34,
                Font = new Font("Segoe UI", 11F),
                ForeColor = Theme.MutedText
            };

            Label storageInfo = new Label
            {
                Text = $"Saved to: {ChapterSectionService.GetStoragePath()}",
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(100, 100, 100)
            };

            Panel formPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 145,
                BackColor = Color.White,
                Padding = new Padding(12)
            };

            TextBox txtBook = CreateTextBox("Book name, example: Genesis");
            TextBox txtChapter = CreateTextBox("Chapter, example: 1");
            TextBox txtVerseStart = CreateTextBox("Start verse, example: 1");
            TextBox txtVerseEnd = CreateTextBox("End verse, example: 5");
            TextBox txtHeading = CreateTextBox("Heading, example: Creation Begins");

            Button btnAdd = CreateButton("Add Section");
            Button btnDelete = CreateButton("Delete Selected");

            ListBox lstSections = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 11F),
                BorderStyle = BorderStyle.FixedSingle
            };

            void RefreshList()
            {
                lstSections.Items.Clear();

                foreach (var section in ChapterSectionService.GetAllSections())
                {
                    lstSections.Items.Add(section);
                }
            }

            btnAdd.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtBook.Text) ||
                    string.IsNullOrWhiteSpace(txtChapter.Text) ||
                    string.IsNullOrWhiteSpace(txtVerseStart.Text) ||
                    string.IsNullOrWhiteSpace(txtVerseEnd.Text) ||
                    string.IsNullOrWhiteSpace(txtHeading.Text))
                {
                    MessageBox.Show("Fill out all section fields first.");
                    return;
                }

                if (!int.TryParse(txtChapter.Text.Trim(), out int chapterNumber) ||
                    !int.TryParse(txtVerseStart.Text.Trim(), out int verseStart) ||
                    !int.TryParse(txtVerseEnd.Text.Trim(), out int verseEnd))
                {
                    MessageBox.Show("Chapter, start verse, and end verse must be numbers.");
                    return;
                }

                ChapterSection section = new ChapterSection
                {
                    BookName = txtBook.Text.Trim(),
                    ChapterNumber = chapterNumber,
                    VerseStart = verseStart,
                    VerseEnd = verseEnd,
                    Heading = txtHeading.Text.Trim()
                };

                ChapterSectionService.AddSection(section);

                txtBook.Clear();
                txtChapter.Clear();
                txtVerseStart.Clear();
                txtVerseEnd.Clear();
                txtHeading.Clear();

                RefreshList();
            };

            btnDelete.Click += (s, e) =>
            {
                if (lstSections.SelectedItem is ChapterSection selectedSection)
                {
                    ChapterSectionService.DeleteSection(selectedSection);
                    RefreshList();
                }
            };

            int left = 0;
            int top = 0;
            int spacing = 8;

            txtBook.SetBounds(left, top, 180, 30);
            txtChapter.SetBounds(txtBook.Right + spacing, top, 90, 30);
            txtVerseStart.SetBounds(txtChapter.Right + spacing, top, 105, 30);
            txtVerseEnd.SetBounds(txtVerseStart.Right + spacing, top, 105, 30);

            txtHeading.SetBounds(left, 45, 490, 30);

            btnAdd.SetBounds(left, 88, 120, 34);
            btnDelete.SetBounds(btnAdd.Right + spacing, 88, 135, 34);

            formPanel.Controls.Add(txtBook);
            formPanel.Controls.Add(txtChapter);
            formPanel.Controls.Add(txtVerseStart);
            formPanel.Controls.Add(txtVerseEnd);
            formPanel.Controls.Add(txtHeading);
            formPanel.Controls.Add(btnAdd);
            formPanel.Controls.Add(btnDelete);

            panel.Controls.Add(lstSections);
            panel.Controls.Add(formPanel);
            panel.Controls.Add(storageInfo);
            panel.Controls.Add(subtitle);
            panel.Controls.Add(title);

            RefreshList();

            return panel;
        }

        private static TextBox CreateTextBox(string placeholder)
        {
            return new TextBox
            {
                Font = new Font("Segoe UI", 10F),
                PlaceholderText = placeholder,
                BorderStyle = BorderStyle.FixedSingle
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

            return button;
        }
    }
}
