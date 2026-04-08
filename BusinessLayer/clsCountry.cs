using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class clsCountry
    {

        public int ID { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string PhoneCode { get; set; }
        private enMode _Mode;

        public clsCountry()
        {
            _Mode = enMode.AddNew;

            this.ID = -1;
            this.Name = "";
            this.Code = "";
            this.PhoneCode = "";
            
        }

        private clsCountry(int id, string name, string code, string phoneCode)
        {
            _Mode = enMode.Update;

            this.ID = id;
            this.Name = name;
            this.Code = code;
            this.PhoneCode = phoneCode;
        }

        public static clsCountry Find(int id)
        {
            string countryName = "";
            string countryCode = "";
            string countryPhoneCode = "";

            if (clsCountryDataAccess.GetCountryInfoByID(id, ref countryName, ref countryCode, ref countryPhoneCode))
            {
                return new clsCountry(id, countryName, countryCode, countryPhoneCode);
            }
            else
            {
                return null;
            }
        }

        public static clsCountry Find(string countryName)
        {
            int id = -1;
            string countryCode = "";
            string countryPhoneCode = "";

            if (clsCountryDataAccess.GetCountryInfoByName(ref id, countryName, ref countryCode, ref countryPhoneCode))
            {
                return new clsCountry(id, countryName, countryCode, countryPhoneCode);
            }
            else
            {
                return null;
            }
        }

        public static bool Exists(int id)
        {
            return clsCountryDataAccess.CountryExists(id);
        }

        public static bool Exists(string countryName)
        {
            return clsCountryDataAccess.CountryExists(countryName);
        }

        private bool _AddNewCountry()
        {
            this.ID = clsCountryDataAccess.AddNewCountry(this.Name, this.Code, this.PhoneCode);

            return this.ID != -1;
        }

        private bool _UpdateCountry()
        {
            return clsCountryDataAccess.UpdateCountryByID(this.ID, this.Name, this.Code, this.PhoneCode);
        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    if (_AddNewCountry())
                    {
                        this._Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    if (_UpdateCountry())
                        return true;
                    else
                        return false;

                default:
                    return false;
            }
        }

        public static bool DeleteCountry(int id)
        {
            return clsCountryDataAccess.DeleteCountryByID(id);
        }

        public static DataTable GetAllCountries()
        {
            return clsCountryDataAccess.GetAllCountries();
        }

    }
}
