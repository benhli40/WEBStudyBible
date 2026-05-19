using System.Drawing;
using System.Windows.Forms;
using WEBStudyBible.Helpers;
using WEBStudyBible.Models;
using WEBStudyBible.Services;

namespace WEBStudyBible.Views
{
    public static class NotesView
    {
        public static Panel Build(string prefilledReference = "")
        {
            NoteEntry? currentNote = null;

            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.MainBack,
                Padding = new Padding(24)
            };

            Label title = new Label
            {
                Text = "Notes",
                Dock = DockStyle.Top,
                Height = 55,
                Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold),
                ForeColor = Theme.DarkText
            };

            Label storageInfo = new Label
            {
                Text = $"Saved to: {NoteService.GetStoragePath()}",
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
                Width = 260,
                BackColor = Color.White,
                Padding = new Padding(8)
            };

            Label listTitle = new Label
            {
                Text = "Saved Notes",
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold),
                ForeColor = Theme.DarkText
            };

            ListBox lstNotes = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F),
                BorderStyle = BorderStyle.FixedSingle
            };

            Panel editorPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.MainBack,
                Padding = new Padding(16, 0, 0, 0)
            };

            TextBox txtTitle = new TextBox
            {
                Dock = DockStyle.Top,
                Height = 34,
                Font = new Font("Segoe UI", 12F),
                PlaceholderText = "Note title..."
            };

            TextBox txtReference = new TextBox
            {
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI", 10.5F),
                PlaceholderText = "Optional Bible reference, example: Genesis 1 or John 3:16",
                Text = prefilledReference
            };

            Panel buttonPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 48,
                BackColor = Theme.MainBack
            };

            Button btnNewNote = CreateButton("New");
            Button btnSaveNote = CreateButton("Save");
            Button btnDeleteNote = CreateButton("Delete");

            btnNewNote.Left = 0;
            btnSaveNote.Left = 95;
            btnDeleteNote.Left = 190;

            RichTextBox txtBody = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 11F),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                ForeColor = Color.Black
            };

            void RefreshNotesList()
            {
                lstNotes.Items.Clear();

                foreach (NoteEntry note in NoteService.GetAllNotes())
                {
                    lstNotes.Items.Add(note);
                }
            }

            void ClearEditor()
            {
                currentNote = null;
                txtTitle.Clear();
                txtReference.Clear();
                txtBody.Clear();
                txtTitle.Focus();
            }

            btnNewNote.Click += (s, e) =>
            {
                ClearEditor();
            };

            btnSaveNote.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtTitle.Text) &&
                    string.IsNullOrWhiteSpace(txtBody.Text))
                {
                    MessageBox.Show("Write a title or note body before saving.");
                    return;
                }

                if (currentNote == null)
                {
                    currentNote = new NoteEntry();
                }

                currentNote.Title = string.IsNullOrWhiteSpace(txtTitle.Text)
                    ? "Untitled Note"
                    : txtTitle.Text.Trim();

                currentNote.Reference = txtReference.Text.Trim();
                currentNote.Body = txtBody.Text;

                NoteService.SaveNote(currentNote);

                RefreshNotesList();

                MessageBox.Show("Note saved.");
            };

            btnDeleteNote.Click += (s, e) =>
            {
                if (currentNote == null)
                {
                    MessageBox.Show("Select a note to delete first.");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Delete this note?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    NoteService.DeleteNote(currentNote);
                    ClearEditor();
                    RefreshNotesList();
                }
            };

            lstNotes.SelectedIndexChanged += (s, e) =>
            {
                if (lstNotes.SelectedItem is NoteEntry selectedNote)
                {
                    currentNote = selectedNote;
                    txtTitle.Text = selectedNote.Title;
                    txtBody.Text = selectedNote.Body;
                }
            };

            buttonPanel.Controls.Add(btnNewNote);
            buttonPanel.Controls.Add(btnSaveNote);
            buttonPanel.Controls.Add(btnDeleteNote);

            leftPanel.Controls.Add(lstNotes);
            leftPanel.Controls.Add(listTitle);

            editorPanel.Controls.Add(txtBody);
            editorPanel.Controls.Add(buttonPanel);
            editorPanel.Controls.Add(txtReference);
            editorPanel.Controls.Add(txtTitle);

            mainLayout.Controls.Add(editorPanel);
            mainLayout.Controls.Add(leftPanel);

            panel.Controls.Add(mainLayout);
            panel.Controls.Add(storageInfo);
            panel.Controls.Add(title);

            RefreshNotesList();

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
