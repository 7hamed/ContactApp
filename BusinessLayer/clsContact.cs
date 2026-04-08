using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    internal enum enMode { Update = 1, AddNew = 2 };

    public class clsContact
    {
        public int ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public DateTime DateOfBirth { get; set; }
        public int CountryID { get; set; }
        public string ImagePath { get; set; }
        private enMode _Mode;

        public clsContact()
        {
            this.ID = -1;
            this.FirstName = "";
            this.LastName = "";
            this.Email = "";
            this.Phone = "";
            this.Address = "";
            this.DateOfBirth = DateTime.Now;
            this.CountryID = -1;
            this.ImagePath = "";

            _Mode = enMode.AddNew;
        }

        private clsContact(int id, string firstName, string lastName, string email, string phone,
            string address, DateTime dateOfBirth, int countryID, string imagePath)
        {
            this.ID = id;
            this.FirstName = firstName;
            this.LastName = lastName;
            this.Email = email;
            this.Phone = phone;
            this.Address = address;
            this.DateOfBirth = dateOfBirth;
            this.CountryID = countryID;
            this.ImagePath = imagePath;

            _Mode = enMode.Update;
        }

        public static clsContact Find(int id)
        {
            string firstName = "";
            string lastName = "";
            string email = "";
            string phone = "";
            string address = "";
            DateTime dateOfBirth = DateTime.Now;
            int countryID = 0;
            string imagePath = "";

            if (clsContactDataAccess.GetContactInfoByID(id, ref firstName, ref lastName, ref email, ref phone, ref address,
                ref dateOfBirth, ref countryID, ref imagePath))

                return new clsContact(id, firstName, lastName, email, phone, address, dateOfBirth, countryID, imagePath);
            else
                return null;

        }


        private bool _AddNewContact()
        {
            this.ID = clsContactDataAccess.AddNewContact(this.FirstName, this.LastName, this.Email, this.Phone,
                this.Address, this.DateOfBirth, this.CountryID, this.ImagePath);

            return this.ID != -1;
        }

        private bool _UpdateContect()
        {
            return clsContactDataAccess.UpdateContactByID(this.ID, this.FirstName, this.LastName, this.Email,
                this.Phone, this.Address, this.DateOfBirth, this.CountryID, this.ImagePath);
        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew: // add false section here
                    if (_AddNewContact())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;
                    

                case enMode.Update:
                    if (_UpdateContect())
                        return true;
                    else
                        return false;

                default:
                    return false;
            }

        }

        public static bool DeleteContactByID(int id)
        {
            return clsContactDataAccess.DeleteContactByID(id);
        }

        public static DataTable GetAllContacts()
        {
            return clsContactDataAccess.GetAllContacts();
        }

        public static bool Exists(int id)
        {
            return clsContactDataAccess.ContactExists(id);
        }

    }
}
