using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Windows.Forms;
using BankManagementSoftware.data;
using BankManagementSoftware.modules.account;

namespace BankManagementSoftware
{
    public partial class loginForm : Form
    {
        IReadOnlyList<userClass> _users = dataBase.Instance.Users;

        public loginForm()
        {
            InitializeComponent();
        }

        private void loginForm_Load(object sender, EventArgs e)
        {
            UsernameTxtb.Text = string.Empty;
            passwordTxtb.Text = string.Empty;
            errorProvider1.Clear();
        }

        private void LogInBTN_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            string accountname = UsernameTxtb.Text.Trim();
            string password = passwordTxtb.Text;
            if (string.IsNullOrWhiteSpace(accountname) || string.IsNullOrWhiteSpace(password))
            {
                errorProvider1.SetError(UsernameTxtb, "All fields must be entered");
                errorProvider1.SetError(passwordTxtb, "All fields must be entered");
                return;
            }

            userClass? user = dataBase.Instance.FindUserByNameAndPassowrd(accountname, password);
            if (user == null)
            {
                errorProvider1.SetError(UsernameTxtb, "Incorrect username or password");
                errorProvider1.SetError(passwordTxtb, "Incorrect username or password");
                return;
            }
            if (user.isLocked)
            {
                errorProvider1.SetError(UsernameTxtb, "User is locked");
                errorProvider1.SetError(passwordTxtb, "User is locked");
                return;
            }

            UsernameTxtb.Clear();
            passwordTxtb.Clear();

            Form form = user.isAdmin ? new adminForm(user) : new userForm(user);
            form.FormClosed += (s, e) => this.Show();
            this.Hide();
            form.Show();
        }

        private void cancelBTN_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void createAccountLBL_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            accountCreation createAccountForm = new accountCreation();
            createAccountForm.FormClosed += (s, e) => this.Show();
            createAccountForm.Show();
        }

        private void UsernameTxtb_TextChanged(object sender, EventArgs e) { }

        private void label4_Click(object sender, EventArgs e) { }
    }
}
