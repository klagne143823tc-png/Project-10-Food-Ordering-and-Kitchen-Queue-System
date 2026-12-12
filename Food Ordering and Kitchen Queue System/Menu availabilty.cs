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
    public partial class Menu_availabilty : Form
    {
        public Menu_availabilty()
        {
            InitializeComponent();
            AppScreenBuilder.Build(this, "Menu availability");
        }
    }
}
