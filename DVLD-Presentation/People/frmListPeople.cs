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
    public partial class frmListPeople : Form
    {
        public frmListPeople()
        {
            InitializeComponent();
            _ReLoadDGV();
            comboBox1.SelectedIndex = 0;
            textBox1.Visible = false;
        }

        
        /*
         [PersonID]
      ,[NationalNo]
      ,[FirstName]
      ,[SecondName]
      ,[ThirdName]
      ,[LastName]
      ,[DateOfBirth]
      ,[Gendor]
      ,[Address]
      ,[Phone]
      ,[Email]
      ,[NationalityCountryID]
      ,[ImagePath]*/
        static DataTable dtPeopleAllCol = clsPerson.GetPeopleInfo();
        DataTable dtPeopleSeme = dtPeopleAllCol.DefaultView.ToTable(false , "PersonID" , "NationalNo", "FirstName" , "SecondName" , "ThirdName" , "LastName",
                                                                        "Gendor" , "DateOfBirth" , "NationalityCountryID", "Phone" , "Email");
        private void Add_Person_Click(object sender, EventArgs e) 
        {
            
           frmAdd_Update_Person frmAdd_Update_Person = new frmAdd_Update_Person(-1);
           frmAdd_Update_Person.ShowDialog();
           _RefreshPeopleList();
           _ReLoadDGV();
           
        }

        void _RefreshPeopleList()
        {
            dtPeopleAllCol = clsPerson.GetPeopleInfo();
            dtPeopleSeme = dtPeopleAllCol.DefaultView.ToTable(false, "PersonID", "NationalNo", "FirstName", "SecondName", "ThirdName", "LastName",
                                                                            "Gendor", "DateOfBirth", "NationalityCountryID", "Phone", "Email");
            dgvPeople.DataSource = dtPeopleSeme;
            lbTotalRows.Text = dtPeopleSeme.Rows.Count.ToString();
        }

        void _ReLoadDGV()
        {

            dgvPeople.DataSource = dtPeopleSeme;
            lbTotalRows.Text = dgvPeople.Rows.Count.ToString();
            if (dgvPeople.Columns.Count > 0)
            {
                dgvPeople.Columns[0].HeaderText = "Person ID";
                dgvPeople.Columns[0].Width = 85;

                dgvPeople.Columns[1].HeaderText = "National No.";
                dgvPeople.Columns[1].Width = 100;

                dgvPeople.Columns[2].HeaderText = "First Name";
                dgvPeople.Columns[2].Width = 105;

                dgvPeople.Columns[3].HeaderText = "Second Name";
                dgvPeople.Columns[3].Width = 120;

                dgvPeople.Columns[4].HeaderText = "Third Name";
                dgvPeople.Columns[4].Width = 105;

                dgvPeople.Columns[5].HeaderText = "Last Name";
                dgvPeople.Columns[5].Width = 105;

                dgvPeople.Columns[6].HeaderText = "Gendor";
                dgvPeople.Columns[6].Width = 75;

                dgvPeople.Columns[7].HeaderText = "Date Of Birth";
                dgvPeople.Columns[7].Width = 115;
                dgvPeople.Columns[7].DefaultCellStyle.Format = "dd/MM/yyyy"; 

                dgvPeople.Columns[8].HeaderText = "Nationality";
                dgvPeople.Columns[8].Width = 115;

                dgvPeople.Columns[9].HeaderText = "Phone";
                dgvPeople.Columns[9].Width = 110;

                dgvPeople.Columns[10].HeaderText = "Email";
                dgvPeople.Columns[10].Width = 195;

                dgvPeople.Columns[10].MinimumWidth = 150;
                dgvPeople.Columns[10].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }

        }

        void _FilterDGV()
        {
            
            switch (comboBox1.Text.Trim())
            {
             
                case "Person ID":
                    
                  dtPeopleSeme.DefaultView.RowFilter = $"PersonID LIKE '{textBox1.Text.Trim()}%'"; 
                    break;
                case "Natlonal No.":
                    dtPeopleSeme.DefaultView.RowFilter = $"NationalNo LIKE '{textBox1.Text.Trim()}%'";

                    break;
                case "First Name":
                    dtPeopleSeme.DefaultView.RowFilter = $"FirstName LIKE '{textBox1.Text.Trim()}%'";

                    break;
                case "Second Name":
                    dtPeopleSeme.DefaultView.RowFilter = $"SecondName LIKE '{textBox1.Text.Trim()}%'";

                    break;
                case "Third Name":
                    dtPeopleSeme.DefaultView.RowFilter = $"ThirdName LIKE '{textBox1.Text.Trim()}%'";

                    break;
                case "Last Name":
                    dtPeopleSeme.DefaultView.RowFilter = $"LastName LIKE '{textBox1.Text.Trim()}%'";
                    break;
                case "Nationality":
                    dtPeopleSeme.DefaultView.RowFilter = $"NationalityCountryID LIKE '{textBox1.Text.Trim()}%'";

                    break;
                case "Gendor":
                    dtPeopleSeme.DefaultView.RowFilter = $"Gendor LIKE '{textBox1.Text.Trim()}%'";

                    break;
                case "Phone":
                    dtPeopleSeme.DefaultView.RowFilter = $"Phone LIKE '{textBox1.Text.Trim()}%'";

                    break;
                case "Email":
                    dtPeopleSeme.DefaultView.RowFilter = $"Email LIKE '{textBox1.Text.Trim()}%'";

                    break;
            }
            _ReLoadDGV();


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAdd_Update_Person Add_Update_Person = new frmAdd_Update_Person((int)dgvPeople.CurrentRow.Cells[0].Value);
            Add_Update_Person.MdiParent = this.MdiParent;
            Add_Update_Person.Show();
            _ReLoadDGV();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(comboBox1.SelectedIndex == 0)
            {
                textBox1.Visible = false;
            }
            else
            {
                textBox1.Visible = true;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            _FilterDGV();
        }
    }
}
