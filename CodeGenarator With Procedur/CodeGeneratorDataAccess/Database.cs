using CodeGeneratorDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CodeGeneratorDataAccessLayer
{
    public  class clsDatabaseData
    {
       public static DataTable GetAllDataBase()
        {

            DataTable dt = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString());

            string Quere =
"SELECT name FROM sys.databases";

            SqlCommand Command = new SqlCommand(Quere, Connection);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                return null;

            }
            finally
            {
                Connection.Close();
            }

            return dt;

        }
       public static DataTable GetAllTable(string DataBaseName)
       {

            DataTable dt = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString(DataBaseName));

            string Quere =
"SELECT TABLE_NAME  FROM INFORMATION_SCHEMA.TABLES";

            SqlCommand Command = new SqlCommand(Quere, Connection);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                return null;

            }
            finally
            {
                Connection.Close();
            }

            return dt;


        }
       public static DataTable GetTableInfo(string DataBaseName,string Table)
        {

            DataTable dt = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString(DataBaseName));

            string Quere =
"SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE ,CHARACTER_MAXIMUM_LENGTH\r\nFROM INFORMATION_SCHEMA.COLUMNS \r\nWHERE TABLE_NAME = @Table";

            SqlCommand Command = new SqlCommand(Quere, Connection);
            Command.Parameters.AddWithValue("@Table", Table);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                return null;

            }
            finally
            {
                Connection.Close();
            }

            return dt;


        }
       public static DataTable GetCoulmnName(string DataBaseName, string Table)
        {

            DataTable dt = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString(DataBaseName));

            string Quere = "SELECT COLUMN_NAME, DATA_TYPE    FROM INFORMATION_SCHEMA.COLUMNS Where TABLE_NAME = @Table";

            SqlCommand Command = new SqlCommand(Quere, Connection);
            Command.Parameters.AddWithValue("@Table", Table);

            try
            {
                Connection.Open();
                SqlDataReader reader = Command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                return null;

            }
            finally
            {
                Connection.Close();
            }

            return dt;
        }
    
    }
}
