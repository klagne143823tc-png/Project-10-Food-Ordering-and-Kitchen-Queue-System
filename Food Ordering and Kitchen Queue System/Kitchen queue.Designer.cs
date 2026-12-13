namespace Food_Ordering_and_Kitchen_Queue_System
{
    partial class Kitchen_queue
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private KitchenQueueDesignerPreview kitchenQueueDesignerPreview;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.kitchenQueueDesignerPreview = new KitchenQueueDesignerPreview();
            this.SuspendLayout();
            this.kitchenQueueDesignerPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kitchenQueueDesignerPreview.Location = new System.Drawing.Point(0, 0);
            this.kitchenQueueDesignerPreview.Name = "kitchenQueueDesignerPreview";
            this.kitchenQueueDesignerPreview.Size = new System.Drawing.Size(1440, 900);
            this.kitchenQueueDesignerPreview.TabIndex = 0;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(250, 248, 245);
            this.ClientSize = new System.Drawing.Size(1440, 900);
            this.Controls.Add(this.kitchenQueueDesignerPreview);
            this.MinimumSize = new System.Drawing.Size(1180, 760);
            this.Name = "Kitchen_queue";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Food Ordering and Kitchen Queue | Kitchen queue";
            this.ResumeLayout(false);
        }

        #endregion
    }
}
