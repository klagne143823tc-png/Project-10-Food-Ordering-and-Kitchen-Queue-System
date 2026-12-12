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
    public partial class Ready_orders : Form
    {
        public Ready_orders()
        {
            InitializeComponent();
            AppScreenBuilder.Build(this, "Ready orders");
        }
    }
}
