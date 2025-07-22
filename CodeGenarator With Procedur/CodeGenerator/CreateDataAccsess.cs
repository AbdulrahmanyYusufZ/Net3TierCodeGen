using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Xml.XPath;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace CodeGenerator
{
    internal class clsCreateDataAccsess
    {
        DataTable _dt { get; set; }
        string _TableName { get; set; }
        string _BaseTableName { get; set; }

        DataTable _dtCoulmnCheaked { get; set; }

        string MainDatatypeID { get; set; }

        // Name Class

        private string CreateNameClass()
        {
            string S1 = "";

            S1 += $"   public class cls{_TableName}DataLayer\r\n    " + "{";

            return S1;
        }

        public void BasicParameters(DataTable dt, string TableName, string BaseTableName, DataTable dtCoulmnCheaked)
        {
            _dt = dt;
            _TableName = TableName;
            _BaseTableName = BaseTableName;
            _dtCoulmnCheaked = dtCoulmnCheaked;

            foreach (DataRow RecordRow in dt.Rows)
            {
                MainDatatypeID = EditDataType( RecordRow[1].ToString());
                return;
            }
        }

        //   Name Funcation

        private string NameFunctionForHeader(string Name, string EndText = "")
        {
            return $"\r\n            public static {Name}{_TableName}{EndText}(";
        }

        //   Command

        private string CreateBaseCommandWithQuere()
        {
            string S1 = "";

            S1 += "\r            using( SqlCommand Command = new SqlCommand(quere, Connection))\n{";

            return S1;
        }

        //   Data Type
        private string EditDataType(string DataType)
        {
            string S1 = DataType.ToLower();


            switch (DataType)
            {
                case "datetime":
                    S1 = "DateTime";
                    break;

                case "date":
                    S1 = "DateTime";
                    break;

                case "nvarchar":
                    S1 = "string";
                    break;

                case "varchar":
                    S1 = "string";
                    break;

                case "tinyint":
                    S1 = "byte";
                    break;
                case "smallmoney":
                    S1 = "decimal";
                    break;
                case "smalldatetime":
                    S1 = "DateTime";
                    break;

                case "bit":
                    S1 = "Boolean";
                    break;

                case "smallint":
                    S1 = "Int16";
                    break;

                case "decimal":
                    S1 = "Decimal";
                    break;

                case "float":
                    S1 = "Double";
                    break;

                case "money":
                    S1 = "Decimal";
                    break;

             

            }
            return S1;
        }

        private string ZeroOrEmpty(string DataType)
        {
            string S1 = DataType;

            char Quotation = '"';
            switch (DataType)
            {
                case "datetime":
                    S1 = "null";
                    // S1 = " DateTime.MinValue";
                    break;

                case "date":
                    S1 = "null";
                    //  S1 = " DateTime.MinValue";
                    break;

                case "nvarchar":
                    S1 = "null";
                    // S1 = $"{Quotation}{Quotation}";
                    break;

                case "varchar":
                    S1 = "null";
                    // S1 = $"{Quotation}{Quotation}";
                    break;

                case "smallmoney":
                    S1 = "null";
                    //  S1 = "-1";
                    break;
                case "smalldatetime":
                    // S1 = " DateTime.MinValue";
                    S1 = "null";
                    break;
                case "bit":
                    S1 = "null";
                    //   S1 = "false";
                    break;
                default:
                    S1 = "null";
                    // S1 = "0";
                    break;
            }
            return S1;


        }

        private string To_String(string s1)
        {
            if (s1 == "date" || s1 == "datetime" || s1 == "smalldatetime")
            {
                return ".ToString()";
            }
            else
                return "";
        }
        private string CreateCommandPrametars(short Count)
        {
            string S1 = "";
            char Quotation = '"';
            char CerlyR = '{';
            char CerlyL = '}';

            //     S1 += CreateBaseCommandWithQuere();

            short Counter = Count;
            foreach (DataRow RecordRow in _dt.Rows)
            {
                if (Counter > 0)
                {
                    if (RecordRow[2].ToString() == "NO")
                    {

                        S1 += $"\n\r\n            Command.Parameters.AddWithValue({Quotation}@{RecordRow[0]}{Quotation}, {RecordRow[0]});";
                        if (Count == 10)
                        {
                            break;
                        }
                    }
                    else
                    {
                        S1 += $"\n\n\r\n            if  ({RecordRow[0]}{To_String(RecordRow[0].ToString())} != {ZeroOrEmpty(RecordRow[1].ToString())})\n            {CerlyR}\n             Command.Parameters.AddWithValue({Quotation}@{RecordRow[0]}{Quotation}, {RecordRow[0]});\n";
                        S1 += $"            {CerlyL}\n            else\n            {CerlyR}\n            Command.Parameters.AddWithValue({Quotation}@{RecordRow[0]}{Quotation}, System.DBNull.Value);\n            {CerlyL}";

                    }
                }
                Counter++;
            }
            return S1;
        }

        private string CommandForNonQueryQuere()
        {
            string S1 = "            ";
            char Quotation = '"';
            S1 += $"string quere = @{Quotation}Update   {_BaseTableName} \r\n                            Set ";

            S1 += WriteCoulmnName2(0);
            S1 += "\r\n                                " + WriteWhere(0);

            S1 += $"{Quotation};\n\n";

            return S1;
        }

        private string CommandForExecuteNonQuery()
        {
            return " object result = Command.ExecuteNonQuery();\r\n\r\n\r\n                       " +
                $" ID = ({MainDatatypeID})Command.Parameters[\"@NewPersonID\"].Value;\r\n\r\n                    ";
        }

        private string CommandForReader()
        {
            return "\r\n                using(SqlDataReader reader = Command.ExecuteReader())\n{\r\n";
        }

        private string CreateCodeForCommandReader()
        {
            string S1 = "";
            S1 += "\r\n\r\n                if (reader.Read())\r\n                {\r\n                        isFound = true;\r\n                       ";

            short Counter = 0;
            foreach (DataRow RecordRow in _dt.Rows)
            {
                if (Counter > 0)
                {
                    if (RecordRow[2].ToString() == "NO")
                    {
                        S1 += $"\n                        {RecordRow[0]} = " + $"({EditDataType(RecordRow[1].ToString())})" + $"reader[\"{RecordRow[0]}\"];";

                    }
                    else
                    {
                        S1 += $"\n                        if (reader[\"{RecordRow[0]}\"] != DBNull.Value)";

                        S1 += "\r\n                        { \r\n                            ";
                        S1 += $"{RecordRow[0]} = ({EditDataType(RecordRow[1].ToString())})reader[\"{RecordRow[0]}\"];\r\n";
                        S1 += "                        }";

                        S1 += " else\r\n                        {\r\n                            ";
                        S1 += $"{RecordRow[0]} = {ZeroOrEmpty(RecordRow[1].ToString())};";
                        S1 += "\r\n                        }";
                    }
                }
                Counter++;
            }

            S1 += "\r\n                }";


            S1 += " else\r\n                {\r\n                    isFound = false;\r\n                }\r\n\r\n                }\r\n\r\n";
            S1 += "\r\n\r\n";
            return S1;
        }

        private string CreateCodeForCommandReaderIsFound()
        {
            string S1 = "";

            S1 += "\n                isFound = reader.HasRows;\r\n\r\n                }";
            return S1;
        }

        private string CreateCodeForCommandReaderHasRows()
        {
            string S1 = "";
            S1 += "\r                if (reader.HasRows)\r\n                {\r\n                    dt.Load(reader);\r\n                }\r\n                }";
            return S1;
        }


        //   Prametars

        private string WriteRefrence(short Count)
        {
            if (Count != 0)
                return "ref ";
            else
                return "";
        }

        private string CreatePrametars(short Count)
        {
            string S1 = "";
            short CountRef = 0;
            short Counter = 0;
            foreach (DataRow RecordRow in _dt.Rows)
            {
                if (Count == 100)
                {
                    S1 += EditDataType(RecordRow[1].ToString()) + " " + RecordRow[0] + ", ";
                    break;
                }

                if (Count == 10 && Counter != 0)
                {
                    S1 += EditDataType(RecordRow[1].ToString()) + " " + RecordRow[0] + ", ";
                }

                if (Count == 20)
                {
                    S1 += WriteRefrence(CountRef) + EditDataType(RecordRow[1].ToString()) + " " + RecordRow[0] + ", ";
                    CountRef++;
                }
                if (Count == 30)
                {
                    S1 += EditDataType(RecordRow[1].ToString()) + " " + RecordRow[0] + ", ";

                }
                Counter++;
            }


            S1 = S1.Substring(0, S1.Length - 2);

            S1 += ")\n            {";

            return S1;
        }

        // Connection
        private string ConnectionNameAndDatatype(string DataType)
        {
            return $"\n            {DataType};\n\n            using( SqlConnection Connection = new SqlConnection" +
             "(clsDataAccessSettings.ConnectionString))\n{\n\n";

        }

        // Coulmn
        private string WriteCoulmnName1(short Count, string MarkCoomorequ, string Mark = "")
        {
            string S1 = "";


            short Counter = Count;
            foreach (DataRow RecordRow in _dt.Rows)
            {
                if (Counter > 0)
                {

                    S1 += Mark + RecordRow[0] + MarkCoomorequ;
                }
                Counter++;
            }
            S1 = S1.Substring(0, S1.Length - 2);

            S1 += " )";
            return S1;
        }

        private string WriteCoulmnName2(short Count)
        {
            string S1 = "";


            short Counter = Count;
            foreach (DataRow RecordRow in _dt.Rows)
            {
                if (Counter > 0)
                {

                    S1 += "\r\n                                " + RecordRow[0] + " = " + "@" + RecordRow[0] + ", ";
                }
                Counter++;
            }
            S1 = S1.Substring(0, S1.Length - 2);


            return S1;
        }

        // Where

        private string WriteWhere(short Count)
        {
            string S1 = "where ";

            short Counter = 0;
            foreach (DataRow RecordRow in _dt.Rows)
            {
                if (Counter == Count)
                {
                    S1 += RecordRow[0].ToString() + " = @" + RecordRow[0].ToString();
                }
                Counter++;
            }
            return S1;


        }


        private string WriteWhereForSearch(string CoulnmName)
        {
            string S1 = "";

            S1 += $"  Where {CoulnmName} like '' + @StartsWith + '%' ";

            return S1;
        }

        // Try Catch 
        private string CreatTryCatch(string DeffrentCommand, string ResultInCatch,
            string ReturnDataType, string CodeReader = "")
        {
            string S1 = "";

            S1 = "\n\n            try\r\n            {\r\n                Connection.Open();";
            S1 += $"\r\n                {DeffrentCommand}";
            S1 += CodeReader;
            S1 += "\r\n\r\n            }";

            S1 += "\n            catch (Exception ex)\r\n            {\r\n";
            S1 += $"                {ResultInCatch}";
            S1 += "\r\n            }\r\n            \r\n}\n}  ";
            S1 += $"          return {ReturnDataType};\n";
            S1 += "        }";


            return S1;
        }


        //   Add New 
        private string CreateHeaderAddNew()
        {

            string S1 = "";

            S1 = NameFunctionForHeader($"{MainDatatypeID} AddNew");

            S1 += CreatePrametars(10);

            return S1;
        }
        private string CreateQuereForAddNew()
        {
            string S1 = "            ";
            char Quotation = '"';
            S1 += $"string quere = @{Quotation}INSERT INTO {_BaseTableName} (";

            S1 += WriteCoulmnName1(0, ", ");
            S1 += "\n              VALUES (" + WriteCoulmnName1(0, ", ", "@") + ";" + "\n              SELECT SCOPE_IDENTITY();";

            S1 += $"{Quotation};\n\n";


            return S1;
        }
        public string AddNew()
        {

            string S1 = "";

            S1 += CreateHeaderAddNew();

            S1 += ConnectionNameAndDatatype($"{MainDatatypeID} ID = -1");

            //S1 +=  CreateQuereForAddNew();

            //   S1 += CreateBaseCommandWithQuere(); if All function same , will edit this function 
            char Con = '"';
            S1 += $"\r            using( SqlCommand Command = new SqlCommand({Con}SP_AddNew{_TableName}{Con}," +
                " Connection))" +
                "\n{\r\n                    Command.CommandType = CommandType.StoredProcedure;";


            S1 += CreateCommandPrametars(0);
            S1 += $"\n SqlParameter outputIdParam = new SqlParameter(\"@New{_TableName}ID\", SqlDbType.Int)\r\n  " +
                "                  {\r\n                        Direction = ParameterDirection.Output\r\n                    };\r\n                    Command.Parameters.Add(outputIdParam);";
            S1 += CreatTryCatch(CommandForExecuteNonQuery(), "", "ID");


            return S1;
        }

        // UpDate 
        private string CreateHeaderUpDate()
        {
            string S1 = "";

            S1 = NameFunctionForHeader("bool UpDate");

            S1 += CreatePrametars(30);

            return S1;
        }
        private string CommandUpDateAndDelete()
        {
            return "\r\n                rowsAffected = Command.ExecuteNonQuery();\r\n";
        }
        private string Update()
        {
            string S1 = "";

            S1 += CreateHeaderUpDate();

            S1 += ConnectionNameAndDatatype("int rowsAffected = 0");

            //    S1 += CommandForNonQueryQuere();


            //  S1 += CreateBaseCommandWithQuere();

            S1 += $"\r             using (SqlCommand Command = new SqlCommand(\"SP_Update{_TableName}\", Connection))" +
                "\n{\r\n                    Command.CommandType = CommandType.StoredProcedure;";

            S1 += CreateCommandPrametars(1);

            S1 += CreatTryCatch(CommandUpDateAndDelete(), "return false;", "(rowsAffected > 0);");

            return S1;
        }

        // Delete

        private string CreateHeaderDelete()
        {
            string S1 = "";

            S1 = NameFunctionForHeader("bool Delete");

            S1 += CreatePrametars(100);

            return S1;
        }
        private string CreateQuereForDelete()
        {
            string S1 = "            ";
            char Quotation = '"';


            S1 += $"string quere = @{Quotation}DELETE   {_BaseTableName} ";


            S1 += WriteWhere(0);

            S1 += $"{Quotation};\n\n";

            return S1;
        }
        private string Delete()
        {
            //string S1 = "";

            //S1 += CreateHeaderDelete();

            //S1 += ConnectionNameAndDatatype("int rowsAffected = 0");

            //S1 += CreateQuereForDelete();
            //S1 += CreateBaseCommandWithQuere();
            //S1 += CreateCommandPrametars(10);

            //S1 += CreatTryCatch(CommandUpDateAndDelete(), "", "(rowsAffected > 0);");

            string S1 = "";

            S1 += CreateHeaderDelete();

            S1 += ConnectionNameAndDatatype("bool isFound = false");

        
            string DataTypesql = "";
            foreach (DataRow RecordRow in _dt.Rows)
            {
                DataTypesql = RecordRow[1].ToString();

                break;
            }
            S1 += _CommandForIsExsits(DataTypesql, $"SP_Delete{_TableName}", $"{_TableName}ID");
            return S1;

        }


        // Find

        private string CreateHeaderForFind()
        {
            string S1 = "";

            S1 = NameFunctionForHeader("bool FindByID");

            S1 += CreatePrametars(20);

            return S1;
        }
        private string CreateQuereForFind()
        {
            string S1 = "            ";
            char Quotation = '"';


            S1 += $"string quere = {Quotation}SELECT * FROM  {_BaseTableName} ";

            S1 += WriteWhere(0);

            S1 += $"{Quotation};\n\n";

            return S1;
        }

        private string _HandleDatatypeNameForSqlCapitalHeaders(string Datatype)
        {
            string sqlDataType = Datatype.ToLower();


            switch (sqlDataType)
            {
                case "bit":
                    return "Bit";

                case "tinyint":
                    return "TinyInt";

                case "smallint":
                    return "SmallInt";

                case "int":
                    return "Int";

                case "bigint":
                    return "BigInt";

                case "decimal":
                    return "Decimal";

                case "smallmoney":
                    return "SmallMoney";

                case "money":
                    return "Money";

                case "float":
                    return "Float";

                case "real":
                    return "Real";

                case "date":
                    return "Date";

                case "time":
                    return "Time";

                case "datetime":
                    return "DatTime";

                case "datetime2":
                    return "DateTime2";

                case "smalldatetime":
                    return "SmallDateTime";

                case "datetimeoffset":
                    return "DateTimeOfFset";

                case "char":
                    return "Char";

                case "varchar":
                    return "VarChar";

                case "text":
                    return "Text";

                case "nvarchar":
                    return "NVarChar";

                case "ntext":
                    return "NText";
                default:
                    return sqlDataType;
            }
        }
        private string _HandleDatatypeNameForSqlifIsStringOrno(string Datatype,string CoulnmName)
        {
            switch (Datatype)
            {
                case "bit":
                    return $"Convert.ToBoolean(  {CoulnmName}Param.Value) : false;\r\n            ";
                                                            
                case "date":                                
                    return $" Convert.ToDateTime({CoulnmName}Param.Value) : DateTime.MinValue;\r\n            ";
                                                            
                case "time":                                
                    return $" Convert.ToDateTime({CoulnmName}Param.Value) : DateTime.MinValue;\r\n            ";
                                                            
                case "datetime":                            
                    return $" Convert.ToDateTime({CoulnmName}Param.Value) : DateTime.MinValue;\r\n            ;";
                                                            
                case "datetime2":                           
                    return $" Convert.ToDateTime({CoulnmName}Param.Value) : DateTime.MinValue;\r\n            ";
                                                            
                case "smalldatetime":                       
                    return $" Convert.ToDateTime({CoulnmName}Param.Value) : DateTime.MinValue;\r\n            ";
                                                            
                case "datetimeoffset":                      
                    return $" Convert.ToDateTime({CoulnmName}Param.Value) : DateTime.MinValue;\r\n            ";
                                                            
                case "char":
                    return $" {CoulnmName}Param.Value.ToString() : null;\r\n            ";

                case "varchar":
                    return $" {CoulnmName}Param.Value.ToString() : null;\r\n            ";

                case "text":
                    return $" {CoulnmName}Param.Value.ToString() : null;\r\n            ";

                case "nvarchar":
                    return $" {CoulnmName}Param.Value.ToString() : null;\r\n            "; 

                case "ntext":
                    return $" {CoulnmName}Param.Value.ToString() : null;\r\n            ";
                case "int":

                    return $" Convert.ToInt32({CoulnmName}Param.Value) : 0;";
                case "smallint":

                    return $" Convert.ToInt16({CoulnmName}Param.Value) : 0;";
                case "tinyint":

                    return $" Convert.ToByte({CoulnmName}Param.Value) : (byte)0;";

                case "money":
                    return $"  (decimal)SalaryParam.Value : 0m;";

                default:
                    return Datatype;
            }
        }

        private string CommadForFind()
        {
            string S1 = "";
            short SkipID =0;
            foreach (DataRow RecordRow in _dt.Rows)
            {
                if(SkipID ==0)
                {
                    SkipID = 1;
                    continue;
                }
             
                if (RecordRow[3].ToString() != "")
                {
                    S1 += $"                SqlParameter {RecordRow[0]}Param = Command.Parameters.Add(" +
                        $"\"@{RecordRow[0]}\", SqlDbType.{_HandleDatatypeNameForSqlCapitalHeaders(RecordRow[1].ToString())}, {RecordRow[3]});";
                    S1 += $"\r\n                {RecordRow[0]}Param.Direction = ParameterDirection.Output;\r\n\r\n                ";
                }
                else
                {
                    S1 += $"                SqlParameter {RecordRow[0]}Param = Command.Parameters.Add(" +
                         $"\"@{RecordRow[0]}\", SqlDbType.{_HandleDatatypeNameForSqlCapitalHeaders(RecordRow[1].ToString())});";
                    S1 += $"\r\n                {RecordRow[0]}Param.Direction = ParameterDirection.Output;\r\n\r\n                ";
                }

            }
            S1 += " Command.ExecuteNonQuery();\r\n\r\n            ";
            SkipID = 0;
            foreach (DataRow RecordRow in _dt.Rows)
            {
                if (SkipID == 0)
                {
                    SkipID = 1;
                    continue;
                }
               
                S1 += $"{RecordRow[0]} = {RecordRow[0]}Param.Value !=  DBNull.Value ? " +
                    $" {_HandleDatatypeNameForSqlifIsStringOrno(RecordRow[1].ToString(), RecordRow[0].ToString())}\r\n";

            }
            S1 += "isFound = true;\r\n                    }\r\n                    catch (Exception ex)\r\n                    {\r\n                        isFound = false;\r\n                    }\r\n\r\n                }\r\n            }\r\n            return isFound;\r\n        }";
                return S1;
        }

        // Has only find fun 
        private string CreatTryCatchAndFindIsCode(string DeffrentCommand, string ResultInCatch,
           string ReturnDataType, string CodeReader = "")
        {
            string S1 = "";

            S1 = "\n\n            try\r\n            {\r\n                Connection.Open();";
            S1 += $"\r\n                {DeffrentCommand}";
            S1 += CodeReader;
            S1 += "\r\n\r\n            }";

            S1 += "\n            catch (Exception ex)\r\n            {\r\n";
            S1 += $"                {ResultInCatch}";
            S1 += "\r\n            }\r\n            \r\n}\n}  ";
            S1 += $"          return {ReturnDataType};\n";
            S1 += "        }";


            return S1;
        }

        private string Find()
        {
            string S1 = "";

            S1 += CreateHeaderForFind();

            S1 += ConnectionNameAndDatatype("bool isFound = false");

            //  S1 += CreateQuereForFind();

            char Con = '"';
            S1 += $"\r            using( SqlCommand Command = new SqlCommand({Con}SP_FindBy{_TableName}ID{Con}," +
                " Connection))" +
                "\n{\r\n                    Command.CommandType = CommandType.StoredProcedure;";

            //  S1 += CreateBaseCommandWithQuere();
             S1 += CreateCommandPrametars(10);
            S1 += "\r\n                    try\r\n                    {\r\n                        Connection.Open();\r\n\r\n";
            S1 += CommadForFind();
            //   S1 += CreatTryCatch(CommandForReader(), "isFound = false;", "isFound;", CreateCodeForCommandReader());
            //    S1 += CreatTryCatchAndFindsCode()
            return S1;
        }

        // Is Exsit
        private string CreateHeaderForIsExsit()
        {
            string S1 = "";

            S1 = NameFunctionForHeader($"bool Is", "Exist");

            S1 += CreatePrametars(100);

            return S1;
        }
        private string CreateQuereForIsExsit()
        {
            string S1 = "            ";
            char Quotation = '"';


            S1 += $"string quere = {Quotation}SELECT Top 1 Found = 1 FROM  {_BaseTableName} ";

            S1 += WriteWhere(0);

            S1 += $"{Quotation};\n\n";

            return S1;
        }

        private string _CommandForIsExsits(string DataTypesql,string HeaderNameProcedure,string NameCoulnm)
        {
            string S1 = "";
            char Con = '"';
            S1 += $"\r            using( SqlCommand Command = new SqlCommand({Con}{HeaderNameProcedure}{Con}," +
                " Connection))" +
                "\n{\r\n                    Command.CommandType = CommandType.StoredProcedure;";


            S1 +=  $"Command.Parameters.AddWithValue(\"@{NameCoulnm}\", (object){NameCoulnm}?? DBNull.Value);\r\n\r\n     " +
                $"                   SqlParameter returnParameter = new SqlParameter(\"@ReturnVal\", SqlDbType.{_HandleDatatypeNameForSqlCapitalHeaders(DataTypesql)})\r\n   " +
                "              " +
                "       {\r\n           " +
                "                 Direction = ParameterDirection.ReturnValue\r\n     " +
                "                   };\r\n\r\n        " +
                "                Command.Parameters.Add(returnParameter);\r\n       " +
                "             try\r\n                    {\r\n                        Connection.Open();\r\n        " +
                "                Command.ExecuteNonQuery();\r\n\r\n            " +
                "             isFound = (int)returnParameter.Value == 1;\r\n          " +
                "          }\r\n                    catch (Exception ex)\r\n           " +
                "         {\r\n                        return false;\r\n        " +
                "            }\r\n\r\n                }\r\n                }\r\n\r\n     " +
                "      \r\n\r\n            return isFound;\r\n        }";
            return S1;
        }
        private string IsExsit()
        {
            string S1 = "";

            S1 += CreateHeaderForIsExsit();

            S1 += ConnectionNameAndDatatype("bool isFound = false");

            //   S1 += CreateQuereForIsExsit();
          


            //  S1 += CreateBaseCommandWithQuere();
            //  S1 += CreateCommandPrametars(10);

            // S1 += CreatTryCatch(CommandForReader(), "isFound = false;", "isFound;", CreateCodeForCommandReaderIsFound());
            string DataTypesql = "";
            foreach (DataRow RecordRow in _dt.Rows)
            {
                DataTypesql = RecordRow[1].ToString();

                break;
            }
            S1 += _CommandForIsExsits(DataTypesql,$"SP_Is{_TableName}Exists",$"{ _TableName}ID");
            return S1;
        }

        //Sellect All

        private string CreateHeaderForSelectAll()
        {
            string S1 = "";

            S1 = NameFunctionForHeader("DataTable All");

            S1 += ")\n            {\n";

            return S1;
        }

        private string CreateQuereForSelectAll()
        {
            string S1 = "            ";
            char Quotation = '"';


            S1 += $"string quere = {Quotation}SELECT * FROM  {_BaseTableName}";


            S1 += $"{Quotation};\n\n";

            return S1;
        }

        private string SellectAll(string StoredProcedureName)
        {
            string S1 = "";


            //   S1 += ConnectionNameAndDatatype("DataTable dt = new DataTable()");


            S1 += "\r\n            DataTable dataTable = new DataTable();\r\n\r\n            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))\r\n            {\r\n               " +
                $" using (SqlCommand command = new SqlCommand(\"SP_GetAll{StoredProcedureName}\", Connection))\r\n  " +
                "              {\r\n                    command.CommandType = CommandType.StoredProcedure;\r\n\r\n                    try\r\n                    {\r\n                        Connection.Open();\r\n\r\n                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))\r\n                        {\r\n                            adapter.Fill(dataTable);\r\n                        }\r\n                    }\r\n                    catch (Exception ex)\r\n                    {\r\n                    }\r\n                }\r\n            }\r\n\r\n            return dataTable;\r\n        }";

          //  S1 += CreateQuereForSelectAll();

            // S1 += CreateBaseCommandWithQuere();

            // S1 += CreatTryCatch(CommandForReader(), "return null;", "dt", CreateCodeForCommandReaderHasRows());

            return S1;
        }


        private string SellectAllPure()
        {
            string S1 = "";

            S1 += CreateHeaderForSelectAll();
            S1 += SellectAll(_BaseTableName);
            return S1;
        }

        // Get All By Search 

        private string CreateHeaderForSearchBy(string EndName)
        {
            string S1 = "";

            S1 = NameFunctionForHeader("DataTable All", $"By{EndName}");
            S1 += "string StartsWith";

            S1 += ")\n            {\n";

            return S1;
        }

        private string CreateQuereForSearchBy(DataRow dtRow)
        {
            string S1 = "            ";
            char Quotation = '"';


            S1 += $"string quere = {Quotation}SELECT * FROM  {_BaseTableName} ";

            S1 += WriteWhereForSearch(dtRow[0].ToString());


            S1 += $"{Quotation};\n\n";

            return S1;
        }

        /// date

        private string CreateBetwwenDate(DataRow dtRow)
        {
            string S1 = "";

            S1 += $"      public static DataTable Get{_TableName}InDate(string Date)\r\n        {{\r\n\r\n            DataTable dt = new DataTable();\r\n\r\n            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);\r\n\r\n\r\n          \r\n            string Quere = \"SELECT * From {_BaseTableName} Where {dtRow[0]} = @Date \";\r\n         \r\n            SqlCommand Command = new SqlCommand(Quere, Connection);\r\n            Command.Parameters.AddWithValue(\"@Date\", Date);\r\n            try\r\n            {{\r\n                Connection.Open();\r\n                SqlDataReader reader = Command.ExecuteReader();\r\n\r\n                if (reader.HasRows)\r\n                {{\r\n                    dt.Load(reader);\r\n                }}\r\n                reader.Close();\r\n            }}\r\n            catch (Exception ex)\r\n            {{\r\n                return null;\r\n\r\n            }}\r\n            finally\r\n            {{\r\n                Connection.Close();\r\n            }}\r\n\r\n            return dt;\r\n\r\n        }}";

            return S1;
        }

        private string SearchBy(DataRow dtRow)
        {

            string S1 = "";

            S1 += CreateHeaderForSearchBy(dtRow[0].ToString());

            S1 += ConnectionNameAndDatatype("DataTable dt = new DataTable()");

            S1 += CreateQuereForSearchBy(dtRow);

            S1 += CreateBaseCommandWithQuere();

            S1 += " Command.Parameters.AddWithValue(\"@StartsWith\", StartsWith);";

            S1 += CreatTryCatch(CommandForReader(), "return null;", "dt", CreateCodeForCommandReaderHasRows());

            return S1;


        }

        private string AllSearch()
        {
            string S1 = "";

            if (_dtCoulmnCheaked == null)
                return "";


            foreach (DataRow item in _dtCoulmnCheaked.Rows)
            {
                //if (EditDataType(item[1].ToString()) == "DateTime")
                //    S1 += CreateBetwwenDate(item);

                //else
                //   S1 += SearchBy(item);
                //S1 += "\r\n";
                S1 += CreateHeaderForSearchBy(item[0].ToString());
                S1 += SellectAll( (_BaseTableName + "By"+ item[0].ToString() ));
            }

            return S1;
        }

        // Is Exsits For Coulnm

        private string CreateHeaderForIsExsitForCoulnm(DataRow dtRow)
        {
            string S1 = "";

            S1 = NameFunctionForHeader("bool ISExists", $"By{dtRow[0].ToString()}");

            S1 += $"{EditDataType(dtRow[1].ToString())} {dtRow[0].ToString()}";

            S1 += ")\n            {";
            return S1;
        }

        private string CreateQuereForSearchByIsExsitsCoulnm(DataRow dtRow)
        {
            string S1 = "            ";
            char Quotation = '"';


            S1 += $"string quere = {Quotation}select Top 1 Found = 1 from  {_BaseTableName} ";

            S1 += $"where {dtRow[0]} = @{dtRow[0]}";

            S1 += $"{Quotation};\n\n";

            return S1;
        }

        private string CreateCommandIsExsitsCoulnm(DataRow dtRow)
        {
            string S1 = "";
            char Quotation = '"';

            S1 += CreateBaseCommandWithQuere();

            S1 += $"\n\r\n            Command.Parameters.AddWithValue(@{Quotation}{dtRow[0]}{Quotation}, {dtRow[0]});";

            return S1;
        }
        private string ExsitsForCoulnm(DataRow dtRow)
        {

            string S1 = "";

            S1 += CreateHeaderForIsExsitForCoulnm(dtRow);

            S1 += ConnectionNameAndDatatype("bool isFound = false");

            //  S1 += CreateQuereForSearchByIsExsitsCoulnm(dtRow);

            //  S1 += CreateCommandIsExsitsCoulnm(dtRow);

            //  S1 += CreatTryCatch(CommandForReader(), "isFound = false;", "isFound;", CreateCodeForCommandReaderIsFound());

     
            S1 += _CommandForIsExsits(dtRow[1].ToString(), $"SP_Is{_TableName}ExistsBy{dtRow[0].ToString()}", $"{dtRow[0].ToString()}");

            return S1;

        }
        private string AllExsitsForCoulnm()
        {
            string S1 = "";

            if (_dtCoulmnCheaked == null)
                return "";


            foreach (DataRow item in _dtCoulmnCheaked.Rows)
            {
                if (EditDataType(item[1].ToString()) == "DateTime")
                { item[1] = "nvarchar"; }

                S1 += ExsitsForCoulnm(item);
                S1 += "\r\n";
            }

            return S1;
        }

        // All Funcation

        public string AllFunctionForDataAccsess()
        {
            string Empty = "\r\n";
            return CreateNameClass() + AddNew() + Empty + Update() + Empty + Delete() + Empty +
                     Find() + Empty + IsExsit() + Empty + SellectAllPure() + Empty + AllSearch()
                    + Empty + AllExsitsForCoulnm()
                     + "\n\n    }";
          
        }
    }
}

