namespace Food_Ordering_and_Kitchen_Queue_System
{
    partial class Reports
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label titleLabel, subtitleLabel;
        private System.Windows.Forms.Button exportButton, printButton, todayButton, weekButton, monthButton;
        private System.Windows.Forms.Panel filterPanel, totalSalesCard, ordersCard, discountsCard, vatCard, salesCard, orderTypeCard, activityCard;
        private System.Windows.Forms.Label fromLabel, toLabel, orderTypeLabel;
        private System.Windows.Forms.DateTimePicker fromDatePicker, toDatePicker;
        private System.Windows.Forms.ComboBox orderTypeComboBox;
        private System.Windows.Forms.Label totalSalesCaption, totalSalesValue, ordersCaption, ordersValue, discountsCaption, discountsValue, vatCaption, vatValue;
        private System.Windows.Forms.Label salesTitle, orderTypeTitle, activityTitle;
        private System.Windows.Forms.DataGridView salesGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn dateColumn, ordersColumn, subtotalColumn, discountsColumn, vatColumn, totalColumn;
        private System.Windows.Forms.Label dineInLabel, dineInValue, takeoutLabel, takeoutValue, pickupLabel, pickupValue;
        private System.Windows.Forms.Panel dineInTrack, dineInFill, takeoutTrack, takeoutFill, pickupTrack, pickupFill;
        private System.Windows.Forms.Label activityEntry1, activityEntry2, activityEntry3;
        private System.Windows.Forms.Panel activityRule1, activityRule2;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.titleLabel = new System.Windows.Forms.Label();
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.exportButton = new System.Windows.Forms.Button();
            this.printButton = new System.Windows.Forms.Button();
            this.filterPanel = new System.Windows.Forms.Panel();
            this.fromLabel = new System.Windows.Forms.Label();
            this.toLabel = new System.Windows.Forms.Label();
            this.orderTypeLabel = new System.Windows.Forms.Label();
            this.fromDatePicker = new System.Windows.Forms.DateTimePicker();
            this.toDatePicker = new System.Windows.Forms.DateTimePicker();
            this.orderTypeComboBox = new System.Windows.Forms.ComboBox();
            this.todayButton = new System.Windows.Forms.Button();
            this.weekButton = new System.Windows.Forms.Button();
            this.monthButton = new System.Windows.Forms.Button();
            this.totalSalesCard = new System.Windows.Forms.Panel();
            this.ordersCard = new System.Windows.Forms.Panel();
            this.discountsCard = new System.Windows.Forms.Panel();
            this.vatCard = new System.Windows.Forms.Panel();
            this.totalSalesCaption = new System.Windows.Forms.Label();
            this.totalSalesValue = new System.Windows.Forms.Label();
            this.ordersCaption = new System.Windows.Forms.Label();
            this.ordersValue = new System.Windows.Forms.Label();
            this.discountsCaption = new System.Windows.Forms.Label();
            this.discountsValue = new System.Windows.Forms.Label();
            this.vatCaption = new System.Windows.Forms.Label();
            this.vatValue = new System.Windows.Forms.Label();
            this.salesCard = new System.Windows.Forms.Panel();
            this.salesTitle = new System.Windows.Forms.Label();
            this.salesGrid = new System.Windows.Forms.DataGridView();
            this.dateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ordersColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.subtotalColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.discountsColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.vatColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.orderTypeCard = new System.Windows.Forms.Panel();
            this.orderTypeTitle = new System.Windows.Forms.Label();
            this.dineInLabel = new System.Windows.Forms.Label();
            this.dineInValue = new System.Windows.Forms.Label();
            this.dineInTrack = new System.Windows.Forms.Panel();
            this.dineInFill = new System.Windows.Forms.Panel();
            this.takeoutLabel = new System.Windows.Forms.Label();
            this.takeoutValue = new System.Windows.Forms.Label();
            this.takeoutTrack = new System.Windows.Forms.Panel();
            this.takeoutFill = new System.Windows.Forms.Panel();
            this.pickupLabel = new System.Windows.Forms.Label();
            this.pickupValue = new System.Windows.Forms.Label();
            this.pickupTrack = new System.Windows.Forms.Panel();
            this.pickupFill = new System.Windows.Forms.Panel();
            this.activityCard = new System.Windows.Forms.Panel();
            this.activityTitle = new System.Windows.Forms.Label();
            this.activityEntry1 = new System.Windows.Forms.Label();
            this.activityRule1 = new System.Windows.Forms.Panel();
            this.activityEntry2 = new System.Windows.Forms.Label();
            this.activityRule2 = new System.Windows.Forms.Panel();
            this.activityEntry3 = new System.Windows.Forms.Label();
            this.filterPanel.SuspendLayout();
            this.totalSalesCard.SuspendLayout();
            this.ordersCard.SuspendLayout();
            this.discountsCard.SuspendLayout();
            this.vatCard.SuspendLayout();
            this.salesCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.salesGrid)).BeginInit();
            this.orderTypeCard.SuspendLayout();
            this.dineInTrack.SuspendLayout();
            this.takeoutTrack.SuspendLayout();
            this.pickupTrack.SuspendLayout();
            this.activityCard.SuspendLayout();
            this.SuspendLayout();
            //
            // titleLabel
            //
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 28F);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(26, 31, 29);
            this.titleLabel.Location = new System.Drawing.Point(28, 18);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(600, 52);
            this.titleLabel.Text = "Reports";
            //
            // subtitleLabel
            //
            this.subtitleLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(96, 106, 102);
            this.subtitleLabel.Location = new System.Drawing.Point(30, 72);
            this.subtitleLabel.Name = "subtitleLabel";
            this.subtitleLabel.Size = new System.Drawing.Size(700, 26);
            this.subtitleLabel.Text = "Sample data · 23 to 29 November 2026 · all order types";
            //
            // exportButton
            //
            this.exportButton.BackColor = System.Drawing.Color.White;
            this.exportButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.exportButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(242, 76, 19);
            this.exportButton.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.exportButton.ForeColor = System.Drawing.Color.FromArgb(209, 57, 14);
            this.exportButton.Location = new System.Drawing.Point(1090, 28);
            this.exportButton.Name = "exportButton";
            this.exportButton.Size = new System.Drawing.Size(140, 42);
            this.exportButton.Text = "Export CSV";
            //
            // printButton
            //
            this.printButton.BackColor = System.Drawing.Color.FromArgb(242, 76, 19);
            this.printButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.printButton.FlatAppearance.BorderSize = 0;
            this.printButton.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.printButton.ForeColor = System.Drawing.Color.White;
            this.printButton.Location = new System.Drawing.Point(1242, 28);
            this.printButton.Name = "printButton";
            this.printButton.Size = new System.Drawing.Size(170, 42);
            this.printButton.Text = "Print report";
            //
            // filterPanel
            //
            this.filterPanel.BackColor = System.Drawing.Color.White;
            this.filterPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.filterPanel.Controls.Add(this.fromLabel);
            this.filterPanel.Controls.Add(this.toLabel);
            this.filterPanel.Controls.Add(this.orderTypeLabel);
            this.filterPanel.Controls.Add(this.fromDatePicker);
            this.filterPanel.Controls.Add(this.toDatePicker);
            this.filterPanel.Controls.Add(this.orderTypeComboBox);
            this.filterPanel.Controls.Add(this.todayButton);
            this.filterPanel.Controls.Add(this.weekButton);
            this.filterPanel.Controls.Add(this.monthButton);
            this.filterPanel.Location = new System.Drawing.Point(28, 112);
            this.filterPanel.Name = "filterPanel";
            this.filterPanel.Size = new System.Drawing.Size(1384, 98);
            //
            // filter labels and inputs
            //
            this.fromLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.fromLabel.Location = new System.Drawing.Point(20, 8);
            this.fromLabel.Size = new System.Drawing.Size(80, 22);
            this.fromLabel.Text = "From";
            this.toLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.toLabel.Location = new System.Drawing.Point(218, 8);
            this.toLabel.Size = new System.Drawing.Size(80, 22);
            this.toLabel.Text = "To";
            this.orderTypeLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.orderTypeLabel.Location = new System.Drawing.Point(416, 8);
            this.orderTypeLabel.Size = new System.Drawing.Size(110, 22);
            this.orderTypeLabel.Text = "Order type";
            this.fromDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.fromDatePicker.Location = new System.Drawing.Point(20, 34);
            this.fromDatePicker.Name = "fromDatePicker";
            this.fromDatePicker.Size = new System.Drawing.Size(178, 27);
            this.toDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.toDatePicker.Location = new System.Drawing.Point(218, 34);
            this.toDatePicker.Name = "toDatePicker";
            this.toDatePicker.Size = new System.Drawing.Size(178, 27);
            this.orderTypeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.orderTypeComboBox.Items.AddRange(new object[] { "All order types", "Dine-in", "Takeout", "Pickup" });
            this.orderTypeComboBox.Location = new System.Drawing.Point(416, 34);
            this.orderTypeComboBox.Name = "orderTypeComboBox";
            this.orderTypeComboBox.Size = new System.Drawing.Size(210, 28);
            this.orderTypeComboBox.SelectedIndex = 0;
            //
            // range buttons
            //
            this.todayButton.BackColor = System.Drawing.Color.White;
            this.todayButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.todayButton.ForeColor = System.Drawing.Color.FromArgb(209, 57, 14);
            this.todayButton.Location = new System.Drawing.Point(656, 30);
            this.todayButton.Size = new System.Drawing.Size(94, 38);
            this.todayButton.Text = "Today";
            this.weekButton.BackColor = System.Drawing.Color.FromArgb(242, 76, 19);
            this.weekButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.weekButton.ForeColor = System.Drawing.Color.White;
            this.weekButton.Location = new System.Drawing.Point(758, 30);
            this.weekButton.Size = new System.Drawing.Size(132, 38);
            this.weekButton.Text = "Last 7 days";
            this.monthButton.BackColor = System.Drawing.Color.White;
            this.monthButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.monthButton.ForeColor = System.Drawing.Color.FromArgb(209, 57, 14);
            this.monthButton.Location = new System.Drawing.Point(898, 30);
            this.monthButton.Size = new System.Drawing.Size(142, 38);
            this.monthButton.Text = "This month";
            //
            // metric cards
            //
            this.totalSalesCard.BackColor = System.Drawing.Color.White;
            this.totalSalesCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.totalSalesCard.Controls.Add(this.totalSalesCaption);
            this.totalSalesCard.Controls.Add(this.totalSalesValue);
            this.totalSalesCard.Location = new System.Drawing.Point(28, 228);
            this.totalSalesCard.Name = "totalSalesCard";
            this.totalSalesCard.Size = new System.Drawing.Size(328, 120);
            this.ordersCard.BackColor = System.Drawing.Color.White;
            this.ordersCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ordersCard.Controls.Add(this.ordersCaption);
            this.ordersCard.Controls.Add(this.ordersValue);
            this.ordersCard.Location = new System.Drawing.Point(378, 228);
            this.ordersCard.Name = "ordersCard";
            this.ordersCard.Size = new System.Drawing.Size(328, 120);
            this.discountsCard.BackColor = System.Drawing.Color.White;
            this.discountsCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.discountsCard.Controls.Add(this.discountsCaption);
            this.discountsCard.Controls.Add(this.discountsValue);
            this.discountsCard.Location = new System.Drawing.Point(728, 228);
            this.discountsCard.Name = "discountsCard";
            this.discountsCard.Size = new System.Drawing.Size(328, 120);
            this.vatCard.BackColor = System.Drawing.Color.White;
            this.vatCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.vatCard.Controls.Add(this.vatCaption);
            this.vatCard.Controls.Add(this.vatValue);
            this.vatCard.Location = new System.Drawing.Point(1078, 228);
            this.vatCard.Name = "vatCard";
            this.vatCard.Size = new System.Drawing.Size(334, 120);
            this.totalSalesCaption.Location = new System.Drawing.Point(18, 15);
            this.totalSalesCaption.Size = new System.Drawing.Size(285, 25);
            this.totalSalesCaption.ForeColor = System.Drawing.Color.FromArgb(96, 106, 102);
            this.totalSalesCaption.Text = "Total sales";
            this.totalSalesValue.Font = new System.Drawing.Font("Segoe UI Semibold", 22F);
            this.totalSalesValue.Location = new System.Drawing.Point(18, 48);
            this.totalSalesValue.Size = new System.Drawing.Size(292, 46);
            this.totalSalesValue.Text = "₱130,991.84";
            this.ordersCaption.Location = new System.Drawing.Point(18, 15);
            this.ordersCaption.Size = new System.Drawing.Size(285, 25);
            this.ordersCaption.ForeColor = System.Drawing.Color.FromArgb(96, 106, 102);
            this.ordersCaption.Text = "Orders";
            this.ordersValue.Font = new System.Drawing.Font("Segoe UI Semibold", 22F);
            this.ordersValue.Location = new System.Drawing.Point(18, 48);
            this.ordersValue.Size = new System.Drawing.Size(292, 46);
            this.ordersValue.Text = "351";
            this.discountsCaption.Location = new System.Drawing.Point(18, 15);
            this.discountsCaption.Size = new System.Drawing.Size(285, 25);
            this.discountsCaption.ForeColor = System.Drawing.Color.FromArgb(96, 106, 102);
            this.discountsCaption.Text = "Discounts given";
            this.discountsValue.Font = new System.Drawing.Font("Segoe UI Semibold", 22F);
            this.discountsValue.Location = new System.Drawing.Point(18, 48);
            this.discountsValue.Size = new System.Drawing.Size(292, 46);
            this.discountsValue.Text = "₱5,923.00";
            this.vatCaption.Location = new System.Drawing.Point(18, 15);
            this.vatCaption.Size = new System.Drawing.Size(285, 25);
            this.vatCaption.ForeColor = System.Drawing.Color.FromArgb(96, 106, 102);
            this.vatCaption.Text = "VAT collected";
            this.vatValue.Font = new System.Drawing.Font("Segoe UI Semibold", 22F);
            this.vatValue.Location = new System.Drawing.Point(18, 48);
            this.vatValue.Size = new System.Drawing.Size(300, 46);
            this.vatValue.Text = "₱14,034.84";
            //
            // sales by day card
            //
            this.salesCard.BackColor = System.Drawing.Color.White;
            this.salesCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.salesCard.Controls.Add(this.salesTitle);
            this.salesCard.Controls.Add(this.salesGrid);
            this.salesCard.Location = new System.Drawing.Point(28, 366);
            this.salesCard.Name = "salesCard";
            this.salesCard.Size = new System.Drawing.Size(864, 490);
            this.salesTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 17F);
            this.salesTitle.Location = new System.Drawing.Point(22, 17);
            this.salesTitle.Size = new System.Drawing.Size(300, 34);
            this.salesTitle.Text = "Sales by day";
            this.salesGrid.AllowUserToAddRows = false;
            this.salesGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.salesGrid.BackgroundColor = System.Drawing.Color.White;
            this.salesGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.salesGrid.ColumnHeadersHeight = 34;
            this.salesGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.dateColumn, this.ordersColumn, this.subtotalColumn, this.discountsColumn, this.vatColumn, this.totalColumn });
            this.salesGrid.EnableHeadersVisualStyles = false;
            this.salesGrid.Location = new System.Drawing.Point(18, 62);
            this.salesGrid.Name = "salesGrid";
            this.salesGrid.ReadOnly = true;
            this.salesGrid.RowHeadersVisible = false;
            this.salesGrid.Size = new System.Drawing.Size(828, 410);
            this.dateColumn.HeaderText = "DATE";
            this.dateColumn.Name = "dateColumn";
            this.dateColumn.ReadOnly = true;
            this.ordersColumn.HeaderText = "ORDERS";
            this.ordersColumn.Name = "ordersColumn";
            this.ordersColumn.ReadOnly = true;
            this.subtotalColumn.HeaderText = "SUBTOTAL";
            this.subtotalColumn.Name = "subtotalColumn";
            this.subtotalColumn.ReadOnly = true;
            this.discountsColumn.HeaderText = "DISCOUNTS";
            this.discountsColumn.Name = "discountsColumn";
            this.discountsColumn.ReadOnly = true;
            this.vatColumn.HeaderText = "VAT 12%";
            this.vatColumn.Name = "vatColumn";
            this.vatColumn.ReadOnly = true;
            this.totalColumn.HeaderText = "TOTAL";
            this.totalColumn.Name = "totalColumn";
            this.totalColumn.ReadOnly = true;
            this.salesGrid.Rows.Add("Mon 23 Nov", "41", "14,200.00", "710.00", "1,618.80", "15,108.80");
            this.salesGrid.Rows.Add("Tue 24 Nov", "38", "12,950.00", "520.00", "1,491.60", "13,921.60");
            this.salesGrid.Rows.Add("Wed 25 Nov", "44", "15,300.00", "840.00", "1,735.20", "16,195.20");
            this.salesGrid.Rows.Add("Thu 26 Nov", "47", "16,480.00", "650.00", "1,899.60", "17,729.60");
            this.salesGrid.Rows.Add("Fri 27 Nov", "61", "21,700.00", "1,100.00", "2,472.00", "23,072.00");
            this.salesGrid.Rows.Add("Sat 28 Nov", "68", "24,950.00", "1,250.00", "2,844.00", "26,544.00");
            this.salesGrid.Rows.Add("Sun 29 Nov", "52", "17,300.00", "853.00", "1,973.64", "18,420.64");
            this.salesGrid.Rows.Add("Total", "351", "122,880.00", "5,923.00", "14,034.84", "130,991.84");
            //
            // order type card and bars
            //
            this.orderTypeCard.BackColor = System.Drawing.Color.White;
            this.orderTypeCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.orderTypeCard.Controls.Add(this.orderTypeTitle);
            this.orderTypeCard.Controls.Add(this.dineInLabel);
            this.orderTypeCard.Controls.Add(this.dineInValue);
            this.orderTypeCard.Controls.Add(this.dineInTrack);
            this.orderTypeCard.Controls.Add(this.takeoutLabel);
            this.orderTypeCard.Controls.Add(this.takeoutValue);
            this.orderTypeCard.Controls.Add(this.takeoutTrack);
            this.orderTypeCard.Controls.Add(this.pickupLabel);
            this.orderTypeCard.Controls.Add(this.pickupValue);
            this.orderTypeCard.Controls.Add(this.pickupTrack);
            this.orderTypeCard.Location = new System.Drawing.Point(910, 366);
            this.orderTypeCard.Name = "orderTypeCard";
            this.orderTypeCard.Size = new System.Drawing.Size(502, 220);
            this.orderTypeTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 17F);
            this.orderTypeTitle.Location = new System.Drawing.Point(22, 17);
            this.orderTypeTitle.Size = new System.Drawing.Size(320, 32);
            this.orderTypeTitle.Text = "Orders by type";
            this.dineInLabel.Location = new System.Drawing.Point(22, 67);
            this.dineInLabel.Size = new System.Drawing.Size(130, 22);
            this.dineInLabel.Text = "Dine-in";
            this.dineInValue.Location = new System.Drawing.Point(157, 67);
            this.dineInValue.Size = new System.Drawing.Size(310, 22);
            this.dineInValue.Text = "190 orders · 54%";
            this.dineInTrack.BackColor = System.Drawing.Color.FromArgb(229, 227, 220);
            this.dineInTrack.Controls.Add(this.dineInFill);
            this.dineInTrack.Location = new System.Drawing.Point(22, 94);
            this.dineInTrack.Size = new System.Drawing.Size(440, 10);
            this.dineInFill.BackColor = System.Drawing.Color.FromArgb(242, 76, 19);
            this.dineInFill.Dock = System.Windows.Forms.DockStyle.Left;
            this.dineInFill.Size = new System.Drawing.Size(238, 10);
            this.takeoutLabel.Location = new System.Drawing.Point(22, 111);
            this.takeoutLabel.Size = new System.Drawing.Size(130, 22);
            this.takeoutLabel.Text = "Takeout";
            this.takeoutValue.Location = new System.Drawing.Point(157, 111);
            this.takeoutValue.Size = new System.Drawing.Size(310, 22);
            this.takeoutValue.Text = "108 orders · 31%";
            this.takeoutTrack.BackColor = System.Drawing.Color.FromArgb(229, 227, 220);
            this.takeoutTrack.Controls.Add(this.takeoutFill);
            this.takeoutTrack.Location = new System.Drawing.Point(22, 138);
            this.takeoutTrack.Size = new System.Drawing.Size(440, 10);
            this.takeoutFill.BackColor = System.Drawing.Color.FromArgb(242, 76, 19);
            this.takeoutFill.Dock = System.Windows.Forms.DockStyle.Left;
            this.takeoutFill.Size = new System.Drawing.Size(136, 10);
            this.pickupLabel.Location = new System.Drawing.Point(22, 155);
            this.pickupLabel.Size = new System.Drawing.Size(130, 22);
            this.pickupLabel.Text = "Pickup";
            this.pickupValue.Location = new System.Drawing.Point(157, 155);
            this.pickupValue.Size = new System.Drawing.Size(310, 22);
            this.pickupValue.Text = "53 orders · 15%";
            this.pickupTrack.BackColor = System.Drawing.Color.FromArgb(229, 227, 220);
            this.pickupTrack.Controls.Add(this.pickupFill);
            this.pickupTrack.Location = new System.Drawing.Point(22, 182);
            this.pickupTrack.Size = new System.Drawing.Size(440, 10);
            this.pickupFill.BackColor = System.Drawing.Color.FromArgb(242, 76, 19);
            this.pickupFill.Dock = System.Windows.Forms.DockStyle.Left;
            this.pickupFill.Size = new System.Drawing.Size(66, 10);
            //
            // activity card
            //
            this.activityCard.BackColor = System.Drawing.Color.White;
            this.activityCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.activityCard.Controls.Add(this.activityTitle);
            this.activityCard.Controls.Add(this.activityEntry1);
            this.activityCard.Controls.Add(this.activityRule1);
            this.activityCard.Controls.Add(this.activityEntry2);
            this.activityCard.Controls.Add(this.activityRule2);
            this.activityCard.Controls.Add(this.activityEntry3);
            this.activityCard.Location = new System.Drawing.Point(910, 604);
            this.activityCard.Name = "activityCard";
            this.activityCard.Size = new System.Drawing.Size(502, 252);
            this.activityTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.activityTitle.Location = new System.Drawing.Point(22, 18);
            this.activityTitle.Size = new System.Drawing.Size(420, 32);
            this.activityTitle.Text = "Activity record · today";
            this.activityEntry1.Location = new System.Drawing.Point(22, 65);
            this.activityEntry1.Size = new System.Drawing.Size(450, 48);
            this.activityEntry1.Text = "Dario Lim marked #1046 Ready\n4:12 PM";
            this.activityRule1.BackColor = System.Drawing.Color.FromArgb(232, 229, 222);
            this.activityRule1.Location = new System.Drawing.Point(22, 120);
            this.activityRule1.Size = new System.Drawing.Size(450, 1);
            this.activityEntry2.Location = new System.Drawing.Point(22, 132);
            this.activityEntry2.Size = new System.Drawing.Size(450, 48);
            this.activityEntry2.Text = "Ana Reyes removed Lumpia Shanghai from #1045\n3:58 PM · before preparation";
            this.activityRule2.BackColor = System.Drawing.Color.FromArgb(232, 229, 222);
            this.activityRule2.Location = new System.Drawing.Point(22, 187);
            this.activityRule2.Size = new System.Drawing.Size(450, 1);
            this.activityEntry3.Location = new System.Drawing.Point(22, 198);
            this.activityEntry3.Size = new System.Drawing.Size(450, 48);
            this.activityEntry3.Text = "Ana Reyes cancelled #1043\n3:52 PM · customer left";
            //
            // Reports form
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(250, 248, 245);
            this.ClientSize = new System.Drawing.Size(1440, 900);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.subtitleLabel);
            this.Controls.Add(this.exportButton);
            this.Controls.Add(this.printButton);
            this.Controls.Add(this.filterPanel);
            this.Controls.Add(this.totalSalesCard);
            this.Controls.Add(this.ordersCard);
            this.Controls.Add(this.discountsCard);
            this.Controls.Add(this.vatCard);
            this.Controls.Add(this.salesCard);
            this.Controls.Add(this.orderTypeCard);
            this.Controls.Add(this.activityCard);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1180, 760);
            this.Name = "Reports";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Food Ordering and Kitchen Queue | Reports";
            this.filterPanel.ResumeLayout(false);
            this.totalSalesCard.ResumeLayout(false);
            this.ordersCard.ResumeLayout(false);
            this.discountsCard.ResumeLayout(false);
            this.vatCard.ResumeLayout(false);
            this.salesCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.salesGrid)).EndInit();
            this.orderTypeCard.ResumeLayout(false);
            this.dineInTrack.ResumeLayout(false);
            this.takeoutTrack.ResumeLayout(false);
            this.pickupTrack.ResumeLayout(false);
            this.activityCard.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion
    }
}
