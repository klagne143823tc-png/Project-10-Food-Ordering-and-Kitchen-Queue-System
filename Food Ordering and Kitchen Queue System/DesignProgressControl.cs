using System.Drawing;
using System.Windows.Forms;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    /// <summary>Compact reusable progress indicator for the current UI milestone.</summary>
    public sealed class DesignProgressControl : UserControl
    {
        private readonly Label caption;
        private readonly ProgressBar bar;

        public int Progress
        {
            get { return bar.Value; }
            set
            {
                int safeValue = value < bar.Minimum ? bar.Minimum : (value > bar.Maximum ? bar.Maximum : value);
                bar.Value = safeValue;
            }
        }

        public DesignProgressControl() : this(70) { }

        public DesignProgressControl(int progress)
        {
            Size = new Size(205, 42);
            BackColor = Color.Transparent;
            caption = new Label { AutoSize = true, Text = "Project progress", Location = new Point(0, 0), Font = new Font("Segoe UI", 8.5F), ForeColor = Color.FromArgb(96, 106, 102) };
            bar = new ProgressBar { Location = new Point(0, 22), Size = new Size(195, 12), Minimum = 0, Maximum = 100, Style = ProgressBarStyle.Continuous };
            Controls.Add(caption);
            Controls.Add(bar);
            Progress = progress;
        }
    }
}
