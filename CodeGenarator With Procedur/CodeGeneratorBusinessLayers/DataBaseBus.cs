using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using CodeGeneratorDataAccessLayer;

namespace CodeGeneratorBusinessLayers
{
    public class clsDatabase
    {
       static public DataTable GetAllDataBase()
        {
            return clsDatabaseData.GetAllDataBase();
        }

        public static DataTable GetAllTables(string DataBaseName) 
        {
            return clsDatabaseData.GetAllTable(DataBaseName);
        }

        public static DataTable GetTableInfo(string DataBaseName,string Table)
        {
            return clsDatabaseData.GetTableInfo(DataBaseName,Table);
        }
        public static DataTable GetCoulmnName(string DataBaseName, string Table)
        {
            return clsDatabaseData.GetCoulmnName(DataBaseName, Table);
        }
    }
}
