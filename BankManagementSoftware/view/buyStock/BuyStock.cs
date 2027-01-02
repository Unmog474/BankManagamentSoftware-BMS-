using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using BankManagementSoftware.modules;
using BankManagementSoftware.modules.account;

namespace BankManagementSoftware.view.buyStock
{
    public partial class BuyStock : Form
    {
        private readonly userClass currentUser;
        public investmentsClass? boughtInvestment { get; private set; }
        public bankAccountClass bankAccount { get; private set; }
        public decimal totalBam { get; private set; }

        private readonly List<stockClass> stocks = new List<stockClass>
        {
            new stockClass("Apple Inc.", "AAPL", "Stock", 182.50m, 0.7m, 180.10m, 183.20m),
            new stockClass("Microsoft Corp.", "MSFT", "Stock", 295.40m, -1.2m, 293.80m, 301.00m),
            new stockClass("Amazon.com Inc.", "AMZN", "Stock", 134.20m, 1.9m, 131.60m, 135.00m),
            new stockClass("Tesla Inc.", "TSLA", "Stock", 248.90m, -3.4m, 245.10m, 259.70m),
            new stockClass("Coca-Cola Co.", "KO", "Stock", 59.80m, 0.2m, 59.40m, 60.10m),
            new stockClass("Global Equity Fund", "GEF", "Fund", 43.10m, 0.5m, 42.80m, 43.30m),
            new stockClass("Euro Bond Fund", "EBF", "Fund", 21.75m, -0.1m, 21.70m, 21.82m),
            new stockClass("Government Bond 2030", "GB30", "Bond", 98.70m, 0.0m, 98.60m, 98.80m),
            new stockClass("Bitcoin", "BTC", "Crypto", 41500.00m, 2.6m, 40200.00m, 41950.00m),
            new stockClass("Ethereum", "ETH", "Crypto", 2250.00m, -1.8m, 2210.00m, 2310.00m),
        };

        public BuyStock(userClass user)
        {
            InitializeComponent();
            currentUser = user;
        }

        private void BuyStock_Load(object sender, EventArgs e)
        {
            comboBox1.DataSource = stocks;
            comboBox2.DataSource = currentUser.accounts;
            comboBox2.DisplayMember = "accountNumber";

            updateOnStockChange();
            updateOnAccountCahnge();
            SummaryUpdate();
        }

        private void updateOnAccountCahnge()
        {
            bankAccountClass account = (bankAccountClass)comboBox2.SelectedItem;
            BalanceLBL.Text = account.balance.ToString();
        }

        private void updateOnStockChange()
        {
            stockClass stock = (stockClass)comboBox1.SelectedItem;
            currentPriceLBL.Text = $"{stock.Price} USD";
            label7.Text = $"{stock.ChangePercent} %"; //this is the % thing
            label9.Text = stock.DayHigh.ToString(); //thing next to this thing
        }

        private void SummaryUpdate()
        {
            stockClass stock = (stockClass)comboBox1.SelectedItem;
            PPSLBL.Text = $"{stock.Price} USD";
            SharesLbl.Text = numericUpDown1.Value.ToString();
            label20.Text = (numericUpDown1.Value * stock.Price).ToString();
            TotalLbl.Text = (numericUpDown1.Value * stock.Price + 2).ToString();
            decimal total = (numericUpDown1.Value * stock.Price + 2);
            YouPayLbl.Text = $"{total * 1.80m:N2} BAM";
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            updateOnStockChange();
            SummaryUpdate();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            updateOnAccountCahnge();
            SummaryUpdate();
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            SummaryUpdate();
        }

        private void CancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BuyBtn_Click(object sender, EventArgs e)
        {
            if (
                comboBox1.SelectedItem is not stockClass stock
                || comboBox2.SelectedItem is not bankAccountClass account
            )
            {
                MessageBox.Show("Select a stock and an account first");
                return;
            }
            decimal useThisCausebadSyntax = 1.80m;
            decimal total = (numericUpDown1.Value * stock.Price + 2) * useThisCausebadSyntax;

            if (account.balance < total)
            {
                MessageBox.Show("Not enough money on this account");
                return;
            }

            boughtInvestment = new investmentsClass(
                stock.Name,
                toInvestmentType(stock.Type),
                numericUpDown1.Value,
                stock.Price,
                stock.Price,
                currency.USD,
                DateTime.Today
            );
            totalBam = total;
            bankAccount = (bankAccountClass)comboBox2.SelectedItem;

            DialogResult = DialogResult.OK;
        }

        private static investmentType toInvestmentType(string type)
        {
            switch (type)
            {
                case "Fund":
                    return investmentType.fund;
                case "Bond":
                    return investmentType.bond;
                default:
                    return investmentType.stock;
            }
        }
    }
}
