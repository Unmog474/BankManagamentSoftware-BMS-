using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using BankManagementSoftware.data;
using BankManagementSoftware.modules.account;
using Microsoft.VisualBasic.ApplicationServices;

namespace BankManagementSoftware.view.cashTransfer
{
    public partial class transferForm : Form
    {
        private readonly userClass currentUser;
        private List<bankAccountClass> userAccounts => currentUser.accounts;
        private bankAccountClass selectedAccount;
        private decimal transferAmount = 0;
        private bool canSendFunds = false;

        public transferForm(userClass user)
        {
            InitializeComponent();
            currentUser = user;
        }

        private void transferForm_Load(object sender, EventArgs e)
        {
            accountsCmbbx.DataSource = userAccounts;
            accountsCmbbx.DisplayMember = "accountNumber";
            pictureBox2.Image = null;

            if (accountsCmbbx.SelectedItem is bankAccountClass account)
            {
                selectedAccount = account;
            }
            balanceLBL.Text = selectedAccount.balance.ToString();
        }

        private void accountsCmbbx_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (accountsCmbbx.SelectedItem is bankAccountClass account)
            {
                selectedAccount = account;
            }
            balanceLBL.Text = selectedAccount.balance.ToString();
        }

        private void accountNumberTxtb_TextChanged(object sender, EventArgs e)
        {
            string accNumber = accountNumberTxtb.Text.Trim();
            string? owner = dataBase.Instance.FindUserByAccountNumber(accNumber);

            if (owner == null)
            {
                pictureBox2.Image = Properties.Resources.cancel_16;
                recipiantLbl.Text = "No user found";
                canSendFunds = false;
            }
            else
            {
                pictureBox2.Image = Properties.Resources.ok_16;
                recipiantLbl.Text = owner;
                canSendFunds = true;
            }
        }

        private void transferAmounttxtb_ValueChanged(object sender, EventArgs e)
        {
            transferAmount = transferAmounttxtb.Value;
        }

        private void CancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void transferBtn_Click(object sender, EventArgs e)
        {
            if (transferAmount > selectedAccount.balance)
            {
                MessageBox.Show(
                    "Insufficient funds on the selected account",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }
            if (!canSendFunds)
            {
                MessageBox.Show(
                    "There has been an error",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            bankAccountClass? recipient = dataBase.Instance.findAccountByNumber(
                accountNumberTxtb.Text.Trim()
            );

            if (!dataBase.Instance.Transfer(selectedAccount, recipient!, transferAmount))
            {
                MessageBox.Show(
                    "Transfer failed. Check the amount and that youre not sending to the same account.",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            MessageBox.Show(
                $"Sent {transferAmount:N2} BAM to {recipient!.accountNumber}.",
                "Transfer complete",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
            DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
