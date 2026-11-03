using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO.Ports;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DAL
{
    public class clsPerson_DAL
    {
        //      (int PersonID , string NationalNo , string FirstName , string SecondName ,
        //      string ThirdName, string LastName, DateTime  DateOfBirth , bool Gendor, string Address,
        //      string Phone, string Email, int NationalityCountryID, string ImagePath)

        public static bool GetPersonInfoByID(int PersonID,ref string  NationalNo, ref string FirstName, ref string SecondName,
                                     ref string ThirdName, ref string LastName, ref DateTime  DateOfBirth , ref byte Gendor, ref string Address,
                                     ref string Phone, ref string Email, ref int NationalityCountryID, ref string ImagePath)
        {
            bool isFound = false;
            using (SqlConnection conn = new SqlConnection(clsDataAccessSetting.ConnString))
            {
              string query = "select * from People where PersonID = @PersonID";

              using (SqlCommand command = new SqlCommand(query, conn))
              {
                  command.Parameters.AddWithValue("@PersonID", PersonID);
                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {

                            if (reader.Read())
                            {
                                NationalNo = (string)reader["NationalNo"];
                                FirstName = (string)reader["FirstName"];
                                SecondName = (string)reader["SecondName"];
                                //ThirdName: allows null in database 
                                ThirdName =  (reader["ThirdName"] != DBNull.Value)?  (string)reader["ThirdName"] : "";
                                LastName = (string)reader["LastName"];
                                DateOfBirth = (DateTime)reader["DateOfBirth"];
                                Gendor = (byte)reader["Gendor"];
                                Address = (string)reader["Address"];
                                Phone = (string)reader["Phone"];
                                //Email: allows null in database 
                                Email = (reader["Email"] != DBNull.Value) ? (string)reader["Email"] : "";
                                NationalityCountryID = (int)reader["NationalityCountryID"];
                                //ImagePath: allows null in database 
                                ImagePath = (reader["ImagePath"] != DBNull.Value) ? (string)reader["ImagePath"] : "";
                                
                               
                            }
                        }

                        isFound = true;
                    }
                    catch(Exception ex) 
                    {
                        Console.WriteLine("Error : " + ex.Message);
                         isFound = false;
                    }
              }

             
            }
            
              
                

            return isFound;

        }

        public static bool GetPersonInfoByNationalNo(string NationalNo,  ref int PersonID, ref string FirstName, ref string SecondName,
                                     ref string ThirdName, ref string LastName, ref DateTime DateOfBirth, ref byte Gendor, ref string Address,
                                     ref string Phone, ref string Email, ref int NationalityCountryID, ref string ImagePath)
        {
            bool isFound = false;
            using (SqlConnection conn = new SqlConnection(clsDataAccessSetting.ConnString))
            {
                string query = "select * from People where NationalNo = @NationalNo";

                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@NationalNo", NationalNo);
                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {

                            if (reader.Read())
                            {
                                PersonID = (int)reader["PersonID"];
                                FirstName = (string)reader["FirstName"];
                                SecondName = (string)reader["SecondName"];
                                //ThirdName: allows null in database 
                                ThirdName = (reader["ThirdName"] != DBNull.Value) ? (string)reader["ThirdName"] : "";
                                LastName = (string)reader["LastName"];
                                DateOfBirth = (DateTime)reader["DateOfBirth"];
                                Gendor = (byte)reader["Gendor"];
                                Address = (string)reader["Address"];
                                Phone = (string)reader["Phone"];
                                //Email: allows null in database 
                                Email = (reader["Email"] != DBNull.Value) ? (string)reader["Email"] : "";
                                NationalityCountryID = (int)reader["NationalityCountryID"];
                                //ImagePath: allows null in database 
                                ImagePath = (reader["ImagePath"] != DBNull.Value) ? (string)reader["ImagePath"] : "";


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


        public static int AddNewPerson(string NationalNo , string FirstName , string SecondName ,
              string ThirdName , string LastName, DateTime  DateOfBirth , byte Gendor, string Address ,
              string Phone , string Email , int  NationalityCountryID , string ImagePath)
        {
            int PersonID = -1;
            using (SqlConnection conn = new SqlConnection(clsDataAccessSetting.ConnString))
            {
                string query = @"INSERT INTO People  (NationalNo,FirstName,SecondName,ThirdName,LastName,DateOfBirth,Gendor,Address,Phone,Email,NationalityCountryID,ImagePath)
                               VALUES   (@NationalNo, @FirstName, @SecondName, @ThirdName, @LastName, @DateOfBirth, @Gendor, @Address, @Phone, @Email, @NationalityCountryID, @ImagePath);
                               SELECT SCOPE_IDENTITY();";

                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@NationalNo", NationalNo);
                    command.Parameters.AddWithValue("@FirstName", FirstName);
                    command.Parameters.AddWithValue("@SecondName", SecondName);
                    if (ThirdName != "" && ThirdName != null)
                    { command.Parameters.AddWithValue("@ThirdName", ThirdName); }
                    else
                    { command.Parameters.AddWithValue("@ThirdName", System.DBNull.Value); }

                    command.Parameters.AddWithValue("@LastName", LastName);
                    command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
                    command.Parameters.AddWithValue("@Gendor", Gendor);
                    command.Parameters.AddWithValue("@Address", Address);
                    command.Parameters.AddWithValue("@Phone", Phone);

                    if (Email != "" && Email != null)
                    { command.Parameters.AddWithValue("@Email", Email);}
                    else
                    { command.Parameters.AddWithValue("@Email", System.DBNull.Value); }

                    command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);

                    if(ImagePath != "" && ImagePath != null)
                    {command.Parameters.AddWithValue("@ImagePath", ImagePath);}
                    else
                    { command.Parameters.AddWithValue("@ImagePath", System.DBNull.Value); }

                    try
                    {
                        conn.Open();
                        var result = command.ExecuteScalar();

                         if (result != null &&  int.TryParse( result.ToString() ,out int  IsertedID))
                         {
                            PersonID = IsertedID;                             
                         }

                        
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error : " + ex.Message);
                    }
                }


            }


            return PersonID;
        }




        public static bool UpdatePerson(int PersonID,string NationalNo, string FirstName, string SecondName,
              string ThirdName, string LastName, DateTime DateOfBirth, byte Gendor, string Address,
              string Phone, string Email, int NationalityCountryID, string ImagePath)
        {
             int rowsAffected = 0;
            
            using (SqlConnection conn = new SqlConnection(clsDataAccessSetting.ConnString))
            {
                string query = @"UPDATE People SET NationalNo = @NationalNo,FirstName = @FirstName,SecondName = @SecondName
                                ,ThirdName = @ThirdName,LastName = @LastName,DateOfBirth = @DateOfBirth,Gendor = @Gendor
                                ,Address = @Address,Phone  = @Phone,Email = @Email,NationalityCountryID = @NationalityCountryID
                                ,ImagePath = @ImagePath WHERE PersonID = @PersonID  ";

                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@PersonID", PersonID);

                    command.Parameters.AddWithValue("@NationalNo", NationalNo);
                    command.Parameters.AddWithValue("@FirstName", FirstName);
                    command.Parameters.AddWithValue("@SecondName", SecondName);
                    if (ThirdName != "" && ThirdName != null)
                    { command.Parameters.AddWithValue("@ThirdName", ThirdName); }
                    else
                    { command.Parameters.AddWithValue("@ThirdName", System.DBNull.Value); }

                    command.Parameters.AddWithValue("@LastName", LastName);
                    command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
                    command.Parameters.AddWithValue("@Gendor", Gendor);
                    command.Parameters.AddWithValue("@Address", Address);
                    command.Parameters.AddWithValue("@Phone", Phone);

                    if (Email != "" && Email != null)
                    { command.Parameters.AddWithValue("@Email", Email); }
                    else
                    { command.Parameters.AddWithValue("@Email", System.DBNull.Value); }

                    command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);

                    if (ImagePath != "" && ImagePath != null)
                    {command.Parameters.AddWithValue("@ImagePath", ImagePath);}
                    else
                    { command.Parameters.AddWithValue("@ImagePath", System.DBNull.Value); }

                    try
                    {
                        conn.Open();
                         rowsAffected = command.ExecuteNonQuery();

                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error : " + ex.Message);
                    }
                }


            }


            return (rowsAffected > 0);
        }




        public static bool DeletePerson(int PersonID)
        {
            int rowsAffected = 0 ;
            using (SqlConnection conn = new SqlConnection(clsDataAccessSetting.ConnString))
            {
                string query = @"DELETE FROM People WHERE PersonID = @PersonID  ";

                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@PersonID", PersonID);
                   
                    try
                    {
                        conn.Open();
                        rowsAffected = command.ExecuteNonQuery();

                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error : " + ex.Message);
                    }
                }


            }


            return (rowsAffected > 0) ;
        }


        public static DataTable GetAllPersonInfo()
        {
            DataTable dtPeople = new DataTable();
            using (SqlConnection conn = new SqlConnection(clsDataAccessSetting.ConnString))
            {
                string query = "select * from People";

                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {

                            if (reader.HasRows)
                            {
                                dtPeople.Load(reader);
                            }
                        }

                       
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error : " + ex.Message);
                        
                    }
                }


            }




            return dtPeople;

        }




        public static bool IsContactExist(int PersonID)
        {
            bool isFound = false;
            using (SqlConnection conn = new SqlConnection(clsDataAccessSetting.ConnString))
            {
                string query = @"SELECT 1 FROM People WHERE PersonID = @PersonID  ";

                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@PersonID", PersonID);
                    {
                     
                        try
                        {
                            conn.Open();
                            object reader = command.ExecuteScalar();
                            if (reader != null)
                                isFound = true;


                        }
                        catch (Exception ex)
                        {

                            Console.WriteLine("Error : " + ex.Message);

                        }
                    }


                }




                return isFound;

            }





        }

    }
}

