using System;
using System.Data;
using DVLD_DAL; // تأكد من إضافة المرجع لمشروع الـ DAL

namespace DVLD_ConsoleTest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==============================================");
            Console.WriteLine("          DVLD - PEOPLE DAL TESTER            ");
            Console.WriteLine("==============================================\n");

            // اختر الاختبارات التي تريد تشغيلها باستدعاء الدالة الخاصة بها فقط:

            // 1. اختبار الإضافة
            //int createdID = PeopleDAL_Tests.Test_AddNewPerson();

           // if (createdID != -1)
           // {
               // Console.WriteLine(createdID.ToString());
                // 2. اختبار الجلب بواسطة ID
               // PeopleDAL_Tests.Test_GetPersonInfoByID(1026);

                // 3. اختبار التعديل
               // PeopleDAL_Tests.Test_UpdatePerson(1026);

                // 4. اختبار فحص الوجود
               // PeopleDAL_Tests.Test_IsPersonExist(1026);

                // 5. اختبار الحذف
               PeopleDAL_Tests.Test_DeletePerson(1026);

                // 6. إعادة فحص الوجود للتأكد من الحذف
                PeopleDAL_Tests.Test_IsPersonExist(1026);
           // }

            // 7. اختبار الجلب بواسطة الرقم الوطني
           //PeopleDAL_Tests.Test_GetPersonInfoByNationalNo("N1");

            // 8. اختبار جلب جميع الأشخاص
          // PeopleDAL_Tests.Test_GetAllPersonInfo();

            Console.WriteLine("\n==============================================");
            Console.WriteLine("               TESTING ENDED                  ");
            Console.WriteLine("==============================================");
            Console.ReadKey();
        }
    }

    /// <summary>
    /// كلاس منفصل ومخصص لاختبار دوال People_DAL فقط
    /// </summary>
    public static class PeopleDAL_Tests
    {
        // -------------------------------------------------------------
        // 1. دالة اختبار إضافة شخص جديد
        // -------------------------------------------------------------
        public static int Test_AddNewPerson()
        {
            Console.WriteLine("[TEST 1] Testing AddNewPerson...");

            string nationalNo = "N" + new Random().Next(1000, 9999);

            int insertedID = People_DAL.AddNewPerson(
                nationalNo, "Ali", "Saleh", "Ahmed", "Baghoza",
                new DateTime(2000, 1, 1), 0, "Yemen",
                "770000000", "ali@test.com", 1, ""
            );

            if (insertedID != -1)
                Console.WriteLine($" --> SUCCESS: Person created with ID = {insertedID}\n");
            else
                Console.WriteLine(" --> FAILED: Could not insert person.\n");

            return insertedID;
        }

        // -------------------------------------------------------------
        // 2. دالة اختبار جلب بيانات شخص بواسطة الـ ID
        // -------------------------------------------------------------
        public static void Test_GetPersonInfoByID(int personID)
        {
            Console.WriteLine($"[TEST 2] Testing GetPersonInfoByID for ID ({personID})...");

            string nationalNo = "", firstName = "", secondName = "", thirdName = "", lastName = "";
            string address = "", phone = "", email = "", imagePath = "";
            DateTime dateOfBirth = DateTime.Now;
            byte gendor = 0;
            int nationalityCountryID = -1;

            bool isFound = People_DAL.GetPersonInfoByID(
                personID, ref nationalNo, ref firstName, ref secondName, ref thirdName, ref lastName,
                dateOfBirth, gendor, ref address, ref phone, ref email, nationalityCountryID, ref imagePath
            );

            if (isFound)
            {
                Console.WriteLine(" --> SUCCESS: Person Found!");
                Console.WriteLine($"     Name: {firstName} {secondName} {lastName}");
                Console.WriteLine($"     National No: {nationalNo}\n");
            }
            else
            {
                Console.WriteLine($" --> FAILED: Person with ID ({personID}) not found.\n");
            }
        }

        // -------------------------------------------------------------
        // 3. دالة اختبار جلب بيانات شخص بواسطة الرقم الوطني
        // -------------------------------------------------------------
        public static void Test_GetPersonInfoByNationalNo(string nationalNo)
        {
            Console.WriteLine($"[TEST 3] Testing GetPersonInfoByNationalNo for NationalNo ({nationalNo})...");

            int personID = -1;
            string firstName = "", secondName = "", thirdName = "", lastName = "";
            string address = "", phone = "", email = "", imagePath = "";
            DateTime dateOfBirth = DateTime.Now;
            byte gendor = 0;
            int nationalityCountryID = -1;

            bool isFound = People_DAL.GetPersonInfoByNationalNo(
                nationalNo, ref personID, ref firstName, ref secondName, ref thirdName, ref lastName,
                dateOfBirth, gendor, ref address, ref phone, ref email, nationalityCountryID, ref imagePath
            );

            if (isFound)
            {
                Console.WriteLine(" --> SUCCESS: Person Found!");
                Console.WriteLine($"     ID: {personID}");
                Console.WriteLine($"     Name: {firstName} {lastName}\n");
            }
            else
            {
                Console.WriteLine($" --> FAILED: Person with National No ({nationalNo}) not found.\n");
            }
        }

        // -------------------------------------------------------------
        // 4. دالة اختبار تحديث بيانات شخص
        // -------------------------------------------------------------
        public static void Test_UpdatePerson(int personID)
        {
            Console.WriteLine($"[TEST 4] Testing UpdatePerson for ID ({personID})...");

            bool isUpdated = People_DAL.UpdatePerson(personID,
                "N9999", "Ali (Updated)", "Saleh", "Ahmed", "Baghoza",
                new DateTime(2000, 1, 1), 0, "Yemen - Mukalla",
                "771111111", "ali_updated@test.com", 1, "C:\\img.jpg"
            );

            if (isUpdated)
                Console.WriteLine($" --> SUCCESS: Person ID ({personID}) updated successfully.\n");
            else
                Console.WriteLine($" --> FAILED: Could not update person ID ({personID}).\n");
        }

        // -------------------------------------------------------------
        // 5. دالة اختبار التأكد من وجود شخص في قاعدة البيانات
        // -------------------------------------------------------------
        public static void Test_IsPersonExist(int personID)
        {
            Console.WriteLine($"[TEST 5] Testing IsContactExist for ID ({personID})...");

            bool exists = People_DAL.IsContactExist(personID);

            if (exists)
                Console.WriteLine($" --> INFO: Record for ID ({personID}) EXISTS.\n");
            else
                Console.WriteLine($" --> INFO: Record for ID ({personID}) DOES NOT EXIST.\n");
        }

        // -------------------------------------------------------------
        // 6. دالة اختبار جلب جدول جميع الأشخاص
        // -------------------------------------------------------------
        public static void Test_GetAllPersonInfo()
        {
            Console.WriteLine("[TEST 6] Testing GetAllPersonInfo...");

            DataTable dt = People_DAL.GetAllPersonInfo();

            if (dt != null)
                Console.WriteLine($" --> SUCCESS: Retrieved DataTable with ({dt.Rows.Count}) rows.\n");
            else
                Console.WriteLine(" --> FAILED: DataTable returned null.\n");
        }

        // -------------------------------------------------------------
        // 7. دالة اختبار حذف شخص
        // -------------------------------------------------------------
        public static void Test_DeletePerson(int personID)
        {
            Console.WriteLine($"[TEST 7] Testing DeletePerson for ID ({personID})...");

            bool isDeleted = People_DAL.DeletePerson(personID);

            if (isDeleted)
                Console.WriteLine($" --> SUCCESS: Person ID ({personID}) deleted successfully.\n");
            else
                Console.WriteLine($" --> FAILED: Could not delete person ID ({personID}).\n");
        }
    }
}
