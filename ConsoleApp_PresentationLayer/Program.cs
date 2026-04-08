using BusinessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_PresentationLayer
{
    internal class Program
    {

        static void FindContactByID(int id)
        {
            clsContact contact = clsContact.Find(id);

            if (contact != null)
            {
                Console.WriteLine("contact founded successfully...");
                Console.WriteLine("==================================================");
                Console.WriteLine($"{"Contact ID",-15} : {contact.ID}");
                Console.WriteLine($"{"First Name",-15} : {contact.FirstName}");
                Console.WriteLine($"{"Last Name",-15} : {contact.LastName}");
                Console.WriteLine($"{"Email",-15} : {contact.Email}");
                Console.WriteLine($"{"Phone",-15} : {contact.Phone}");
                Console.WriteLine($"{"Address",-15} : {contact.Address}");
                Console.WriteLine($"{"Country ID",-15} : {contact.CountryID}");
                Console.WriteLine($"{"Image Path",-15} : {contact.ImagePath}");
                Console.WriteLine("==================================================\n\n");
            }
            else
            {
                Console.WriteLine($"contact with [{id}] id is not found...");
            }
        }

        static void AddNewContact()
        {
            clsContact contact = new clsContact();

            contact.FirstName = "Hamed";
            contact.LastName = "Sher";
            contact.Email = "hamedsher@example.com";
            contact.Phone = "0503488739";
            contact.Address = "here there idk";
            contact.CountryID = 3;
            contact.DateOfBirth = new DateTime(2004, 12, 24);
            contact.ImagePath = "";

            if (contact.Save())
            {
                Console.WriteLine("contact added successfully...");
            }
            else
            {
                Console.WriteLine("add unsuccessfully...");
            }

            
        }

        static void UpdateContact(int id)
        {
            clsContact contact = clsContact.Find(id);

            if (contact != null)
            {
                contact.FirstName = "Mohammad";
                contact.LastName = "ali";
                contact.Email = "mohammadali291@example.com";
                contact.Phone = "2345345";
                contact.Address = "ataturk mahallesi";
                contact.CountryID = 2;
                contact.DateOfBirth = new DateTime(2003, 4, 13, 17, 10, 45);
                contact.ImagePath = "";

                if (contact.Save())
                {
                    Console.WriteLine("contact updated successfully...");
                }
                else
                {
                    Console.WriteLine("update unsuccessfully");
                }
                
            }
            else
            {
                Console.WriteLine("the contact with [" + id + "] id not found...");
            }
        }

        static void DeleteContact(int id)
        {
            if (clsContact.DeleteContactByID(id))
            {
                Console.WriteLine("delete contact successfully :) ");
            }
            else
            {
                Console.WriteLine("delete unsuccessfully :( ");
            }
        }

        static void ListContacts()
        {
            DataTable dt = clsContact.GetAllContacts();

            if (dt != null)
            {
                Console.WriteLine("list contacts : ");

                foreach (DataRow row in dt.Rows)
                {
                    Console.WriteLine($"{row["ContactID"]}, {row["FirstName"]} {row["LastName"]}");
                }
            }
            else
            {
                Console.WriteLine("there is no contact");
            }
        }

        static void isContactExists(int id)
        {
            if (clsContact.Exists(id))
            {
                Console.WriteLine("YES");
            }
            else
            {
                Console.WriteLine("NO :( ");
            }
        }

        // country operations

        static void FindCountryByID(int id)
        {
            clsCountry country = clsCountry.Find(id);

            if (country != null)
            {
                Console.WriteLine("country founded successfully...");
                Console.WriteLine("==================================================");
                Console.WriteLine($"{"Country ID",-15} : {country.ID}");
                Console.WriteLine($"{"Country Name",-15} : {country.Name}");
                Console.WriteLine($"{"Country Code",-15} : {country.Code}");
                Console.WriteLine($"{"Phone Code",-15} : {country.PhoneCode}");
                Console.WriteLine("==================================================\n\n");
            }
            else
            {
                Console.WriteLine("country not founded :( ");
            }
        }

        static void ListCountries()
        {
            DataTable dataTable = clsCountry.GetAllCountries();

            if (dataTable != null)
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    Console.WriteLine("==================================================");
                    Console.WriteLine($"{"Country ID",-15} : {row["CountryID"]}");
                    Console.WriteLine($"{"Country Name",-15} : {row["CountryName"]}");
                    Console.WriteLine($"{"Country Code",-15} : {row["Code"]}");
                    Console.WriteLine($"{"Phone Code",-15} : {row["PhoneCode"]}");
                    Console.WriteLine("==================================================\n");
                }
            }
            else
            {
                Console.WriteLine("there is no country :( ");
            }
        }

        static void AddCountry()
        {
            clsCountry country = new clsCountry();

            country.Name = "turkiye";
            country.Code = "tr";
            country.PhoneCode = "90";
            
            if (country.Save())
            {
                Console.WriteLine("country added successfully...");
            }
            else
            {
                Console.WriteLine("country not added :( ");
            }
        }

        static void DeleteCountry(int id)
        {
            if (clsCountry.DeleteCountry(id))
            {
                Console.WriteLine("country deleted successfully...");
            }
            else
            {
                Console.WriteLine("country not deleted :( ");
            }
        }


        static void UpdateCountry(int id)
        {
            clsCountry country = clsCountry.Find(id);

            if (country != null)
            {
                country.Name = "saudi arabia";
                country.Code = "sa";
                country.PhoneCode = "966";

                if (country.Save())
                {
                    Console.WriteLine("country updated successfully....");
                }
                else
                {
                    Console.WriteLine("not update :( ");
                }
            }
            else
            {
                Console.WriteLine("country not found with [ " + id + " ] id");
            }
        }

        static void FindCountryByName(string countryName)
        {
            clsCountry country = clsCountry.Find(countryName);

            if (country != null)
            {
                Console.WriteLine("country founded successfully...");
                Console.WriteLine("==================================================");
                Console.WriteLine($"{"Country ID",-15} : {country.ID}");
                Console.WriteLine($"{"Country Name",-15} : {country.Name}");
                Console.WriteLine($"{"Country Code",-15} : {country.Code}");
                Console.WriteLine($"{"Phone Code",-15} : {country.PhoneCode}");
                Console.WriteLine("==================================================\n\n");
            }
            else
            {
                Console.WriteLine("country not founded :( ");
            }

        }
        

        static void isCountryExistByID(int id)
        {
            if (clsCountry.Exists(id))
            {
                Console.WriteLine("YES");
            }
            else
            {
                Console.WriteLine("NO");
            }
        }

        static void isCountryExistByName(string countryName)
        {
            if (clsCountry.Exists(countryName))
            {
                Console.WriteLine("YES");
            }
            else
            {
                Console.WriteLine("NO");
            }
        }

        // exists name


        static void Main(string[] args)
        {

            //FindCountryByID(2);
            //AddNewContact();
            //UpdateContact(5);
            DeleteContact(17);
            ListContacts();
            //isContactExists(4);

            //FindCountryByID(1);
            //FindCountryByName("afganistan");
            //AddCountry();
            //DeleteCountry(9);
            //UpdateCountry(10);
            //ListCountries();

            //isCountryExistByID(10);
            //isCountryExistByName("Germany");

        }
    }
}
