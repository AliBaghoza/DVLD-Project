using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Presentation
{
    public partial class frmAdd_Update_Person : Form
    {

        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;

        int _PersonID;
        clsPerson _Person;
        public frmAdd_Update_Person(int ID)
        {
            InitializeComponent();
            
            _PersonID = ID;
            if(_PersonID == -1)
                _Mode = enMode.AddNew;
            else
                _Mode = enMode.Update;
        
        }

        private void _FillCountriesInComoboBox()
        {
            DataTable dtCuontries = clsCountries.GetCountries();

            foreach(DataRow row in dtCuontries.Rows)
            {
                cbCuntry.Items.Add(row["CountryName"]);
            }
        }

        private void Save()
        {
            _Person.FirstName = txtFirstName.Text;
            _Person.SecondName = txtSecundName.Text;
            _Person.ThirdName = txtThiredName.Text;
            _Person.LastName = txtLastName.Text;
            _Person.NationalNo = txtNationalNo.Text;
            _Person.DateOfBirth = dtpDateofBirth.Value;

            if (rbMale.Checked == true )
                _Person.Gendor = 0;
            else
                _Person.Gendor = 1;

            _Person.Phone = txtPhone.Text;
            _Person.Email = txtEmail.Text;

            _Person.NationalityCountryID = clsCountries.Find(cbCuntry.SelectedIndex).CountryID;
            _Person.Address = txtAddress.Text;

            if (_Person.Save())
                MessageBox.Show("Data Saved Successfully.");
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.");

            _Mode = enMode.Update;
            lplTitel.Text = "Update Person";
            lbPersonID.Text = _Person.PersonID.ToString();

            
        }

        private void _Load()
        {
            _FillCountriesInComoboBox();
            if (_Mode == enMode.AddNew)
            {
                _Person = new clsPerson();
                cbCuntry.SelectedIndex = 190;
                return;
            }
            _Person = clsPerson.Find(_PersonID);

            if (_Person == null )
            {
                MessageBox.Show($"This Form will be close , because No ID: {_PersonID}");
                this.Close();
            }
            else
            {
                lplTitel.Text = "Update Person";
                _Person = clsPerson.Find(_PersonID);
                lbPersonID.Text = _Person.PersonID.ToString();
                txtFirstName.Text = _Person.FirstName;
                txtSecundName.Text = _Person.SecondName;
                txtThiredName.Text = _Person.ThirdName;
                txtLastName.Text = _Person.LastName;
                txtNationalNo.Text = _Person.NationalNo;
                dtpDateofBirth.Value = _Person.DateOfBirth;

                if (_Person.Gendor == 0)
                    rbMale.Checked = true;
                else
                    rbFemale.Checked = true;

                txtPhone.Text = _Person.Phone;
                txtEmail.Text = _Person.Email;
                cbCuntry.SelectedIndex = cbCuntry.FindString(clsCountries.Find(_Person.NationalityCountryID).CountryName);
                txtAddress.Text = _Person.Address;
            }
            
            
            
            
        }

        private void Add_Update_Person_Load(object sender, EventArgs e)
        {
            _Load();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Save();
        }

        private void tbValidating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                errorProvider1.SetError(txtFirstName, "This feald is Required.");
               // e.Cancel = true;
            }
            else
            {
                
                
                errorProvider1.SetError(txtFirstName, "");
            }
        }
    }
}
