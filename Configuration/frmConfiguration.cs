using BMS.clsFunction;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BMS.Configuration
{
    public partial class frmConfiguration : Form
    {
        public string configpath;
        clsDatabase dbase;
        public frmConfiguration()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult drSave = MessageBox.Show("Are you sure you want to save this settings?", "Save Configuration", MessageBoxButtons.YesNo);
            if (drSave.Equals(DialogResult.Yes))
            {
                clsConfiguration config = new clsConfiguration(configpath);
                config.servername(tbServerName.Text);
                config.databasename(tbDatabaseName.Text);
                config.username(tbUsername.Text);
                config.password(tbPassword.Text);
                config.saveSettings();
            }
        }

        private void frmConfiguration_Load(object sender, EventArgs e)
        {
            dbase = new clsDatabase(configpath);

            tbServerName.Text = dbase.servername().ToString();
            tbDatabaseName.Text = dbase.databasename().ToString();
            tbUsername.Text = dbase.username().ToString();
            tbPassword.Text = dbase.password().ToString();

            TestConnection();
        }

        private void btnTestConnection_Click(object sender, EventArgs e)
        {
            TestConnection();
            MessageBox.Show("Database Status: " + lblDBStatus.Text, "Test Connection Status", MessageBoxButtons.OK, MessageBoxIcon.None);
        }

        private void TestConnection()
        {
            dbase = new clsDatabase(tbServerName.Text, tbDatabaseName.Text, tbUsername.Text, tbPassword.Text);

            if (dbase.isDBConnected())
            {
                lblDBStatus.Text = "Connected";
                lblDBStatus.ForeColor = Color.Black;
                return;
            }
            else
            {
                lblDBStatus.Text = "Disconnected";
                lblDBStatus.ForeColor = Color.Red;
            }
        }
    }
}
