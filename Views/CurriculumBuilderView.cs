using System.Drawing;
using System.Windows.Forms;
using WEBStudyBible.Helpers;
using WEBStudyBible.Models;
using WEBStudyBible.Services;

namespace WEBStudyBible.Views
{
    public static class CurriculumBuilderView
    {
        public static Panel Build(string prefilledReference = "")
        {
            CurriculumLesson? currentLesson = null;

            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.MainBack,
                Padding = new Padding(24)
            };

            Label title = new Label
            {
                Text = "Curriculum Builder",
                Dock = DockStyle.Top,
                Height = 55,
                Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold),
                ForeColor = Theme.DarkText
            };

            Label storageInfo = new Label
            {
                Text = $"Saved to: {CurriculumService.GetStoragePath()}",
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
                Text = "Saved Lessons",
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold),
                ForeColor = Theme.DarkText
            };

            ListBox lstLessons = new ListBox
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

            TextBox txtLessonTitle = new TextBox
            {
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI", 10.5F),
                PlaceholderText = "Lesson title..."
            };

            TextBox txtReference = new TextBox
            {
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI", 10.5F),
                PlaceholderText = "Main Scripture reference, example: Genesis 1",
                Text = prefilledReference
            };

            TextBox txtAudience = new TextBox
            {
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI", 10.5F),
                PlaceholderText = "Audience, example: Adult Bible Study, Youth Group, New Believers"
            };

            Panel buttonPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 48,
                BackColor = Theme.MainBack
            };

            Button btnNew = CreateButton("New");
            Button btnBuild = CreateWideButton("Build From Study Data");
            Button btnSave = CreateButton("Save");
            Button btnDelete = CreateButton("Delete");

            btnNew.Left = 0;
            btnBuild.Left = 95;
            btnSave.Left = 275;
            btnDelete.Left = 370;

            RichTextBox txtLessonBody = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 11F),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                ForeColor = Color.Black
            };

            void RefreshLessonsList()
            {
                lstLessons.Items.Clear();

                foreach (CurriculumLesson lesson in CurriculumService.GetAllLessons())
                {
                    lstLessons.Items.Add(lesson);
                }
            }

            void ClearEditor()
            {
                currentLesson = null;
                txtLessonTitle.Clear();
                txtReference.Text = prefilledReference;
                txtAudience.Clear();
                txtLessonBody.Clear();
                txtLessonTitle.Focus();
            }

            btnNew.Click += (s, e) =>
            {
                ClearEditor();
            };

            btnBuild.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtReference.Text))
                {
                    MessageBox.Show("Enter a main Scripture reference first.");
                    txtReference.Focus();
                    return;
                }

                string builtLesson = CurriculumService.BuildLessonFromStudyData(
                    txtLessonTitle.Text.Trim(),
                    txtReference.Text.Trim(),
                    txtAudience.Text.Trim()
                );

                txtLessonBody.Text = builtLesson;

                if (string.IsNullOrWhiteSpace(txtLessonTitle.Text))
                {
                    txtLessonTitle.Text = $"Lesson on {txtReference.Text.Trim()}";
                }
            };

            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtLessonTitle.Text) &&
                    string.IsNullOrWhiteSpace(txtLessonBody.Text))
                {
                    MessageBox.Show("Create a title or lesson body before saving.");
                    return;
                }

                if (currentLesson == null)
                {
                    currentLesson = new CurriculumLesson();
                }

                currentLesson.Title = string.IsNullOrWhiteSpace(txtLessonTitle.Text)
                    ? "Untitled Lesson"
                    : txtLessonTitle.Text.Trim();

                currentLesson.MainReference = txtReference.Text.Trim();
                currentLesson.Audience = txtAudience.Text.Trim();

                currentLesson.LessonBody = txtLessonBody.Text;

                CurriculumService.SaveLesson(currentLesson);

                RefreshLessonsList();

                MessageBox.Show("Curriculum lesson saved.");
            };

            btnDelete.Click += (s, e) =>
            {
                if (currentLesson == null)
                {
                    MessageBox.Show("Select a lesson to delete first.");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Delete this curriculum lesson?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    CurriculumService.DeleteLesson(currentLesson);
                    ClearEditor();
                    RefreshLessonsList();
                }
            };

            lstLessons.SelectedIndexChanged += (s, e) =>
            {
                if (lstLessons.SelectedItem is CurriculumLesson selectedLesson)
                {
                    currentLesson = selectedLesson;
                    txtLessonTitle.Text = selectedLesson.Title;
                    txtReference.Text = selectedLesson.MainReference;
                    txtAudience.Text = selectedLesson.Audience;
                    txtLessonBody.Text = selectedLesson.LessonBody;
                }
            };

            buttonPanel.Controls.Add(btnNew);
            buttonPanel.Controls.Add(btnBuild);
            buttonPanel.Controls.Add(btnSave);
            buttonPanel.Controls.Add(btnDelete);

            leftPanel.Controls.Add(lstLessons);
            leftPanel.Controls.Add(listTitle);

            editorPanel.Controls.Add(txtLessonBody);
            editorPanel.Controls.Add(buttonPanel);
            editorPanel.Controls.Add(txtAudience);
            editorPanel.Controls.Add(txtReference);
            editorPanel.Controls.Add(txtLessonTitle);

            mainLayout.Controls.Add(editorPanel);
            mainLayout.Controls.Add(leftPanel);

            panel.Controls.Add(mainLayout);
            panel.Controls.Add(storageInfo);
            panel.Controls.Add(title);

            RefreshLessonsList();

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

        private static Button CreateWideButton(string text)
        {
            Button button = CreateButton(text);
            button.Width = 170;
            return button;
        }
    }
}
