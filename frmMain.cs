using BMS.Configuration;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BMS
{
    public partial class frmMain : Form
    {
        clsConfiguration config;
        public string configpath;
        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            config = new clsConfiguration(configpath);
            //Load Settings
            string ApplicationName = config.readSetting("SystemSettings", "ApplicationName").Trim();
            this.Text = string.IsNullOrEmpty(ApplicationName) ? "BMS":ApplicationName;
            //End here
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult drFormClose = MessageBox.Show("Are you sure you want to exit?", "Close Application?", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (drFormClose == DialogResult.No)
            {
                e.Cancel = true;
            }
            else
            {
                e.Cancel = false;
                Application.ExitThread();
                //Form1 frmLogin = new Form1();
                //frmLogin.userlogin = true;
                //frmLogin.ShowDialog();
            }
        }

        private void chartOfAccountsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Accounting.ChartOfAccounts coa = new Accounting.ChartOfAccounts();
            coa.MdiParent = this;
            coa.configpath = this.configpath;
            coa.Show();
        }
    }
}
