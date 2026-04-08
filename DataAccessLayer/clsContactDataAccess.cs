using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class clsContactDataAccess
    {

        public static bool GetContactInfoByID(int id, ref string firstName, ref string lastName,
            ref string email, ref string phone, ref string address, ref DateTime dateOfBirth,
            ref int countryID, ref string imagePath)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSittings.ConnectionString);

            string query = @"select * from Contacts where ContactID = @id";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    firstName = (string)reader["FirstName"];
                    lastName = (string)reader["LastName"];
                    email = (string)reader["Email"];
                    phone = (string)reader["Phone"];
                    address = (string)reader["Address"];
                    dateOfBirth = (DateTime)reader["DateOfBirth"];
                    countryID = (int)reader["CountryID"];
                    //imagePath = (string)reader["ImagePath"];

                    if (reader["ImagePath"] != System.DBNull.Value)
                        imagePath = (string)reader["ImagePath"];
                    else
                        imagePath = "";
                }
                else
                {
                    isFound = false;
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                // log : write all errors in here
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static int AddNewContact(string firstName, string lastName,
            string email, string phone, string address, DateTime dateOfBirth,
            int countryID, string imagePath)
        {
            int contactID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSittings.ConnectionString);

            string query = @"insert into Contacts(FirstName, LastName, Email, Phone, Address, DateOfBirth, CountryID, ImagePath)
                            values (@firstName, @lastName, @email, @phone, @address, @dateOfBirth, @countryID, @imagePath);
                            select SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@firstName", firstName);
            command.Parameters.AddWithValue("@lastName", lastName);
            command.Parameters.AddWithValue("@email", email);
            command.Parameters.AddWithValue("@phone", phone);
            command.Parameters.AddWithValue("@address", address);
            command.Parameters.AddWithValue("@dateOfBirth", dateOfBirth);
            command.Parameters.AddWithValue("@countryID", countryID);

            if (imagePath != "")
                command.Parameters.AddWithValue("@imagePath", imagePath);
            else
                command.Parameters.AddWithValue("@imagePath", System.DBNull.Value);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    contactID = insertedID;
                }
                else
                {
                    contactID = -1;
                }
            }
            catch (Exception ex)
            {
                // log: save error in some where
                contactID = -1;
            }
            finally
            {
                connection.Close();
            }

            return contactID;
        }

        public static bool UpdateContactByID(int id, string firstName, string lastName,
            string email, string phone, string address, DateTime dateOfBirth,
            int countryID, string imagePath)
        {
            int affectedRow = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSittings.ConnectionString);

            string query = @"UPDATE Contacts
                            SET FirstName = @firstName,
                                LastName = @lastName,
                                Email = @email,
                                Phone = @phone,
                                Address = @address,
                                DateOfBirth = @dateOfBirth,
                                CountryID = @countryID,
                                ImagePath = @imagePath
                            WHERE ContactID = @id";

            SqlCommand command = new SqlCommand(query, connection);
            
            command.Parameters.AddWithValue("@id", id);
            command.Parameters.AddWithValue("@firstName", firstName);
            command.Parameters.AddWithValue("@lastName", lastName);
            command.Parameters.AddWithValue("@email", email);
            command.Parameters.AddWithValue("@phone", phone);
            command.Parameters.AddWithValue("@address", address);
            command.Parameters.AddWithValue("@dateOfBirth", dateOfBirth);
            command.Parameters.AddWithValue("@countryID", countryID);
            if (imagePath != "")
                command.Parameters.AddWithValue("@imagePath", imagePath);
            else
                command.Parameters.AddWithValue("@imagePath", System.DBNull.Value);

            try
            {
                connection.Open();

                affectedRow = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                affectedRow = 0;
            }
            finally
            {
                connection.Close();
            }

            return (affectedRow > 0);
        }

        public static bool DeleteContactByID(int id)
        {
            int affectedRow = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSittings.ConnectionString);

            string query = "delete from Contacts where ContactID = @id";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            try
            {
                connection.Open();

                affectedRow = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                affectedRow = 0;
            }
            finally
            {
                connection.Close();
            }

            return (affectedRow > 0);
        }

        public static DataTable GetAllContacts()
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSittings.ConnectionString);

            string query = "select * from Contacts";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                else
                {
                    dt = null;
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                //
                dt = null;
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }

        public static bool ContactExists(int id)
        {
            object result = null;

            SqlConnection connection = new SqlConnection(clsDataAccessSittings.ConnectionString);

            string query = "select 1 from Contacts where ContactID = @id";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            try
            {
                connection.Open();

                result = command.ExecuteScalar();

            }
            catch (Exception ex)
            {
                // log: write errors
                result = null;
            }
            finally
            {
                connection.Close();
            }

            return (result != null);
        }

    }
}
