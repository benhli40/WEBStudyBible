using System.Drawing;
using System.Windows.Forms;
using WEBStudyBible.Helpers;

namespace WEBStudyBible.Views
{
    public static class SimplePageView
    {
        public static Panel Build(string titleText, string bodyText)
        {
            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.MainBack,
                Padding = new Padding(24)
            };

            Label title = new Label
            {
                Text = titleText,
                Dock = DockStyle.Top,
                Height = 58,
                Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold),
                ForeColor = Theme.DarkText
            };

            Label body = new Label
            {
                Text = bodyText,
                Dock = DockStyle.Top,
                Height = 120,
                Font = new Font("Segoe UI", 12F),
                ForeColor = Theme.MutedText
            };

            panel.Controls.Add(body);
            panel.Controls.Add(title);

            return panel;
        }
    }
}
