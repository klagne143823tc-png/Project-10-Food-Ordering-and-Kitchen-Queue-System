using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Food_Ordering_and_Kitchen_Queue_System
{
    public partial class Payment_Receipt : Form
    {
        public Payment_Receipt()
        {
            InitializeComponent();
            AppScreenBuilder.Build(this, "Payment and receipt");
        }

        public Payment_Receipt(decimal amountDue, string orderSummary)
        {
            InitializeComponent();
            AppScreenBuilder.Build(this, "Payment and receipt", amountDue, orderSummary);
        }

        public Payment_Receipt(RestaurantOrder order)
        {
            if (order == null) throw new ArgumentNullException("order");
            InitializeComponent();
            var summary = new System.Text.StringBuilder();
            foreach (RestaurantOrderLine line in order.Items)
                summary.Append(line.Quantity).Append(" × ").Append(line.Name).Append("   ").AppendLine(line.LineTotal.ToString("₱#,##0.00"));
            AppScreenBuilder.Build(this, "Payment and receipt", order.Total, summary.ToString(), order.Number);
        }
    }
}
