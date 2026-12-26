using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BMS.clsFunction
{
    internal class clsDatabase
    {
        string Servername;
        string Username;
        string Password;
        string DatabaseName;
        string ConnString;

        SqlConnection sconn;

        //Notes for access
        //string hashString = "$2a$12$wbWwLmYmICAZJT/CI/T8I.cOvSllAeGLu1kFnW5T5avlYG9FTj3wS";
        //string test = BCrypt.Net.BCrypt.HashPassword("GBW@2027",workFactor: 12);
        //bool isValid = BCrypt.Net.BCrypt.Verify("GBW@2027",hashString);

        public clsDatabase() {
            
        }
        public string servername()
        {
            return this.Servername;
        }
        public string databasename()
        {
            return this.DatabaseName;
        }
        public string username()
        {
            return this.Username;
        }
        public string password()
        {
            return this.Password;
        }
        public string MyConnString()
        {
            ConnString = "Server = " + this.Servername + "; Database = " + this.DatabaseName + "; User Id = " + this.Username + "; Password = " + this.Password + ";TrustServerCertificate=True;";
            return ConnString;
        }
        public clsDatabase(string configpath) {
        
            clsFunction.IniFile iniF = new IniFile(configpath);
            Servername = (iniF.Read("Database", "Server"));
            DatabaseName = (iniF.Read("Database", "DatabaseName"));
            Username = (iniF.Read("Database", "User"));
            Password = (iniF.Read("Database", "Password"));

            MyConnString();

        }

        public clsDatabase(string servername,string databasename,string username,string password)
        {
            Servername = servername;
            DatabaseName = databasename;
            Username = username;
            Password = password;
        }

        public bool isDBConnected()
        {
            try
            {
                using (sconn = new SqlConnection(MyConnString()))
                {
                    sconn.Open();
                    if (sconn.State == System.Data.ConnectionState.Open)
                        return true;
                }
                return false;
            }
            catch(Exception e) 
            {
                MessageBox.Show("Error:" + e.Message.ToString(), "Exception Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        // SQL HELPER FUNCTIONS

        public int ExecuteNonQuery(string commandText, params object[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(ConnString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(commandText, conn))
                {
                    foreach (var p in parameters) cmd.Parameters.Add(p);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public DataTable ExecuteDataTableviaQuery(string commandText)
        {
            DataTable resultTable = new DataTable();
            using (var conn = new SqlConnection(ConnString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(commandText, conn))
                {
                    using (var da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(resultTable);
                    }
                }
            }
            return resultTable;
        }

        public DataTable ExecuteDataTable(string commandText, params object[] parameters)
        {
            DataTable resultTable = new DataTable();
            using (var conn = new SqlConnection(ConnString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(commandText, conn))
                {
                    foreach (var p in parameters) cmd.Parameters.Add(p);
                    using (var da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(resultTable);
                    }
                        return resultTable;
                }
            }
        }
    }
}
