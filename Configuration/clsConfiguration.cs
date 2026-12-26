using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;

namespace BMS.Configuration
{
    internal class clsConfiguration
    {
        string configfile;
        string Servername;
        string Username;
        string Password;
        string DatabaseName;

        clsFunction.IniFile configIni;

        public clsConfiguration(string configfilepath) {
            this.configfile = configfilepath;
                }
        public string servername(string servername)
        {
            return this.Servername = servername;
        }
        public string databasename(string databasename)
        {
            return this.DatabaseName = databasename;
        }
        public string username(string username)
        {
            return this.Username = username;
        }
        public string password(string password)
        {
            return this.Password = password; 
        }

        public void saveSettings()
        {
            configIni = new clsFunction.IniFile(this.configfile);
            configIni.Write("Database", "Servername", this.Servername);
            configIni.Write("Database", "Databasename", this.DatabaseName);
            configIni.Write("Database", "Username", this.Username);
            configIni.Write("Database", "Password", this.Password);

            MessageBox.Show("Configuration Saved");

        }
        public void writeSetting(string SectionValue,string KeyValue,string strValue)
        {
            try
            {
                clsFunction.IniFile ini = new clsFunction.IniFile(this.configfile);
                ini.Write(SectionValue, KeyValue, strValue);
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        public string readSetting(string SectionValue, string KeyValue)
        {
            string strValue = string.Empty;
            try
            {
                clsFunction.IniFile ini = new clsFunction.IniFile(this.configfile);
                strValue = ini.Read(SectionValue, KeyValue);
            }
            catch (Exception ex)
            {

            }
            return strValue;
        }
    }
}
