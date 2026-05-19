using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using WEBStudyBible.Helpers;
using WEBStudyBible.Services;

namespace WEBStudyBible.Views
{
    public static class SmartAssistantView
    {
        public static Panel Build(string prefilledReference = "")
        {
            var settings = SettingsService.GetSettings();

            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.MainBack,
                Padding = new Padding(24)
            };

            Label title = new Label
            {
                Text = settings.AssistantName,
                Dock = DockStyle.Top,
                Height = 55,
                Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold),
                ForeColor = Theme.DarkText
            };

            Label subtitle = new Label
            {
                Text = "Smart Bible Study Assistant — grounded in your Scripture text and saved study data.",
                Dock = DockStyle.Top,
                Height = 34,
                Font = new Font("Segoe UI", 10.5F),
                ForeColor = Theme.MutedText
            };

            Panel topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 92,
                BackColor = Theme.MainBack
            };

            Label lblReference = CreateLabel("Reference:");
            lblReference.SetBounds(0, 5, 90, 28);

            TextBox txtReference = new TextBox
            {
                Text = prefilledReference,
                Font = new Font("Segoe UI", 10.5F),
                Width = 220
            };
            txtReference.SetBounds(95, 5, 220, 30);

            Button btnLoadContext = CreateButton("Load Context");
            btnLoadContext.SetBounds(325, 4, 120, 32);

            Button btnSummarize = CreateButton("Summarize");
            btnSummarize.SetBounds(455, 4, 100, 32);

            Button btnQuestions = CreateButton("Questions");
            btnQuestions.SetBounds(565, 4, 100, 32);

            Button btnLesson = CreateButton("Lesson");
            btnLesson.SetBounds(675, 4, 90, 32);

            TextBox txtPrompt = new TextBox
            {
                Font = new Font("Segoe UI", 10.5F),
                PlaceholderText = "Ask something like: summarize this chapter, build a lesson outline, what themes are here?",
                Width = 555
            };
            txtPrompt.SetBounds(95, 48, 555, 30);

            Button btnAsk = CreateButton("Ask");
            btnAsk.SetBounds(660, 47, 105, 32);

            RichTextBox txtResponse = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 11F),
                BackColor = Color.White,
                ForeColor = Color.Black,
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true
            };

            async Task RunAssistantAsync(string prompt)
            {
                string reference = txtReference.Text.Trim();

                txtResponse.Text = "Thinking...";

                string response = await SmartAssistantService.GetResponseAsync(prompt, reference);

                if (settings.ShowAssistantDisclaimer)
                {
                    response +=
                        "\n\n---\n" +
                        "Study note: Review all assistant output against Scripture and sound interpretation.";
                }

                txtResponse.Text = response;
            }

            btnLoadContext.Click += (s, e) => RunAssistantAsync("");
            btnSummarize.Click += (s, e) => RunAssistantAsync("summarize this chapter");
            btnQuestions.Click += (s, e) => RunAssistantAsync("create discussion questions");
            btnLesson.Click += (s, e) => RunAssistantAsync("build a lesson outline");

            btnAsk.Click += (s, e) =>
            {
                RunAssistantAsync(txtPrompt.Text.Trim());
            };

            txtPrompt.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    await RunAssistantAsync(txtPrompt.Text.Trim());
                }
            };

            if (!settings.EnableSmartAssistant)
            {
                txtResponse.Text =
                    "Smart Assistant is currently disabled.\n\n" +
                    "Go to Settings > Smart Assistant and enable Smart Assistant features.";
            }
            else if (!string.IsNullOrWhiteSpace(prefilledReference))
            {
                _ = RunAssistantAsync("");
            }

            topPanel.Controls.Add(lblReference);
            topPanel.Controls.Add(txtReference);
            topPanel.Controls.Add(btnLoadContext);
            topPanel.Controls.Add(btnSummarize);
            topPanel.Controls.Add(btnQuestions);
            topPanel.Controls.Add(btnLesson);
            topPanel.Controls.Add(txtPrompt);
            topPanel.Controls.Add(btnAsk);

            panel.Controls.Add(txtResponse);
            panel.Controls.Add(topPanel);
            panel.Controls.Add(subtitle);
            panel.Controls.Add(title);

            return panel;
        }

        private static Label CreateLabel(string text)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                ForeColor = Theme.DarkText,
                TextAlign = ContentAlignment.MiddleLeft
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

            button.MouseEnter += (s, e) => button.BackColor = Theme.DarkSideHover;
            button.MouseLeave += (s, e) => button.BackColor = Theme.DarkSide;

            return button;
        }
    }
}