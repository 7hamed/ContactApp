using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class clsCountryDataAccess
    {

        public static bool GetCountryInfoByID(int id, ref string name, ref string code, ref string phoneCode)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSittings.ConnectionString);

            string query = "select * from Countries where CountryID = @id";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    if (reader["CountryName"] != DBNull.Value) name = (string)reader["CountryName"];
                    else name = "";

                    if (reader["Code"] != DBNull.Value) code = (string)reader["Code"];
                    else code = "";

                    if (reader["PhoneCode"] != DBNull.Value) phoneCode = (string)reader["PhoneCode"];
                    else phoneCode = "";
                }
                else
                    isFound = false;

                reader.Close();
            }
            catch (Exception ex)
            {
                // log : write the errors
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }


        public static int AddNewCountry(string name, string code, string phoneCode)
        {
            int countryID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSittings.ConnectionString);

            string query = @"insert into Countries(CountryName, Code, PhoneCode)
                            values (@name, @code, @phoneCode);
                            select SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);
            
            if (name != "") command.Parameters.AddWithValue("@name", name);
            else command.Parameters.AddWithValue("@name", DBNull.Value);

            if (code != "") command.Parameters.AddWithValue("@code", code);
            else command.Parameters.AddWithValue("@code", DBNull.Value);

            if (phoneCode != "") command.Parameters.AddWithValue("@phoneCode", phoneCode);
            else command.Parameters.AddWithValue("@phoneCode", DBNull.Value);

            try
                {
                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int insertedID))
                    {
                        countryID = insertedID;
                    }
                    else
                    {
                        countryID = -1;
                    }
                }
                catch (Exception ex)
                {
                    // log : write errors
                    countryID = -1;
                }
                finally
                {
                    connection.Close();
                }

            return countryID;
        }


        public static bool UpdateCountryByID(int id, string name, string code, string phoneCode)
        {
            int affectedRow = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSittings.ConnectionString);

            string query = @"update Countries
                            set CountryName = @name,
                                Code = @code,
                                PhoneCode = @phoneCode
                            where CountryID = @id";

            SqlCommand command = new SqlCommand(query, connection);
            
            command.Parameters.AddWithValue("@id", id);

            if (name != "") command.Parameters.AddWithValue("@name", name);
            else command.Parameters.AddWithValue("@name", DBNull.Value);

            if (code != "") command.Parameters.AddWithValue("@code", code);
            else command.Parameters.AddWithValue("@code", DBNull.Value);

            if (phoneCode != "") command.Parameters.AddWithValue("@phoneCode", phoneCode);
            else command.Parameters.AddWithValue("@phoneCode", DBNull.Value);

            try
            {
                connection.Open();

                affectedRow = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                // log : write errors
                affectedRow = 0;
            }
            finally
            {
                connection.Close();
            }

            return (affectedRow > 0);
        }


        public static bool DeleteCountryByID(int id)
        {
            int affectedRow = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSittings.ConnectionString);

            string query = @"delete from Countries
                            where CountryID = @id";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);
            
            try
            {
                connection.Open();

                affectedRow = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                // log : write errors
                affectedRow = 0;
            }
            finally
            {
                connection.Close();
            }

            return (affectedRow > 0);
        }


        public static bool CountryExists(int id)
        {
            object result = null;

            SqlConnection connection = new SqlConnection(clsDataAccessSittings.ConnectionString);

            string query = "select found = 1 from Countries where CountryID = @id";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            try
            {
                connection.Open();

                result = command.ExecuteScalar();
            }
            catch (Exception ex)
            {
                // log : write the errors
                result = null;
            }
            finally
            {
                connection.Close();
            }

            return (result != null);
        }


        public static bool GetCountryInfoByName(ref int id, string name, ref string code, ref string phoneCode)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSittings.ConnectionString);

            string query = "select * from Countries where CountryName = @name";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@name", name);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;

                    id = (int)reader["CountryID"];

                    if (reader["Code"] != DBNull.Value) code = (string)reader["Code"];
                    else code = "";

                    if (reader["PhoneCode"] != DBNull.Value) phoneCode = (string)reader["PhoneCode"];
                    else phoneCode = "";
                }
                else
                    isFound = false;

                reader.Close();
            }
            catch (Exception ex)
            {
                // log : write the errors
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static bool CountryExists(string name)
        {
            object result = null;

            SqlConnection connection = new SqlConnection(clsDataAccessSittings.ConnectionString);

            string query = "select found = 1 from Countries where CountryName = @name";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@name", name);

            try
            {
                connection.Open();

                result = command.ExecuteScalar();
            }
            catch (Exception ex)
            {
                // log : write the errors
                result = null;
            }
            finally
            {
                connection.Close();
            }

            return (result != null);
        }


        public static DataTable GetAllCountries()
        {
            DataTable dataTable = new DataTable();

            SqlConnection connection = new SqlConnection(clsDataAccessSittings.ConnectionString);

            string query = "select * from Countries order by CountryName";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dataTable.Load(reader);
                }
                else
                {
                    dataTable = null;
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                // log : write errors
                dataTable = null;
            }
            finally
            {
                connection.Close();
            }

            return dataTable;
        }

    }
}


/*
 *  1. find country by id [X]
 *  2. add new country [X]
 *  3. update country by id [X]
 *  4. delete country by id [X]
 *  4. exist country by id [X]
 *  5. find country by name [X]
 *  6. exists country by name [X]
 *  7. get all contries [X]
 * 
 */
