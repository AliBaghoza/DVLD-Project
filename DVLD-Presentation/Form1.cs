using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Presentation
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private Manage_People frmManage_People ;
        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(frmManage_People == null || frmManage_People.IsDisposed)
            {
                frmManage_People = new Manage_People();
                frmManage_People.MdiParent = this;
                frmManage_People.Show();
            }
            else
            {
                frmManage_People.Activate();
            }
        }
    }
}
