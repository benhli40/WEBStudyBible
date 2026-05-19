using System.Drawing;
using System.Windows.Forms;
using WEBStudyBible.Helpers;
using WEBStudyBible.Models;
using WEBStudyBible.Services;

namespace WEBStudyBible.Views
{
    public static class ReferencesView
    {
        public static Panel Build(string prefilledSourceReference = "")
        {
            ReferenceEntry? currentReference = null;

            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.MainBack,
                Padding = new Padding(24)
            };

            Label title = new Label
            {
                Text = "References",
                Dock = DockStyle.Top,
                Height = 55,
                Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold),
                ForeColor = Theme.DarkText
            };

            Label storageInfo = new Label
            {
                Text = $"Saved to: {ReferenceService.GetStoragePath()}",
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
                Text = "Saved References",
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold),
                ForeColor = Theme.DarkText
            };

            ListBox lstReferences = new ListBox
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

            TextBox txtSourceReference = new TextBox
            {
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI", 10.5F),
                PlaceholderText = "Source reference, example: Genesis 1",
                Text = prefilledSourceReference
            };

            TextBox txtTargetReference = new TextBox
            {
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI", 10.5F),
                PlaceholderText = "Target reference, example: John 1:1-3"
            };

            TextBox txtNote = new TextBox
            {
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI", 10.5F),
                PlaceholderText = "Optional note, example: Creation through the Word"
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

            void RefreshReferencesList()
            {
                lstReferences.Items.Clear();

                foreach (ReferenceEntry reference in ReferenceService.GetAllReferences())
                {
                    lstReferences.Items.Add(reference);
                }
            }

            void ClearEditor()
            {
                currentReference = null;
                txtSourceReference.Text = prefilledSourceReference;
                txtTargetReference.Clear();
                txtNote.Clear();
                txtSourceReference.Focus();
            }

            btnNew.Click += (s, e) =>
            {
                ClearEditor();
            };

            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtSourceReference.Text) ||
                    string.IsNullOrWhiteSpace(txtTargetReference.Text))
                {
                    MessageBox.Show("Source reference and target reference are required.");
                    return;
                }

                if (currentReference == null)
                {
                    currentReference = new ReferenceEntry();
                }

                currentReference.SourceReference = txtSourceReference.Text.Trim();
                currentReference.TargetReference = txtTargetReference.Text.Trim();
                currentReference.Note = txtNote.Text.Trim();

                ReferenceService.SaveReference(currentReference);

                RefreshReferencesList();

                MessageBox.Show("Reference saved.");
            };

            btnDelete.Click += (s, e) =>
            {
                if (currentReference == null)
                {
                    MessageBox.Show("Select a reference to delete first.");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Delete this reference?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    ReferenceService.DeleteReference(currentReference);
                    ClearEditor();
                    RefreshReferencesList();
                }
            };

            lstReferences.SelectedIndexChanged += (s, e) =>
            {
                if (lstReferences.SelectedItem is ReferenceEntry selectedReference)
                {
                    currentReference = selectedReference;
                    txtSourceReference.Text = selectedReference.SourceReference;
                    txtTargetReference.Text = selectedReference.TargetReference;
                    txtNote.Text = selectedReference.Note;
                }
            };

            buttonPanel.Controls.Add(btnNew);
            buttonPanel.Controls.Add(btnSave);
            buttonPanel.Controls.Add(btnDelete);

            leftPanel.Controls.Add(lstReferences);
            leftPanel.Controls.Add(listTitle);

            editorPanel.Controls.Add(buttonPanel);
            editorPanel.Controls.Add(txtNote);
            editorPanel.Controls.Add(txtTargetReference);
            editorPanel.Controls.Add(txtSourceReference);

            mainLayout.Controls.Add(editorPanel);
            mainLayout.Controls.Add(leftPanel);

            panel.Controls.Add(mainLayout);
            panel.Controls.Add(storageInfo);
            panel.Controls.Add(title);

            RefreshReferencesList();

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
