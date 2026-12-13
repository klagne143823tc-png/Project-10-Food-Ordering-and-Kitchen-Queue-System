namespace Food_Ordering_and_Kitchen_Queue_System
{
    partial class Sign
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label designerLabel8;
        private System.Windows.Forms.Label designerLabel9;
        private System.Windows.Forms.Label designerLabel12;
        private System.Windows.Forms.Label designerLabel13;
        private System.Windows.Forms.Panel roleAdminCard, roleKitchenCard;
        private System.Windows.Forms.RadioButton adminRole, kitchenRole;
        private System.Windows.Forms.TextBox usernameTextBox, passwordTextBox;
        private System.Windows.Forms.Button signInButton;
        private System.Windows.Forms.Label usernameLabel, passwordLabel, hintLabel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.roleAdminCard = new System.Windows.Forms.Panel();
            this.designerLabel8 = new System.Windows.Forms.Label();
            this.designerLabel9 = new System.Windows.Forms.Label();
            this.adminRole = new System.Windows.Forms.RadioButton();
            this.roleKitchenCard = new System.Windows.Forms.Panel();
            this.designerLabel12 = new System.Windows.Forms.Label();
            this.designerLabel13 = new System.Windows.Forms.Label();
            this.kitchenRole = new System.Windows.Forms.RadioButton();
            this.usernameTextBox = new System.Windows.Forms.TextBox();
            this.passwordTextBox = new System.Windows.Forms.TextBox();
            this.signInButton = new System.Windows.Forms.Button();
            this.usernameLabel = new System.Windows.Forms.Label();
            this.passwordLabel = new System.Windows.Forms.Label();
            this.hintLabel = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.brandPanel = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.restaurantLogoPictureBox = new System.Windows.Forms.PictureBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.roleAdminCard.SuspendLayout();
            this.roleKitchenCard.SuspendLayout();
            this.panel1.SuspendLayout();
            this.brandPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.restaurantLogoPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // roleAdminCard
            // 
            this.roleAdminCard.BackColor = System.Drawing.Color.White;
            this.roleAdminCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.roleAdminCard.Controls.Add(this.designerLabel8);
            this.roleAdminCard.Controls.Add(this.designerLabel9);
            this.roleAdminCard.Controls.Add(this.adminRole);
            this.roleAdminCard.Location = new System.Drawing.Point(25, 374);
            this.roleAdminCard.Name = "roleAdminCard";
            this.roleAdminCard.Size = new System.Drawing.Size(273, 62);
            this.roleAdminCard.TabIndex = 3;
            // 
            // designerLabel8
            // 
            this.designerLabel8.AutoSize = true;
            this.designerLabel8.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.designerLabel8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(106)))), ((int)(((byte)(102)))));
            this.designerLabel8.Location = new System.Drawing.Point(42, 36);
            this.designerLabel8.Name = "designerLabel8";
            this.designerLabel8.Size = new System.Drawing.Size(176, 20);
            this.designerLabel8.TabIndex = 0;
            this.designerLabel8.Text = "Full access and approvals";
            // 
            // designerLabel9
            // 
            this.designerLabel9.AutoSize = true;
            this.designerLabel9.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.designerLabel9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(39)))), ((int)(((byte)(36)))));
            this.designerLabel9.Location = new System.Drawing.Point(42, 12);
            this.designerLabel9.Name = "designerLabel9";
            this.designerLabel9.Size = new System.Drawing.Size(146, 23);
            this.designerLabel9.TabIndex = 1;
            this.designerLabel9.Text = "Admin / Manager";
            // 
            // adminRole
            // 
            this.adminRole.Location = new System.Drawing.Point(16, 18);
            this.adminRole.Name = "adminRole";
            this.adminRole.Size = new System.Drawing.Size(18, 18);
            this.adminRole.TabIndex = 2;
            this.adminRole.CheckedChanged += new System.EventHandler(this.adminRole_CheckedChanged);
            // 
            // roleKitchenCard
            // 
            this.roleKitchenCard.BackColor = System.Drawing.Color.White;
            this.roleKitchenCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.roleKitchenCard.Controls.Add(this.designerLabel12);
            this.roleKitchenCard.Controls.Add(this.designerLabel13);
            this.roleKitchenCard.Controls.Add(this.kitchenRole);
            this.roleKitchenCard.Location = new System.Drawing.Point(25, 526);
            this.roleKitchenCard.Name = "roleKitchenCard";
            this.roleKitchenCard.Size = new System.Drawing.Size(273, 62);
            this.roleKitchenCard.TabIndex = 5;
            // 
            // designerLabel12
            // 
            this.designerLabel12.AutoSize = true;
            this.designerLabel12.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.designerLabel12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(106)))), ((int)(((byte)(102)))));
            this.designerLabel12.Location = new System.Drawing.Point(42, 36);
            this.designerLabel12.Name = "designerLabel12";
            this.designerLabel12.Size = new System.Drawing.Size(135, 20);
            this.designerLabel12.TabIndex = 0;
            this.designerLabel12.Text = "Kitchen queue only";
            // 
            // designerLabel13
            // 
            this.designerLabel13.AutoSize = true;
            this.designerLabel13.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.designerLabel13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(39)))), ((int)(((byte)(36)))));
            this.designerLabel13.Location = new System.Drawing.Point(42, 12);
            this.designerLabel13.Name = "designerLabel13";
            this.designerLabel13.Size = new System.Drawing.Size(106, 23);
            this.designerLabel13.TabIndex = 1;
            this.designerLabel13.Text = "Kitchen staff";
            // 
            // kitchenRole
            // 
            this.kitchenRole.Location = new System.Drawing.Point(16, 18);
            this.kitchenRole.Name = "kitchenRole";
            this.kitchenRole.Size = new System.Drawing.Size(18, 18);
            this.kitchenRole.TabIndex = 2;
            // 
            // usernameTextBox
            // 
            this.usernameTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.usernameTextBox.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.usernameTextBox.Location = new System.Drawing.Point(395, 336);
            this.usernameTextBox.Name = "usernameTextBox";
            this.usernameTextBox.Size = new System.Drawing.Size(420, 34);
            this.usernameTextBox.TabIndex = 7;
            // 
            // passwordTextBox
            // 
            this.passwordTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.passwordTextBox.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.passwordTextBox.Location = new System.Drawing.Point(395, 416);
            this.passwordTextBox.Name = "passwordTextBox";
            this.passwordTextBox.Size = new System.Drawing.Size(420, 34);
            this.passwordTextBox.TabIndex = 9;
            this.passwordTextBox.UseSystemPasswordChar = true;
            // 
            // signInButton
            // 
            this.signInButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(63)))), ((int)(((byte)(35)))));
            this.signInButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.signInButton.FlatAppearance.BorderSize = 0;
            this.signInButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.signInButton.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.signInButton.ForeColor = System.Drawing.Color.White;
            this.signInButton.Location = new System.Drawing.Point(25, 603);
            this.signInButton.Name = "signInButton";
            this.signInButton.Size = new System.Drawing.Size(273, 54);
            this.signInButton.TabIndex = 10;
            this.signInButton.Text = "Sign in";
            this.signInButton.UseVisualStyleBackColor = false;
            this.signInButton.Click += new System.EventHandler(this.ContinueToPreview_Click);
            // 
            // usernameLabel
            // 
            this.usernameLabel.AutoSize = true;
            this.usernameLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.usernameLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(39)))), ((int)(((byte)(36)))));
            this.usernameLabel.Location = new System.Drawing.Point(391, 313);
            this.usernameLabel.Name = "usernameLabel";
            this.usernameLabel.Size = new System.Drawing.Size(80, 20);
            this.usernameLabel.TabIndex = 6;
            this.usernameLabel.Text = "Username";
            // 
            // passwordLabel
            // 
            this.passwordLabel.AutoSize = true;
            this.passwordLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.passwordLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(39)))), ((int)(((byte)(36)))));
            this.passwordLabel.Location = new System.Drawing.Point(391, 393);
            this.passwordLabel.Name = "passwordLabel";
            this.passwordLabel.Size = new System.Drawing.Size(80, 20);
            this.passwordLabel.TabIndex = 8;
            this.passwordLabel.Text = "Password ";
            // 
            // hintLabel
            // 
            this.hintLabel.AutoSize = true;
            this.hintLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.hintLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(106)))), ((int)(((byte)(102)))));
            this.hintLabel.Location = new System.Drawing.Point(391, 594);
            this.hintLabel.Name = "hintLabel";
            this.hintLabel.Size = new System.Drawing.Size(411, 20);
            this.hintLabel.TabIndex = 11;
            this.hintLabel.Text = "Press Enter to sign in. Preview uses sample restaurant activity.";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.radioButton1);
            this.panel1.Location = new System.Drawing.Point(25, 449);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(273, 62);
            this.panel1.TabIndex = 12;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(106)))), ((int)(((byte)(102)))));
            this.label1.Location = new System.Drawing.Point(42, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(177, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Orders, payment, receipts";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(39)))), ((int)(((byte)(36)))));
            this.label2.Location = new System.Drawing.Point(42, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 23);
            this.label2.TabIndex = 1;
            this.label2.Text = "Cashier";
            // 
            // radioButton1
            // 
            this.radioButton1.Location = new System.Drawing.Point(16, 18);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(18, 18);
            this.radioButton1.TabIndex = 2;
            // 
            // brandPanel
            // 
            this.brandPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(63)))), ((int)(((byte)(35)))));
            this.brandPanel.Controls.Add(this.label4);
            this.brandPanel.Controls.Add(this.panel1);
            this.brandPanel.Controls.Add(this.roleAdminCard);
            this.brandPanel.Controls.Add(this.restaurantLogoPictureBox);
            this.brandPanel.Controls.Add(this.roleKitchenCard);
            this.brandPanel.Controls.Add(this.signInButton);
            this.brandPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.brandPanel.Location = new System.Drawing.Point(0, 0);
            this.brandPanel.Name = "brandPanel";
            this.brandPanel.Size = new System.Drawing.Size(341, 712);
            this.brandPanel.TabIndex = 14;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Arial Rounded MT Bold", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.label4.Location = new System.Drawing.Point(10, 275);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(321, 42);
            this.label4.TabIndex = 17;
            this.label4.Text = "IT GETS BETTER INSIDE!";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // restaurantLogoPictureBox
            // 
            this.restaurantLogoPictureBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(63)))), ((int)(((byte)(35)))));
            this.restaurantLogoPictureBox.Location = new System.Drawing.Point(25, 12);
            this.restaurantLogoPictureBox.Name = "restaurantLogoPictureBox";
            this.restaurantLogoPictureBox.Size = new System.Drawing.Size(262, 253);
            this.restaurantLogoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.restaurantLogoPictureBox.TabIndex = 16;
            this.restaurantLogoPictureBox.TabStop = false;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Blue;
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(395, 468);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(420, 54);
            this.button1.TabIndex = 15;
            this.button1.Text = "Log in";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(374, 251);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(461, 62);
            this.label3.TabIndex = 16;
            this.label3.Text = "Food Ordering and Kitchen Queue System\r\n\r\n";
            // 
            // Sign
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(847, 712);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.brandPanel);
            this.Controls.Add(this.usernameLabel);
            this.Controls.Add(this.usernameTextBox);
            this.Controls.Add(this.passwordLabel);
            this.Controls.Add(this.passwordTextBox);
            this.Controls.Add(this.hintLabel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Sign";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Food Ordering and Kitchen Queue | Sign in";
            this.Load += new System.EventHandler(this.Sign_Load);
            this.roleAdminCard.ResumeLayout(false);
            this.roleAdminCard.PerformLayout();
            this.roleKitchenCard.ResumeLayout(false);
            this.roleKitchenCard.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.brandPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.restaurantLogoPictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.Panel brandPanel;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.PictureBox restaurantLogoPictureBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
    }
}
