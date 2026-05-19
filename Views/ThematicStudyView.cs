using System.Drawing;
using System.Windows.Forms;
using WEBStudyBible.Helpers;
using WEBStudyBible.Models;
using WEBStudyBible.Services;

namespace WEBStudyBible.Views
{
    public static class ThematicStudyView
    {
        public static Panel Build(string prefilledReference = "")
        {
            ThematicStudyEntry? currentEntry = null;

            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.MainBack,
                Padding = new Padding(24)
            };

            Label title = new Label
            {
                Text = "Thematic Study",
                Dock = DockStyle.Top,
                Height = 55,
                Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold),
                ForeColor = Theme.DarkText
            };

            Label storageInfo = new Label
            {
                Text = $"Saved to: {ThematicStudyService.GetStoragePath()}",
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
                Text = "Saved Theme Entries",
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

            TextBox txtTheme = new TextBox
            {
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI", 10.5F),
                PlaceholderText = "Theme, example: Covenant, Kingdom, Messiah, Resurrection"
            };

            TextBox txtReference = new TextBox
            {
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI", 10.5F),
                PlaceholderText = "Reference, example: Genesis 12 or Luke 24",
                Text = prefilledReference
            };

            RichTextBox txtNote = new RichTextBox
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

                foreach (ThematicStudyEntry entry in ThematicStudyService.GetAllEntries())
                {
                    lstEntries.Items.Add(entry);
                }
            }

            void ClearEditor()
            {
                currentEntry = null;
                txtTheme.Clear();
                txtReference.Text = prefilledReference;
                txtNote.Clear();
                txtTheme.Focus();
            }

            btnNew.Click += (s, e) =>
            {
                ClearEditor();
            };

            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtTheme.Text))
                {
                    MessageBox.Show("Theme is required.");
                    return;
                }

                if (currentEntry == null)
                {
                    currentEntry = new ThematicStudyEntry();
                }

                currentEntry.Theme = txtTheme.Text.Trim();
                currentEntry.Reference = txtReference.Text.Trim();
                currentEntry.Note = txtNote.Text.Trim();

                ThematicStudyService.SaveEntry(currentEntry);

                RefreshList();

                MessageBox.Show("Thematic study entry saved.");
            };

            btnDelete.Click += (s, e) =>
            {
                if (currentEntry == null)
                {
                    MessageBox.Show("Select an entry to delete first.");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Delete this thematic study entry?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    ThematicStudyService.DeleteEntry(currentEntry);
                    ClearEditor();
                    RefreshList();
                }
            };

            lstEntries.SelectedIndexChanged += (s, e) =>
            {
                if (lstEntries.SelectedItem is ThematicStudyEntry selectedEntry)
                {
                    currentEntry = selectedEntry;
                    txtTheme.Text = selectedEntry.Theme;
                    txtReference.Text = selectedEntry.Reference;
                    txtNote.Text = selectedEntry.Note;
                }
            };

            buttonPanel.Controls.Add(btnNew);
            buttonPanel.Controls.Add(btnSave);
            buttonPanel.Controls.Add(btnDelete);

            leftPanel.Controls.Add(lstEntries);
            leftPanel.Controls.Add(listTitle);

            editorPanel.Controls.Add(txtNote);
            editorPanel.Controls.Add(buttonPanel);
            editorPanel.Controls.Add(txtReference);
            editorPanel.Controls.Add(txtTheme);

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
