namespace BMS.Accounting
{
    partial class ChartOfAccounts
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.gbAcctCateg = new System.Windows.Forms.GroupBox();
            this.tcAccountCategory = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.label1 = new System.Windows.Forms.Label();
            this.cbTypeOfAcct = new System.Windows.Forms.ComboBox();
            this.TypeSeries = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tbSubAccount = new System.Windows.Forms.TextBox();
            this.cbNormalType = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.gbAcctCateg.SuspendLayout();
            this.tcAccountCategory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TypeSeries)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.cbNormalType);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.tbSubAccount);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.TypeSeries);
            this.groupBox1.Controls.Add(this.cbTypeOfAcct);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(776, 99);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Data Entry";
            // 
            // gbAcctCateg
            // 
            this.gbAcctCateg.Controls.Add(this.tcAccountCategory);
            this.gbAcctCateg.Location = new System.Drawing.Point(12, 117);
            this.gbAcctCateg.Name = "gbAcctCateg";
            this.gbAcctCateg.Size = new System.Drawing.Size(776, 278);
            this.gbAcctCateg.TabIndex = 1;
            this.gbAcctCateg.TabStop = false;
            // 
            // tcAccountCategory
            // 
            this.tcAccountCategory.Controls.Add(this.tabPage1);
            this.tcAccountCategory.Controls.Add(this.tabPage2);
            this.tcAccountCategory.Location = new System.Drawing.Point(6, 21);
            this.tcAccountCategory.Name = "tcAccountCategory";
            this.tcAccountCategory.SelectedIndex = 0;
            this.tcAccountCategory.Size = new System.Drawing.Size(764, 272);
            this.tcAccountCategory.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(756, 243);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "tabPage1";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(192, 71);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(7, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(42, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Type:";
            // 
            // cbTypeOfAcct
            // 
            this.cbTypeOfAcct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTypeOfAcct.FormattingEnabled = true;
            this.cbTypeOfAcct.Location = new System.Drawing.Point(56, 26);
            this.cbTypeOfAcct.Name = "cbTypeOfAcct";
            this.cbTypeOfAcct.Size = new System.Drawing.Size(129, 24);
            this.cbTypeOfAcct.TabIndex = 1;
            this.cbTypeOfAcct.SelectedIndexChanged += new System.EventHandler(this.cbTypeOfAcct_SelectedIndexChanged);
            // 
            // TypeSeries
            // 
            this.TypeSeries.Location = new System.Drawing.Point(251, 27);
            this.TypeSeries.Name = "TypeSeries";
            this.TypeSeries.Size = new System.Drawing.Size(71, 22);
            this.TypeSeries.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(198, 29);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(49, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "Series:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(332, 31);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(98, 16);
            this.label3.TabIndex = 4;
            this.label3.Text = "Account Name:";
            // 
            // tbSubAccount
            // 
            this.tbSubAccount.Location = new System.Drawing.Point(436, 27);
            this.tbSubAccount.Name = "tbSubAccount";
            this.tbSubAccount.Size = new System.Drawing.Size(156, 22);
            this.tbSubAccount.TabIndex = 5;
            // 
            // cbNormalType
            // 
            this.cbNormalType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbNormalType.FormattingEnabled = true;
            this.cbNormalType.Location = new System.Drawing.Point(659, 25);
            this.cbNormalType.Name = "cbNormalType";
            this.cbNormalType.Size = new System.Drawing.Size(91, 24);
            this.cbNormalType.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(602, 30);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(51, 16);
            this.label4.TabIndex = 6;
            this.label4.Text = "Normal";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(56, 65);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 8;
            this.button1.Text = "&Save";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // ChartOfAccounts
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 415);
            this.Controls.Add(this.gbAcctCateg);
            this.Controls.Add(this.groupBox1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ChartOfAccounts";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Chart Of Accounts";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.ChartOfAccounts_Load);
            this.Shown += new System.EventHandler(this.ChartOfAccounts_Shown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.gbAcctCateg.ResumeLayout(false);
            this.tcAccountCategory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.TypeSeries)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox gbAcctCateg;
        private System.Windows.Forms.TabControl tcAccountCategory;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbTypeOfAcct;
        private System.Windows.Forms.TextBox tbSubAccount;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown TypeSeries;
        private System.Windows.Forms.ComboBox cbNormalType;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button button1;
    }
}