using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using BankManagementSoftware.data;
using BankManagementSoftware.modules;
using BankManagementSoftware.modules.account;

namespace BankManagementSoftware
{
    public partial class accountCreation : Form
    {
        private readonly userClass? editingUser;

        public accountCreation()
        {
            InitializeComponent();
        }

        public accountCreation(userClass userToEdit)
            : this()
        {
            editingUser = userToEdit;
        }

        private void resetAllInputBoxes()
        {
            adminKeyTXTB.Hide();
            firstNameTxtb.Text = string.Empty;
            lastNameTxtb.Text = string.Empty;
            DateOfBirthPicker.Value = DateTime.Today;
            EmailTxtb.Text = string.Empty;
            PhoneTxtb.Text = string.Empty;

            userNameTxb.Text = string.Empty;
            PasswordTxtb.Text = string.Empty;
            ConfirmPasswordTxtb.Text = string.Empty;
            comboBox1.SelectedIndex = 0;
            isAdmingCHKB.Checked = false;
            adminKeyTXTB.Text = string.Empty;
        }

        private void fillEditFields(userClass user)
        {
            Text = "Neretva Bank - Edit User";
            label1.Text = "Edit user";
            createAccountBtn.Text = "Save";

            firstNameTxtb.Text = user.firstName;
            lastNameTxtb.Text = user.lastName;
            DateOfBirthPicker.Value = user.dateOfBirth;
            EmailTxtb.Text = user.email;
            PhoneTxtb.Text = user.phoneNumber;
            userNameTxb.Text = user.userName;

            comboBox1.Visible = false;
            isAdmingCHKB.Visible = false;
            adminKeyTXTB.Visible = false;
        }

        private void accountCreation_Load(object sender, EventArgs e)
        {
            comboBox1.DataSource = Enum.GetValues(typeof(accountType));
            resetAllInputBoxes();
            errorProvider1.Clear();

            if (editingUser != null)
            {
                fillEditFields(editingUser);
            }
        }

        private void CancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void createAccountBtn_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            string firstName = firstNameTxtb.Text.Trim();
            string lastName = lastNameTxtb.Text.Trim();
            DateTime dateOfBirth = DateOfBirthPicker.Value;
            string email = EmailTxtb.Text.Trim().ToLower();
            string phoneNumber = PhoneTxtb.Text.Trim();

            string userName = userNameTxb.Text.Trim();
            string password = PasswordTxtb.Text;
            string passowrdCHK = ConfirmPasswordTxtb.Text;
            bool isAdmin = isAdmingCHKB.Checked;
            string adminKey = adminKeyTXTB.Text.Trim();

            bool isEditing = editingUser != null;
            bool changingPassword = !isEditing || password != "";

            //Error checking

            //for empty stuff

            if (string.IsNullOrWhiteSpace(firstName))
            {
                errorProvider1.SetError(firstNameTxtb, "You must enter your first name");
                return;
            }

            if (string.IsNullOrWhiteSpace(lastName))
            {
                errorProvider1.SetError(lastNameTxtb, "You must enter your last name");
                return;
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                errorProvider1.SetError(EmailTxtb, "You must enter your email");
                return;
            }
            // make sure it someting@sumMail.com
            string[] allowedDomains = { "gmail.com", "hotmail.com", "yahoo.com" };

            int at = email.IndexOf('@');
            if (
                at <= 0
                || email.IndexOf('@', at + 1) != -1
                || !allowedDomains.Contains(email.Substring(at + 1))
                || email.Contains(' ')
            )
            {
                errorProvider1.SetError(
                    EmailTxtb,
                    "Email must be a valid Gmail, Hotmail or Yahoo address"
                );
                return;
            }

            if (string.IsNullOrWhiteSpace(phoneNumber))
            {
                errorProvider1.SetError(PhoneTxtb, "You must enter your phone number");
                return;
            }
            string phoneDigits = new string(phoneNumber.Where(char.IsDigit).ToArray());

            if (phoneDigits.Length < 9 || phoneDigits.Length > 10)
            {
                errorProvider1.SetError(PhoneTxtb, "Phone number must have 9 or 10 digits");
                return;
            }

            if (string.IsNullOrWhiteSpace(userName))
            {
                errorProvider1.SetError(userNameTxb, "You must enter your username");
                return;
            }
            if (!isEditing && string.IsNullOrWhiteSpace(password))
            {
                errorProvider1.SetError(PasswordTxtb, "You must enter your password");
                return;
            }

            if (changingPassword)
            {
                if (password != passowrdCHK)
                {
                    errorProvider1.SetError(ConfirmPasswordTxtb, "Passwords must match");
                    return;
                }
                if (
                    password.Length < 12
                    || !password.Any(char.IsDigit)
                    || !password.Any(char.IsUpper)
                    || !password.Any(char.IsLower)
                )
                {
                    errorProvider1.SetError(
                        PasswordTxtb,
                        "Your password must contain at least one number, one lowercase letter, one uppercase letter, and be longer than 11 characters"
                    );
                    return;
                }
            }

            if (!isEditing && comboBox1.SelectedItem == null)
            {
                errorProvider1.SetError(comboBox1, "You must select an account type");
                return;
            }

            // year check
            int age = DateTime.Today.Year - dateOfBirth.Year;
            if (dateOfBirth.Date > DateTime.Today.AddYears(-age))
                age--;

            if (dateOfBirth.Date > DateTime.Today)
            {
                errorProvider1.SetError(
                    DateOfBirthPicker,
                    "Your date of birth can not be in the future"
                );
                return;
            }
            if (age > 120)
            {
                errorProvider1.SetError(DateOfBirthPicker, "Your age can not be over 120 years");
                return;
            }
            if (age < 18)
            {
                errorProvider1.SetError(DateOfBirthPicker, "Your age must be over 18");
                return;
            }
            if (!isEditing && isAdmingCHKB.Checked == true)
            {
                if (!dataBase.validKeys.Contains(adminKey))
                {
                    errorProvider1.SetError(adminKeyTXTB, "Invalid admin key");
                    return;
                }
            }

            if (dataBase.Instance.Users.Any(a => a.userName == userName && a != editingUser))
            {
                errorProvider1.SetError(
                    userNameTxb,
                    "An account with this username already exists"
                );
                return;
            }

            if (isEditing)
            {
                editingUser!.firstName = firstName;
                editingUser.lastName = lastName;
                editingUser.email = email;
                editingUser.phoneNumber = phoneDigits;
                editingUser.userName = userName;
                editingUser.dateOfBirth = dateOfBirth;

                if (changingPassword)
                {
                    editingUser.password = password;
                }

                DialogResult = DialogResult.OK;
                return;
            }
            accountType selectedType = (accountType)comboBox1.SelectedItem;

            userClass newUser = new userClass
            {
                userName = userName,
                firstName = firstName,
                lastName = lastName,
                email = email,
                phoneNumber = phoneDigits,
                password = password,
                dateOfBirth = dateOfBirth,
                isAdmin = isAdmin,
            };
            dataBase.Instance.AddUser(newUser);

            if (!isAdmin)
            {
                bankAccountClass bankAccount = new bankAccountClass(selectedType);
                dataBase.Instance.addBankAccount(bankAccount, newUser);
            }

            MessageBox.Show("Account created successfully");
            resetAllInputBoxes();
            this.Close();
        }

        private void isAdmingCHKB_CheckedChanged(object sender, EventArgs e)
        {
            adminKeyTXTB.Visible = isAdmingCHKB.Checked;
            comboBox1.Visible = !isAdmingCHKB.Checked;
        }

        // format phone text
        private void PhoneTxtb_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void PhoneTxtb_Leave(object sender, EventArgs e)
        {
            string digits = new string(PhoneTxtb.Text.Where(char.IsDigit).ToArray());

            if (digits.Length == 9)
            {
                PhoneTxtb.Text = $"{digits[..3]} {digits[3..6]} {digits[6..]}";
            }
            else if (digits.Length == 10)
            {
                PhoneTxtb.Text = $"{digits[..3]} {digits[3..6]} {digits[6..]}";
            }
        }
    }
}
