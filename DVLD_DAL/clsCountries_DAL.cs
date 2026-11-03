using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DAL
{
    public static class clsCountries_DAL
    {
        public static bool GetCountryByID(int CountryID, ref string CountryName)
        {
            bool isFound = false;
            using (SqlConnection conn = new SqlConnection(clsDataAccessSetting.ConnString))
            {
                string query = "select * from Countries where CountryID = @CountryID";

                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@CountryID", CountryID);
                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {

                            if (reader.Read())
                            {
                                CountryName = (string)reader["CountryName"];

                            }
                        }

                        isFound = true;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error : " + ex.Message);
                        isFound = false;
                    }
                }

            }

            return isFound;

        }
    


        public static bool GetCountryByName(string CountryName , ref int CountryID)
        {
            bool isFound = false;
            using (SqlConnection conn = new SqlConnection(clsDataAccessSetting.ConnString))
            {
                string query = "select * from Countries where CountryName = @CountryName";

                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@CountryName", CountryName);
                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {

                            if (reader.Read())
                            {
                                CountryID = (int)reader["CountryID"];

                            }
                        }

                        isFound = true;
                    }
                    catch (Exception ex)
                    {
                        
                        isFound = false;
                    }
                }


            }




            return isFound;

        }


        public static DataTable GetAllCountries()
        {

            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(clsDataAccessSetting.ConnString))
            {
                string query = "SELECT * FROM Countries order by CountryName";

                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    try
                    {
                        conn.Open();

                        SqlDataReader reader = command.ExecuteReader();

                        if (reader.HasRows)

                        {
                            dt.Load(reader);
                        }

                        reader.Close();


                    }

                    catch (Exception ex)
                    {
                        // Console.WriteLine("Error: " + ex.Message);
                    }
                    
                }

                   
            }

                

            return dt;

        }


    }


































}