using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BMS.Accounting
{
    public partial class ChartOfAccounts : Form
    {
        public string configpath;
        bool FormClose = false;
        clsFunction.clsAccounting clsAcct;
        public ChartOfAccounts()
        {
            InitializeComponent();
        }

        private void ChartOfAccounts_Load(object sender, EventArgs e)
        {
            prepareMyForm();
        }

        private void prepareMyForm()
        {
            clsAcct = new clsFunction.clsAccounting();
            tcAccountCategory.TabPages.Clear();
            
            DataTable dtAcctCatTab = new DataTable();
            DataTable dtNormal = new DataTable();

            clsAcct.myConfigPath = configpath;

            dtAcctCatTab = clsAcct.dtGetReference(clsAcct.SQL_getChartOfAccountsTab().ToString());
            dtNormal = clsAcct.dtGetReference(clsAcct.SQL_getNormalAccounts().ToString());  

            if (dtAcctCatTab.Rows.Count <= 0)
            {
                FormClose = true;
                return;
            }
            cbTypeOfAcct.DisplayMember = "Module";
            cbTypeOfAcct.ValueMember = "Description";
            cbTypeOfAcct.Tag = "ID";
            cbTypeOfAcct.DataSource = dtAcctCatTab;

            cbNormalType.DisplayMember = "Description";
            cbNormalType.ValueMember = "ID";
            cbNormalType.DataSource = dtNormal;
            

            foreach (DataRow drRow in dtAcctCatTab.Rows)
            {
                TabPage tp = new TabPage();
                tp.Text = drRow["Module"].ToString();
                tp.Name = drRow["ID"].ToString();
                tp.Tag = drRow["Description"].ToString();

                DataGridView dgv = new DataGridView();
                dgv.Name = "dgv" + drRow["ID"].ToString();
                dgv.Dock = DockStyle.Fill;
                dgv.Rows.Clear();

                DataTable dtCOA = new DataTable();

                int CategoryCode = int.Parse(drRow["ID"].ToString());

                dtCOA = clsAcct.dtGetReference(clsAcct.SQL_getChartOfAccounts(CategoryCode).ToString());

                dgv.DataSource = dtCOA;
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgv.EditMode = DataGridViewEditMode.EditProgrammatically;
                dgv.AllowUserToAddRows = false;
                tp.Controls.Add(dgv);

                tcAccountCategory.TabPages.Add(tp);
            }
        }

        private void ChartOfAccounts_Shown(object sender, EventArgs e)
        {
            if (FormClose)
            {
                this.Close();
            }
        }

        private void cbTypeOfAcct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbTypeOfAcct.SelectedValue != null)
            {
                TypeSeries.Minimum = int.Parse(cbTypeOfAcct.SelectedValue.ToString());
                TypeSeries.Maximum = int.Parse(cbTypeOfAcct.SelectedValue.ToString()) + 999;
                //DataRowView drv = cbTypeOfAcct.SelectedItem as DataRowView;
                //MessageBox.Show("Selected Account Type: " + drv.Row[0].ToString() + "\nSeries Range: " + TypeSeries.Minimum.ToString() + " - " + TypeSeries.Maximum.ToString(), "Account Type Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tbSubAccount.Text))
            {
                MessageBox.Show("Please enter Sub Account Name", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult drInsert = MessageBox.Show("Are you sure you want to save this new account?", "Save New Account", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (drInsert == DialogResult.Yes)
            {
                clsAcct.myConfigPath = configpath;
                DataRowView drv = cbTypeOfAcct.SelectedItem as DataRowView;
                int AccoutType = int.Parse(drv.Row[0].ToString());

                if(clsAcct.insertNewAccount(AccoutType, TypeSeries.Value, tbSubAccount.Text, cbNormalType.SelectedValue.ToString()) <= 1)
                    MessageBox.Show("New Account has been saved successfully", "Save New Account", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                tbSubAccount.Text = string.Empty;
            }
        }
    }
}
