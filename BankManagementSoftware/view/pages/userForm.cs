using System.Drawing.Design;
using BankManagementSoftware.data;
using BankManagementSoftware.modules;
using BankManagementSoftware.modules.account;
using BankManagementSoftware.view.bsellStock;
using BankManagementSoftware.view.buyStock;
using BankManagementSoftware.view.cardCreation;
using BankManagementSoftware.view.cashTransfer;
using Microsoft.VisualBasic.ApplicationServices;

namespace BankManagementSoftware
{
    public partial class userForm : Form
    {
        private readonly userClass currentUser;
        private bankAccountClass? selectedAccount =>
            DGVaccounts.CurrentRow?.DataBoundItem as bankAccountClass;

        private cardsClass? selectedCard => DGVcards.CurrentRow?.DataBoundItem as cardsClass;

        public userForm(userClass user)
        {
            InitializeComponent();
            currentUser = user;
        }

        private void userForm_Load(object sender, EventArgs e)
        {
            SetupAccountsGrid();
            SetupCardsGrid();

            dataBase.Instance.Changed += DataBaseChange;
            FormClosed += (s, e) => dataBase.Instance.Changed -= DataBaseChange;

            RefreshData();
            UpdateToolBar();
            setupInvestmentsGrid();
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateToolBar();
        }

        private void UpdateToolBar()
        {
            bool isInvestments = tabControl1.SelectedTab == investmentsPage;

            if (isInvestments)
            {
                toolStripButton1.Visible = false;
                toolStripButton2.Visible = false;
                toolStripButton4.Visible = false;

                toolStripButton6.Visible = true;
                toolStripButton7.Visible = true;
            }
            if (!isInvestments)
            {
                toolStripButton6.Visible = false;
                toolStripButton7.Visible = false;

                toolStripButton1.Visible = true;
                toolStripButton2.Visible = true;
                toolStripButton4.Visible = true;
            }
        }

        private void DataBaseChange(object? sender, EventArgs e) => RefreshData();

        private void RefreshData()
        {
            Guid? selectedId = (DGVaccounts.CurrentRow?.DataBoundItem as bankAccountClass)?.UUID;
            DGVaccounts.DataSource = null;
            DGVaccounts.DataSource = currentUser.accounts;

            if (selectedId != null)
            {
                foreach (DataGridViewRow row in DGVaccounts.Rows)
                {
                    if (row.DataBoundItem is bankAccountClass account && account.UUID == selectedId)
                    {
                        DGVaccounts.CurrentCell = row.Cells[0];
                        break;
                    }
                }
            }
            ShowCardsForSelectedAccount();
            UpdateSummary();
            ShowInvestments();
        }

        private void UpdateSummary()
        {
            decimal total = currentUser.accounts.Sum(a => a.balance);
            int cardCount = currentUser.accounts.Sum(a => a.cards.Count);

            balanceLBL.Text = $"{total:N2} BAM";
            accountCountLabel.Text = $"accounts: {currentUser.accounts.Count} - cards: {cardCount}";
            LogInStatusLBL.Text =
                $"Bank Management Software 2026 - Logged in as {currentUser.firstName} {currentUser.lastName}";
        }

        private void ShowCardsForSelectedAccount()
        {
            DGVcards.DataSource = null;

            if (DGVaccounts.CurrentRow?.DataBoundItem is bankAccountClass account)
            {
                DGVcards.DataSource = account.cards;
            }
        }

        // buttons
        private void toolStripButton3_Click(object sender, EventArgs e) // refresh
        {
            RefreshData();
        }

        private void toolStripButton5_Click(object sender, EventArgs e) //log out
        {
            this.Close();
        }

        private void toolStripButton4_Click(object sender, EventArgs e) // freze card
        {
            if (selectedCard == null)
            {
                MessageBox.Show("Select a card first.");
                return;
            }

            selectedCard.isFrozen = !selectedCard.isFrozen;
            RefreshData();
        }

        private void toolStripButton1_Click(object sender, EventArgs e) //make new card
        {
            using cardCreation createCardFrom = new cardCreation(currentUser);
            if (createCardFrom.ShowDialog() == DialogResult.OK)
            {
                dataBase.Instance.addCard(
                    createCardFrom.CreatedCard!,
                    createCardFrom.LinkedAccount!
                );
            }
        }

        private void toolStripButton2_Click(object sender, EventArgs e) //transfer cash
        {
            transferForm transferFrom = new transferForm(currentUser);
            transferFrom.Show();
        }

        private void toolStripButton6_Click(object sender, EventArgs e) //buy
        {
            using BuyStock buyStock = new BuyStock(currentUser);
            if (buyStock.ShowDialog(this) == DialogResult.OK)
            {
                buyStock.bankAccount!.balance -= buyStock.totalBam;
                dataBase.Instance.addInvestment(buyStock.boughtInvestment!, currentUser);
            }
        }

        private void toolStripButton7_Click(object sender, EventArgs e) //sell
        {
            if (currentUser.investments.Count < 1)
            {
                return;
            }

            using sellStock sellStock = new sellStock(selectedInvestment!, currentUser);
            if (sellStock.ShowDialog(this) == DialogResult.OK)
            {
                decimal cashToAdd =
                    selectedInvestment.currentPrice * selectedInvestment.quantity * 1.80m;
                sellStock.selectedAccount!.balance += cashToAdd;
                dataBase.Instance.removeInvestment(selectedInvestment!.UUID, currentUser);
            }
        }

        // dgv init stuff

        //account and cards DGV-s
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
            var col = new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = header,
                DataPropertyName = property,
            };
            if (format != "")
                col.DefaultCellStyle.Format = format;
            if (alignRight)
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv.Columns.Add(col);
        }

        private void SetupAccountsGrid()
        {
            dgvStyle(DGVaccounts);
            DGVaccounts.Columns.Clear();
            addColumn(DGVaccounts, "accountNumber", "Account number", "accountNumber");
            addColumn(DGVaccounts, "accountType", "Type", "accountType");
            addColumn(DGVaccounts, "balance", "Balance (BAM)", "balance", "N2", alignRight: true);
            addColumn(DGVaccounts, "cardCount", "Cards", alignRight: true);

            DGVaccounts.CellFormatting += DGVaccountsCellFormatting;
            DGVaccounts.SelectionChanged += (s, e) => ShowCardsForSelectedAccount();
        }

        private void SetupCardsGrid()
        {
            dgvStyle(DGVcards);
            DGVcards.Columns.Clear();
            addColumn(DGVcards, "cardNumber", "Card number");
            addColumn(DGVcards, "cardType", "Type", "cardType");
            addColumn(DGVcards, "expirationDate", "Expires", "expirationDate", "MM/yy");
            addColumn(DGVcards, "status", "Status");

            DGVcards.CellFormatting += DGVcardsCellFormatting;
        }

        private void DGVaccountsCellFormatting(
            object? sender,
            DataGridViewCellFormattingEventArgs e
        )
        {
            if (DGVaccounts.Rows[e.RowIndex].DataBoundItem is not bankAccountClass account)
                return;

            if (DGVaccounts.Columns[e.ColumnIndex].Name == "cardCount")
            {
                e.Value = account.cards.Count.ToString();
                e.FormattingApplied = true;
            }
        }

        private void DGVcardsCellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (DGVcards.Rows[e.RowIndex].DataBoundItem is not cardsClass card)
                return;

            switch (DGVcards.Columns[e.ColumnIndex].Name)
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

        //Investments DGV
        private investmentsClass? selectedInvestment =>
            DGVinvestments.CurrentRow?.DataBoundItem as investmentsClass;

        private void setupInvestmentsGrid()
        {
            dgvStyle(DGVinvestments);
            DGVinvestments.Columns.Clear();
            addColumn(DGVinvestments, "name", "Name", "name");
            addColumn(DGVinvestments, "investmentType", "Type", "investmentType");
            addColumn(DGVinvestments, "quantity", "Quantity", "quantity", "N2", alignRight: true);
            addColumn(
                DGVinvestments,
                "purchasePrice",
                "Bought at",
                "purchasePrice",
                "N2",
                alignRight: true
            );
            addColumn(
                DGVinvestments,
                "currentPrice",
                "Price now",
                "currentPrice",
                "N2",
                alignRight: true
            );
            addColumn(
                DGVinvestments,
                "currentValue",
                "Value",
                "currentValue",
                "N2",
                alignRight: true
            );
            addColumn(DGVinvestments, "profit", "Profit", "profit", "N2", alignRight: true);
            addColumn(DGVinvestments, "currency", "Currency", "currency");
            addColumn(DGVinvestments, "purchaseDate", "Bought on", "purchaseDate", "dd.MM.yyyy");

            DGVinvestments.CellFormatting += DGVinvestmentsCellFormatting;
        }

        private void DGVinvestmentsCellFormatting(
            object? sender,
            DataGridViewCellFormattingEventArgs e
        )
        {
            if (DGVinvestments.Columns[e.ColumnIndex].Name != "profit")
                return;
            if (DGVinvestments.Rows[e.RowIndex].DataBoundItem is not investmentsClass investment)
                return;

            e.CellStyle.ForeColor = investment.profit >= 0 ? Color.ForestGreen : Color.Firebrick;
        }

        private void ShowInvestments()
        {
            DGVinvestments.DataSource = null;
            DGVinvestments.DataSource = currentUser.investments;

            decimal invested = currentUser.investments.Sum(i =>
                ToBAM(i.purchasePrice * i.quantity, i.currency)
            );
            decimal value = currentUser.investments.Sum(i => ToBAM(i.currentValue, i.currency));
            decimal gain = value - invested;

            investedLbl.Text = $"Invested: {invested:N2} BAM";
            CurentValueLbl.Text = $"Current value: {value:N2} BAM";
            TotalGainLbl.Text = $"Total gain: {gain:+0.00;-0.00;0.00} BAM";
            TotalGainLbl.ForeColor = gain >= 0 ? Color.ForestGreen : Color.Firebrick;
        }

        private static decimal ToBAM(decimal amount, currency cur)
        {
            switch (cur)
            {
                case currency.EUR:
                    return amount * 1.95583m;
                case currency.USD:
                    return amount * 1.80m;
                default:
                    return amount;
            }
        }
    }
}
