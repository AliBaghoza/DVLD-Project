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
using TheArtOfDevHtmlRenderer.Adapters;
using static DVLD_Presentation.frmAdd_Update_Person;

namespace DVLD_Presentation
{
    public partial class ctrlPerson_Information : UserControl
    {

        int _PersonID;
        clsPerson _Person;

        public ctrlPerson_Information(int ID)
        {
            InitializeComponent();
            _PersonID = ID;
            _Load();
        }

        private void _Load()
        {
            
            _Person = clsPerson.Find(_PersonID);

            if (_Person == null)
            {
                MessageBox.Show($"This Form will be close , because No ID: {_PersonID}");
                
            }
            else
            {
                
                _Person = clsPerson.Find(_PersonID);
                lblPersonID.Text = _Person.PersonID.ToString();
                lblName.Text = _Person.FirstName + " " + _Person.SecondName + " " + _Person.ThirdName + " " + _Person.LastName;

                lblNationalNo.Text = _Person.NationalNo;
                lblDateofBirth.Text = _Person.DateOfBirth.ToString();

                lblGendor.Text = _Person.Gendor.ToString();
               
                lblPhone.Text = _Person.Phone;
                lblEmail.Text = _Person.Email;
                lblCuntry.Text = _Person.NationalityCountryID.ToString();
                lblAddress.Text = _Person.Address;
            }




        }


    }
}
