using System.Drawing;
using System.Windows.Forms;
using WEBStudyBible.Helpers;
using WEBStudyBible.Models;
using WEBStudyBible.Services;

namespace WEBStudyBible.Views
{
    public static class WordStudyView
    {
        public static Panel Build(string prefilledReference = "")
        {
            WordStudyEntry? currentEntry = null;

            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.MainBack,
                Padding = new Padding(24)
            };

            Label title = new Label
            {
                Text = "Word Study",
                Dock = DockStyle.Top,
                Height = 55,
                Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold),
                ForeColor = Theme.DarkText
            };

            Label storageInfo = new Label
            {
                Text = $"Saved to: {WordStudyService.GetStoragePath()}",
                Dock = DockStyle.Top,
                Height = 26,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(100, 100, 100)
            };

            Panel mainLayout = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.MainBack
            };

            Panel leftPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 340,
                BackColor = Color.White,
                Padding = new Padding(8)
            };

            Label listTitle = new Label
            {
                Text = "Saved Word Studies",
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold),
                ForeColor = Theme.DarkText
            };

            ListBox lstEntries = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F),
                BorderStyle = BorderStyle.FixedSingle
            };

            Panel editorPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.MainBack,
                Padding = new Padding(16, 0, 0, 0)
            };

            TextBox txtWord = new TextBox
            {
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI", 10.5F),
                PlaceholderText = "Word, example: grace, faith, covenant, kingdom"
            };

            TextBox txtReference = new TextBox
            {
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI", 10.5F),
                PlaceholderText = "Reference, example: Ephesians 2",
                Text = prefilledReference
            };

            TextBox txtDefinition = new TextBox
            {
                Dock = DockStyle.Top,
                Height = 34,
                Font = new Font("Segoe UI", 10.5F),
                PlaceholderText = "Definition or short meaning..."
            };

            RichTextBox txtNotes = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 11F),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                ForeColor = Color.Black
            };

            Panel buttonPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 48,
                BackColor = Theme.MainBack
            };

            Button btnNew = CreateButton("New");
            Button btnSave = CreateButton("Save");
            Button btnDelete = CreateButton("Delete");

            btnNew.Left = 0;
            btnSave.Left = 95;
            btnDelete.Left = 190;

            void RefreshList()
            {
                lstEntries.Items.Clear();

                foreach (WordStudyEntry entry in WordStudyService.GetAllEntries())
                {
                    lstEntries.Items.Add(entry);
                }
            }

            void ClearEditor()
            {
                currentEntry = null;
                txtWord.Clear();
                txtReference.Text = prefilledReference;
                txtDefinition.Clear();
                txtNotes.Clear();
                txtWord.Focus();
            }

            btnNew.Click += (s, e) =>
            {
                ClearEditor();
            };

            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtWord.Text))
                {
                    MessageBox.Show("Word is required.");
                    return;
                }

                if (currentEntry == null)
                {
                    currentEntry = new WordStudyEntry();
                }

                currentEntry.Word = txtWord.Text.Trim();
                currentEntry.Reference = txtReference.Text.Trim();
                currentEntry.Definition = txtDefinition.Text.Trim();
                currentEntry.Notes = txtNotes.Text.Trim();

                WordStudyService.SaveEntry(currentEntry);

                RefreshList();

                MessageBox.Show("Word study entry saved.");
            };

            btnDelete.Click += (s, e) =>
            {
                if (currentEntry == null)
                {
                    MessageBox.Show("Select a word study entry to delete first.");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Delete this word study entry?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    WordStudyService.DeleteEntry(currentEntry);
                    ClearEditor();
                    RefreshList();
                }
            };

            lstEntries.SelectedIndexChanged += (s, e) =>
            {
                if (lstEntries.SelectedItem is WordStudyEntry selectedEntry)
                {
                    currentEntry = selectedEntry;
                    txtWord.Text = selectedEntry.Word;
                    txtReference.Text = selectedEntry.Reference;
                    txtDefinition.Text = selectedEntry.Definition;
                    txtNotes.Text = selectedEntry.Notes;
                }
            };

            buttonPanel.Controls.Add(btnNew);
            buttonPanel.Controls.Add(btnSave);
            buttonPanel.Controls.Add(btnDelete);

            leftPanel.Controls.Add(lstEntries);
            leftPanel.Controls.Add(listTitle);

            editorPanel.Controls.Add(txtNotes);
            editorPanel.Controls.Add(buttonPanel);
            editorPanel.Controls.Add(txtDefinition);
            editorPanel.Controls.Add(txtReference);
            editorPanel.Controls.Add(txtWord);

            mainLayout.Controls.Add(editorPanel);
            mainLayout.Controls.Add(leftPanel);

            panel.Controls.Add(mainLayout);
            panel.Controls.Add(storageInfo);
            panel.Controls.Add(title);

            RefreshList();

            return panel;
        }

        private static Button CreateButton(string text)
        {
            Button button = new Button
            {
                Text = text,
                Width = 85,
                Height = 34,
                Top = 7,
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
