namespace Food_Ordering_and_Kitchen_Queue_System
{
    partial class New_Order
    {
        private System.ComponentModel.IContainer components = null;
        private NewOrderDesignerPreview newOrderDesignerPreview;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.newOrderDesignerPreview = new Food_Ordering_and_Kitchen_Queue_System.NewOrderDesignerPreview();
            this.SuspendLayout();
            // 
            // newOrderDesignerPreview
            // 
            this.newOrderDesignerPreview.BackColor = System.Drawing.Color.White;
            this.newOrderDesignerPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.newOrderDesignerPreview.Location = new System.Drawing.Point(0, 0);
            this.newOrderDesignerPreview.Name = "newOrderDesignerPreview";
            this.newOrderDesignerPreview.Size = new System.Drawing.Size(1440, 900);
            this.newOrderDesignerPreview.TabIndex = 0;
            // 
            // New_Order
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(1440, 900);
            this.Controls.Add(this.newOrderDesignerPreview);
            this.MinimumSize = new System.Drawing.Size(1180, 760);
            this.Name = "New_Order";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Food Ordering and Kitchen Queue | New order";
            this.ResumeLayout(false);

        }

        #endregion
    }
}
