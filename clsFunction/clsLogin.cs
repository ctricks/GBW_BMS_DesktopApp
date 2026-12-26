using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using System.Data;
using BMS.Configuration;
using System.Diagnostics.Contracts;

namespace BMS.clsFunction
{
    internal class clsLogin
    {
        bool isValid;
        clsDatabase dbProc;
        public clsLogin() { 
            
        }
        public string getLastLogin(string iniPath)
        {
            clsConfiguration config = new clsConfiguration(iniPath);
            string result = string.Empty;
            
            if(config.readSetting("SystemSettings","RememberMe") == "Y")
                result = config.readSetting("SystemSettings", "LastLogin");
    
            return result;
        }
        public void setLastLogin(string username,string iniPath,bool RememberMe)
        {
            try
            {
                clsConfiguration config = new clsConfiguration(iniPath);
                config.writeSetting("SystemSettings", "LastLogin", username);
                config.writeSetting("SystemSettings", "LastAccess", DateTime.Now.ToString());
                config.writeSetting("SystemSettings", "RememberMe", RememberMe == true ? "Y":"N");
                if (!RememberMe)
                {
                    config.writeSetting("SystemSettings", "LastLogin", string.Empty);
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public bool validateLogin(string username, string password)
        {
            if(string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password)) { return false; }
            return true;
        }
        public bool isLoginValid(string configpath,string username, string password)
        {
            dbProc = new clsDatabase(configpath);

            if (!dbProc.isDBConnected())
            {
                MessageBox.Show("Error: Database is not connected. Contact your administrator","Database Connection Failed",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return false;
            }
            else
            {
                var parameters = new object[] { new SqlParameter("email", username)};

                DataTable dtResult = dbProc.ExecuteDataTable(UsernameValid().ToString(), parameters);
                if(dtResult.Rows.Count <= 0)
                {
                    return false;
                }
                //Check Password Hash here
                string PasswordStoredHash = dtResult.Rows[0]["password"].ToString();
                if(!isUsernameVerify(PasswordStoredHash,password))
                {
                    return false;
                }
                return true;
            }
        }
        //SQL Query here
        private string UsernameValid()
        {
            string SQLQuery = "Select * from users where email = @email";
            return SQLQuery;
        }
        private bool isUsernameVerify(string PasswordStoredHash, string PasswordInput)
        {
            //Verify Password Hash here
            return BCrypt.Net.BCrypt.Verify(PasswordInput, PasswordStoredHash);
        }
    }
}
