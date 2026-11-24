using DVLD_Business;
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
            _ReLoadDGV();
        }


        private Add_Update_Person frmAdd_Update_Person;
       
        private void Add_Person_Click(object sender, EventArgs e) // whaaat???
        {
            if (frmAdd_Update_Person == null || frmAdd_Update_Person.IsDisposed)
            {
                frmAdd_Update_Person = new Add_Update_Person(-1);
               frmAdd_Update_Person.MdiParent = this.MdiParent;
                frmAdd_Update_Person.Show();
                _ReLoadDGV();
            }
            else
            {
                frmAdd_Update_Person.Activate();
            }
        }

        void _ReLoadDGV()
        {
            dataGridView1.DataSource = clsPerson.GetPeopleInfo();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAdd_Update_Person = new Add_Update_Person((int)dataGridView1.CurrentRow.Cells[0].Value);
            frmAdd_Update_Person.MdiParent = this.MdiParent;
            frmAdd_Update_Person.Show();
            _ReLoadDGV();
        }
    }
}
