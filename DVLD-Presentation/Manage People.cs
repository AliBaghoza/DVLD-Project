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
    public partial class Manage_People : Form
    {
        public Manage_People()
        {
            InitializeComponent();
        }


        private Add_Update_Person frmAdd_Update_Person;
       
        private void Add_Person_Click(object sender, EventArgs e)
        {
            if (frmAdd_Update_Person == null || frmAdd_Update_Person.IsDisposed)
            {
                frmAdd_Update_Person = new Add_Update_Person();
               frmAdd_Update_Person.MdiParent = this.MdiParent;
                frmAdd_Update_Person.Show();
            }
            else
            {
                frmAdd_Update_Person.Activate();
            }
        }
    }
}
