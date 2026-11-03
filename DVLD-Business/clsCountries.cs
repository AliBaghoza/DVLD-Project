using DVLD_DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsCountries
    {
        public int CountryID { get; private set; }
        public string CountryName { get; private set; }

        private clsCountries(int CountryID,string CountryName)
        {
            this.CountryID = CountryID;
            this.CountryName = CountryName;
        }
        public static DataTable GetCountries()
        {
            return clsCountries_DAL.GetAllCountries();
        }

        public static clsCountries Find(int ID)
        {
            int CountryID = ID;
            string CountryName = "";

            if (clsCountries_DAL.GetCountryByID(CountryID, ref CountryName))
                return new clsCountries(CountryID, CountryName);
            else
                return null;
        }

        public static clsCountries Find(string countryName)
        {
            int CountryID = -1;
            string CountryName = countryName;

            if (clsCountries_DAL.GetCountryByName(CountryName , ref CountryID))
                return new clsCountries(CountryID, CountryName);
            else
                return null;
        }
    }
}
