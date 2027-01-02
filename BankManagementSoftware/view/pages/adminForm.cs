using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Design;
using System.Security.Principal;
using System.Text;
using System.Windows.Forms;
using BankManagementSoftware.data;
using BankManagementSoftware.modules;
using BankManagementSoftware.modules.account;

namespace BankManagementSoftware
{
    public partial class adminForm : Form
    {
        private readonly userClass currentUser;
        private userClass? selectedUser => dgvUsers.CurrentRow?.DataBoundItem as userClass;

        public adminForm(userClass user)
        {
            InitializeComponent();
            currentUser = user;
        }

        private void adminForm_Load(object sender, EventArgs e)
        {
            dgvStyle(dgvUsers);
            dgvUsers.CellFormatting += DGVcardsCellFormatting;
            dgvUsers.CellFormatting += DGVaccountsCellFormatting;

            RefreshData();
            PhoneLBL.Text = "Select something:";
            dateOfBirthLBL.Text = "Select something:";
            memberSinceLBL.Text = "Select something:";
            totalBalanceLBL.Text = "Select something: ";
            cardsCountLBL.Text = "Select something:";
            investmentsCountLBL.Text = "Select something:";

            dataBase.Instance.Changed += DataBaseChange;
            FormClosed += (s, e) => dataBase.Instance.Changed -= DataBaseChange;
        }

        private void DataBaseChange(object? sender, EventArgs e) => RefreshData();

        private void RefreshData()
        {
            dgvUsers.DataSource = null;

            switch (treeDatabase.SelectedNode?.Name ?? "nodeUsers")
            {
                case "nodeUsers":
                    dgvUsers.DataSource = dataBase.Instance.Users.ToList();
                    settupAdminGrid(1);
                    break;

                case "nodeAccounts":
                    dgvUsers.DataSource = dataBase.Instance.GetAllAccounts();
                    settupAdminGrid(0);
                    break;

                case "nodeCards":
                    dgvUsers.DataSource = dataBase.Instance.GetAllCards();
                    settupAdminGrid(2);
                    break;
                case "nodeInvestments":
                    dgvUsers.DataSource = dataBase.Instance.GetAllInvestments();
                    settupAdminGrid(3);
                    break;
            }
        }

        //  dgv stuff
        private static void dgvStyle(DataGridView dgv)
        {
            dgv.AutoGenerateColumns = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.RowHeadersVisible = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.BackgroundColor = SystemColors.Window;
            dgv.BorderStyle = BorderStyle.None;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font(dgv.Font, FontStyle.Bold);
        }

        private static void addColumn(
            DataGridView dgv,
            string name,
            string header,
            string property = "",
            string format = "",
            bool alignRight = false
        )
        {
            var column = new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = header,
                DataPropertyName = property,
            };
            if (format != "")
                column.DefaultCellStyle.Format = format;
            if (alignRight)
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv.Columns.Add(column);
        }

        private void settupAdminGrid(int data)
        {
            if (data == null)
                return;
            if (data == 0)
            {
                dgvUsers.Columns.Clear();

                addColumn(dgvUsers, "accountNumber", "Account number", "accountNumber");
                addColumn(dgvUsers, "accountType", "Type", "accountType");
                addColumn(dgvUsers, "balance", "Balance (BAM)", "balance", "N2", alignRight: true);
                addColumn(dgvUsers, "cardCount", "Cards", alignRight: true);
            }
            if (data == 1)
            {
                dgvUsers.Columns.Clear();
                addColumn(dgvUsers, "userName", "Username", "userName");
                addColumn(dgvUsers, "firstName", "First name", "firstName");
                addColumn(dgvUsers, "lastName", "Last name", "lastName");
                addColumn(dgvUsers, "email", "Email", "email");
                addColumn(dgvUsers, "phoneNumber", "Phone number", "phoneNumber");
                addColumn(dgvUsers, "dateOfBirth", "Date of birth", "dateOfBirth", "dd.MM.yyyy");
            }
            if (data == 2)
            {
                dgvUsers.Columns.Clear();
                addColumn(dgvUsers, "cardNumber", "Card number");
                addColumn(dgvUsers, "cardType", "Type", "cardType");
                addColumn(dgvUsers, "expirationDate", "Expires", "expirationDate", "MM/yy");
                addColumn(dgvUsers, "status", "Status", "status");
            }
            if (data == 3)
            {
                dgvUsers.Columns.Clear();
                addColumn(dgvUsers, "name", "Name", "name");
                addColumn(dgvUsers, "investmentType", "Type", "investmentType");
                addColumn(dgvUsers, "quantity", "Quantity", "quantity", "N2", alignRight: true);
                addColumn(
                    dgvUsers,
                    "purchasePrice",
                    "Bought at",
                    "purchasePrice",
                    "N2",
                    alignRight: true
                );
                addColumn(
                    dgvUsers,
                    "currentPrice",
                    "Price now",
                    "currentPrice",
                    "N2",
                    alignRight: true
                );
                addColumn(
                    dgvUsers,
                    "currentValue",
                    "Value",
                    "currentValue",
                    "N2",
                    alignRight: true
                );
                addColumn(dgvUsers, "profit", "Profit", "profit", "N2", alignRight: true);
                addColumn(dgvUsers, "currency", "Currency", "currency");
                addColumn(dgvUsers, "purchaseDate", "Bought on", "purchaseDate", "dd.MM.yyyy");
            }
        }

        private void treeDatabase_AfterSelect(object sender, TreeViewEventArgs e)
        {
            RefreshData();
        }

        private void DGVcardsCellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvUsers.Rows[e.RowIndex].DataBoundItem is not cardsClass card)
                return;

            switch (dgvUsers.Columns[e.ColumnIndex].Name)
            {
                case "cardNumber":
                    e.Value = "**** **** **** " + card.cardNumber[^4..];
                    break;

                case "status":
                    if (card.isFrozen)
                    {
                        e.Value = "Frozen";
                        e.CellStyle.ForeColor = Color.SteelBlue;
                    }
                    else if (card.expirationDate < DateTime.Today)
                    {
                        e.Value = "Expired";
                        e.CellStyle.ForeColor = Color.Firebrick;
                    }
                    else
                    {
                        e.Value = "Active";
                        e.CellStyle.ForeColor = Color.ForestGreen;
                    }
                    break;

                case "details":
                    e.Value = card switch
                    {
                        creditCard cc => $"Limit {cc.creditLimit:N2} · Owed {cc.amountOwed:N2}",
                        rechargableCard rc => $"Card balance {rc.cardBalance:N2}",
                        _ => "Uses account balance",
                    };
                    break;

                default:
                    return;
            }
            e.FormattingApplied = true;
        }

        private void DGVaccountsCellFormatting(
            object? sender,
            DataGridViewCellFormattingEventArgs e
        )
        {
            if (dgvUsers.Rows[e.RowIndex].DataBoundItem is not bankAccountClass account)
                return;

            if (dgvUsers.Columns[e.ColumnIndex].Name == "cardCount")
            {
                e.Value = account.cards.Count.ToString();
                e.FormattingApplied = true;
            }
        }

        private void deleteBTN_Click(object sender, EventArgs e)
        {
            var user = selectedUser;

            if (user == null)
            {
                MessageBox.Show("Select a user first");
                return;
            }
            if (user.UUID == currentUser.UUID)
            {
                MessageBox.Show("You cant delete yourself");
                return;
            }
            if (
                MessageBox.Show($"Delete {user.userName}", "Delete", MessageBoxButtons.YesNo)
                    == DialogResult.Yes
                && user is userClass
            )
            {
                dataBase.Instance.RemoveUser(user.UUID);
            }
        }

        private void refreshBTN_Click(object sender, EventArgs e)
        {
            RefreshData();
        }

        private void addUserBTN_Click(object sender, EventArgs e)
        {
            accountCreation createAccountForm = new accountCreation();
            createAccountForm.Show();
        }

        private decimal getBalanceOfUser(userClass u)
        {
            decimal balance = 0;
            foreach (var acc in u.accounts)
            {
                balance += acc.balance;
            }
            return balance;
        }

        private int getCardsCount(userClass u)
        {
            int cards = 0;
            foreach (var acc in u.accounts)
            {
                cards += acc.cards.Count;
            }
            return cards;
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            switch (dgvUsers.CurrentRow?.DataBoundItem)
            {
                case userClass user:
                    PhoneLBL.Text = "Phone: " + user.phoneNumber;
                    dateOfBirthLBL.Text = "Date of Birth: " + user.dateOfBirth;
                    memberSinceLBL.Text = "Member since: " + user.dateOfCreation;
                    totalBalanceLBL.Text =
                        "Total balance: " + getBalanceOfUser(user).ToString() + " BAM";
                    cardsCountLBL.Text = "Cards: " + getCardsCount(user).ToString();
                    investmentsCountLBL.Text = "Is lokced: " + user.isLocked.ToString();
                    break;

                case cardsClass card:
                    PhoneLBL.Text = "Number: " + card.cardNumber;
                    dateOfBirthLBL.Text = "Card type: " + card.cardType.ToString();
                    memberSinceLBL.Text = "CVC: " + card.cvc;
                    totalBalanceLBL.Text = "Expiration date: " + card.expirationDate;
                    cardsCountLBL.Text = "";
                    investmentsCountLBL.Text = "";
                    break;

                case bankAccountClass account:
                    PhoneLBL.Text = "Number: " + account.accountNumber;
                    dateOfBirthLBL.Text = "Account type: " + account.accountType.ToString();
                    memberSinceLBL.Text = "Balance: " + account.balance;
                    totalBalanceLBL.Text = "";
                    cardsCountLBL.Text = "";
                    investmentsCountLBL.Text = "";
                    break;

                case investmentsClass investments:
                    PhoneLBL.Text = "Name: " + investments.Name;
                    dateOfBirthLBL.Text = "Quantity: " + investments.quantity.ToString();
                    memberSinceLBL.Text = "Current price: " + investments.currentPrice;
                    totalBalanceLBL.Text = "";
                    cardsCountLBL.Text = "";
                    investmentsCountLBL.Text = "";
                    break;
                default:
                    PhoneLBL.Text = "Select something:";
                    dateOfBirthLBL.Text = "Select something:";
                    memberSinceLBL.Text = "Select something:";
                    totalBalanceLBL.Text = "Select something: ";
                    cardsCountLBL.Text = "Select something:";
                    investmentsCountLBL.Text = "Select something:";
                    break;
            }
        }

        private void logOutBTN_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lockAccountBTN_Click(object sender, EventArgs e)
        {
            if (selectedUser is not userClass)
                return;
            selectedUser.isLocked = !selectedUser.isLocked;
            RefreshData();
        }

        private void editBTN_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow?.DataBoundItem is not userClass user)
            {
                MessageBox.Show("Select a user first.");
                return;
            }

            using accountCreation form = new accountCreation(user);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                dataBase.Instance.updateUser(user);
            }
        }
    }
}
