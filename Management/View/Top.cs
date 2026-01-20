using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Management
{
    public partial class Top : Form
    {
        public Top()
        {
            InitializeComponent();
        }
        private void btnsale_Click(object sender, EventArgs e)
        {
            Form Sale = new SalesData();
            Sale.ShowDialog();
        }
        private void btnsouju_Click(object sender, EventArgs e)
        {
            Form Trans = new Transmission();
            Trans.ShowDialog();
        }
    }
}
