using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using BankManagementSoftware.modules;
using BankManagementSoftware.modules.account;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace BankManagementSoftware.view.bsellStock
{
    public partial class sellStock : Form
    {
        public bankAccountClass selectedAccount { get; private set; }
        private investmentsClass selectedInvestment;
        private userClass selectedUser;

        public sellStock(investmentsClass investment, userClass user)
        {
            InitializeComponent();
            selectedInvestment = investment;
            selectedUser = user;
        }

        private void sellStock_Load(object sender, EventArgs e)
        {
            comboBox1.DataSource = selectedUser.accounts;
            comboBox1.DisplayMember = "accountNumber";
            monyLbl.Text =
                (selectedInvestment.currentPrice * selectedInvestment.quantity * 1.80m).ToString()
                + " BAM";
        }

        private void CancelBtn_Click(object sender, EventArgs e) // close
        {
            this.Close();
        }

        private void SellBtn_Click(object sender, EventArgs e) // sell
        {
            if (comboBox1.SelectedItem is not bankAccountClass account)
            {
                MessageBox.Show("Select an account first");
                return;
            }

            selectedAccount = account;
            DialogResult = DialogResult.OK;
        }
    }
}
