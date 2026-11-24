using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_DAL;

namespace DVLD_Business
{
    public class clsPerson
    {
       enum enMode { AddNew , Update};
       public int PersonID { get; private set; }
       public string NationalNo {  get; set; }
       public string FirstName {  get; set; }
       public string SecondName {  get; set; }
       public string ThirdName {  get; set; }
       public string LastName {  get; set; }
       public DateTime DateOfBirth {  get; set; }
       public byte Gendor {  get; set; }
       public string Address {  get; set; }
       public string Phone {  get; set; }
       public string Email {  get; set; }
       public int NationalityCountryID {  get; set; }
       public string ImagePath {  get; set; }
       enMode _Mode = enMode.AddNew;

        public clsPerson()
        {
            this.PersonID = -1;
            this.NationalNo = "";
            this.FirstName = "";
            this.SecondName = "";
            this.ThirdName = "";
            this.LastName = "";
            this.DateOfBirth = DateTime.Now;
            this.Gendor = 1;
            this.Address = "";
            this.Phone = "";
            this.Email = "";
            this.NationalityCountryID = 1;
            this.ImagePath = "";
            this._Mode = enMode.AddNew;
        }

        private clsPerson(int PersonID, string NationalNo, string FirstName, string SecondName,
              string ThirdName, string LastName, DateTime  DateOfBirth , byte Gendor, string Address,
              string Phone, string Email, int NationalityCountryID, string ImagePath)
        {

            this.PersonID = PersonID;
            this.NationalNo = NationalNo;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.DateOfBirth = DateOfBirth;
            this.Gendor = Gendor;
            this.Address = Address;
            this.Phone = Phone;
            this.Email = Email;
            this.NationalityCountryID = NationalityCountryID;
            this.ImagePath = ImagePath;
            this._Mode = enMode.Update;
        }



        private bool _AddNewPerson()
        {


            this.PersonID = clsPerson_DAL.AddNewPerson(this.NationalNo, this.FirstName, this.SecondName, this.ThirdName, this.LastName, this.DateOfBirth, this.Gendor, this.Address,
                                     this.Phone, this.Email, this.NationalityCountryID, this.ImagePath);
            return (this.PersonID != -1);
        }

        private bool _UpdatePerson()
        {

            return (clsPerson_DAL.UpdatePerson(this.PersonID,this.NationalNo, this.FirstName, this.SecondName, this.ThirdName, this.LastName, this.DateOfBirth, this.Gendor, this.Address,
                                     this.Phone, this.Email, this.NationalityCountryID, this.ImagePath));
        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    if(this._AddNewPerson())
                    {
                        this._Mode = enMode.Update;
                        return true;
                    }
                    else
                    { return false; }
                case enMode.Update:
                    return _UpdatePerson();
            }

            return false;
        }
        public static DataTable GetPeopleInfo()
        {
            return clsPerson_DAL.GetAllPersonInfo();
        }


        public static clsPerson Find(int id) // What Happing if its not found
        {
            int PersonID = id;
            string NationalNo = " ";
            string FirstName = "", SecondName = "", ThirdName = "", LastName = "";
            DateTime DateOfBirth = DateTime.Now;
            byte Gendor = 0;
            string Address = "", Phone = "", Email = "";
            int NationalityCountryID = -1;
            string ImagePath = "";

            if(clsPerson_DAL.GetPersonInfoByID(PersonID, ref NationalNo,ref FirstName, ref SecondName, ref ThirdName, ref LastName, 
                           ref DateOfBirth, ref Gendor, ref Address, ref Phone, ref Email, ref NationalityCountryID, ref ImagePath))
            
                return new clsPerson(PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName,
                           DateOfBirth, Gendor, Address, Phone, Email, NationalityCountryID, ImagePath);
            else 
               
                return null;
        }

        public static clsPerson Find(string nationalNo) // What Happing if its not found? will return mull object
        {
            int PersonID = -1;
            string NationalNo = nationalNo;
            string FirstName = "", SecondName = "", ThirdName = "", LastName = "";
            DateTime DateOfBirth = DateTime.Now;
            byte Gendor = 0;
            string Address = "", Phone = "", Email = "";
            int NationalityCountryID = -1;
            string ImagePath = "";

            if (clsPerson_DAL.GetPersonInfoByNationalNo(NationalNo , ref PersonID , ref FirstName, ref SecondName, ref ThirdName, ref LastName,
                           ref DateOfBirth, ref Gendor, ref Address, ref Phone, ref Email, ref NationalityCountryID, ref ImagePath))

                return new clsPerson(PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName,
                           DateOfBirth, Gendor, Address, Phone, Email, NationalityCountryID, ImagePath);
            else

                return null;
        }








    }
}
