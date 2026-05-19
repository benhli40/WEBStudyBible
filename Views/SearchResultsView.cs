using System.Drawing;
using System.Windows.Forms;
using WEBStudyBible.Helpers;
using WEBStudyBible.Models;
using WEBStudyBible.Services;

namespace WEBStudyBible.Views
{
    public static class SearchResultsView
    {
        public static Panel Build(string query)
        {
            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.MainBack,
                Padding = new Padding(24)
            };

            Label title = new Label
            {
                Text = $"Search Results: {query}",
                Dock = DockStyle.Top,
                Height = 55,
                Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold),
                ForeColor = Theme.DarkText
            };

            Label subtitle = new Label
            {
                Text = "Searching saved notes, references, sections, word studies, topical studies, thematic studies, and curriculum lessons.",
                Dock = DockStyle.Top,
                Height = 34,
                Font = new Font("Segoe UI", 10.5F),
                ForeColor = Theme.MutedText
            };

            Panel mainLayout = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.MainBack
            };

            Panel leftPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 360,
                BackColor = Color.White,
                Padding = new Padding(8)
            };

            Label listTitle = new Label
            {
                Text = "Results",
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold),
                ForeColor = Theme.DarkText
            };

            ListBox lstResults = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F),
                BorderStyle = BorderStyle.FixedSingle
            };

            RichTextBox txtPreview = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 11F),
                BackColor = Color.White,
                ForeColor = Color.Black,
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true
            };

            var results = SearchService.SearchAll(query);

            foreach (SearchResultEntry result in results)
            {
                lstResults.Items.Add(result);
            }

            if (results.Count == 0)
            {
                txtPreview.Text =
                    "No saved study results found.\n\n" +
                    "This search currently checks your saved app data:\n" +
                    "- Notes\n" +
                    "- References\n" +
                    "- Chapter Sections\n" +
                    "- Word Studies\n" +
                    "- Topical Studies\n" +
                    "- Thematic Studies\n" +
                    "- Curriculum Lessons\n\n" +
                    "Actual Bible text search will be added after the WEB/USFM reader is connected.";
            }
            else
            {
                txtPreview.Text = $"Found {results.Count} result(s). Select one from the list.";
            }

            lstResults.SelectedIndexChanged += (s, e) =>
            {
                if (lstResults.SelectedItem is SearchResultEntry selected)
                {
                    txtPreview.Text =
                        $"{selected.ResultType}\n" +
                        $"{new string('-', selected.ResultType.Length)}\n\n" +
                        $"Title: {selected.Title}\n";

                    if (!string.IsNullOrWhiteSpace(selected.Reference))
                        txtPreview.Text += $"Reference: {selected.Reference}\n";

                    if (!string.IsNullOrWhiteSpace(selected.Preview))
                        txtPreview.Text += $"\n{selected.Preview}";
                }
            };

            leftPanel.Controls.Add(lstResults);
            leftPanel.Controls.Add(listTitle);

            mainLayout.Controls.Add(txtPreview);
            mainLayout.Controls.Add(leftPanel);

            panel.Controls.Add(mainLayout);
            panel.Controls.Add(subtitle);
            panel.Controls.Add(title);

            return panel;
        }
    }
}
