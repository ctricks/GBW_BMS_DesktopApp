using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace BMS.clsFunction
{
    internal class clsAccounting
    {
        clsDatabase dbfunc;
        public string myConfigPath;

        public DataTable dtGetReference(string StrQuery)
        {
            DataTable dt = new DataTable();
            try
            {
                dbfunc = new clsDatabase(myConfigPath);
                dt = dbfunc.ExecuteDataTableviaQuery(StrQuery);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message.ToString(),"Error retrieving Chart of Accounts Categories: ",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
            return dt;
        }

        public string SQL_getChartOfAccountsTab()
        {
            return "select * from [references] where Class = 'ChartOfAccounts_Category' and isActive = 1 order by ID asc";
        }
        public string SQL_getNormalAccounts()
        {
            return "select * from [references] where module = 'NormalType' and isActive = 1 order by ID asc";
        }
        public string SQL_getChartOfAccounts(int CategoryCode)
        {
            return "select c.id,c.AccountCode,c.AccountNameDescription as 'Sub-Account',n.Description as 'NormalBalance' from chart_of_account c\r\nleft join [references] r on c.AccountCategory = r.id\r\nleft join [references] n on c.NormalBalance = n.id\r\nwhere c.AccountCategory = "+ CategoryCode +" and c.isActive = 1 order by AccountCode asc";
        }

        public int insertNewAccount(int AccountType,decimal value, string text, string v)
        {
            string QueryStr = "INSERT INTO [chart_of_account] (AccountCode,AccountCategory,AccountNameDescription,NormalBalance) VALUES (@AccountCode, @AccountCategory, @AccountNameDescription, @NormalBalance)";
            var parameters = new object[] { new SqlParameter("AccountCode", value), new SqlParameter("AccountCategory", AccountType), new SqlParameter("AccountNameDescription", text), new SqlParameter("NormalBalance", v) };
            int Result = dbfunc.ExecuteNonQuery(QueryStr, parameters);
            return Result;
        }
    }
}
