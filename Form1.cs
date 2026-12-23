using BMS.clsFunction;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BMS
{
    public partial class Form1 : Form
    {
        string configpath;
        clsDatabase dbase;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            tbUsername.Text = tbPassword.Text = string.Empty;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
           DialogResult drClose =  MessageBox.Show("Are you sure you want to close the application?", "Close Application",MessageBoxButtons.YesNo);
            if (drClose == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if(tssDBStatus.Text == "Disconnected")
            {
                MessageBox.Show("Error: Please check your database connection", "Invalid Database connection", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }    

            clsLogin login = new clsLogin();
            if(!login.validateLogin(tbUsername.Text,tbPassword.Text))
            {
                MessageBox.Show("Error: Please check your input", "Invalid Access",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }

            dbase = new clsDatabase(configpath);
            
            if(!dbase.isDBConnected())
            {
                MessageBox.Show("Error: Please check your database settings", "Invalid Database setup", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if(!login.isLoginValid(configpath, tbUsername.Text, tbPassword.Text))
            {
                MessageBox.Show("Error: Please check your Username or Password", "Invalid User", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            MessageBox.Show("Valid User");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            configpath = Path.GetFullPath(Application.ExecutablePath.ToString()).Replace(".exe", ".ini");

            dbase = new clsDatabase(configpath);
            tssServername.Text = dbase.servername().ToString();

            CheckDBConnection();
           
        }
        private void CheckDBConnection()
        {
            if (dbase.isDBConnected())
            {
                tssDBStatus.Text = "Connected";
                return;
            }
            else
            {
                tssDBStatus.Text = "Disconnected";
            }
        }
        private void accessMeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Configuration.frmConfiguration frmConfig = new Configuration.frmConfiguration();
            frmConfig.configpath = configpath;
            frmConfig.ShowDialog();
            dbase = new clsDatabase(configpath);
            CheckDBConnection();
        }
    }
}
