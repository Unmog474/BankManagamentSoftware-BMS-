using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Design;
using System.Text;
using System.Windows.Forms;
using BankManagementSoftware.modules;
using BankManagementSoftware.modules.account;

namespace BankManagementSoftware.view.cardCreation
{
    public partial class cardCreation : Form
    {
        private readonly userClass currentUser;
        private List<bankAccountClass> userAccounts => currentUser.accounts;
        private bankAccountClass selectedAccount;
        private cardType selectedType = cardType.debit;
        private cardsClass? card;

        public cardCreation(userClass user)
        {
            InitializeComponent();
            currentUser = user;
        }

        private void cardCreation_Load(object sender, EventArgs e)
        {
            linkedAccountSelect.DataSource = userAccounts;
            linkedAccountSelect.DisplayMember = "accountNumber";
            holderTxtb.Text = $"{currentUser.firstName} {currentUser.lastName}";

            updateDisplayInfo(card);
        }

        private void updateDisplayInfo(cardsClass card)
        {
            if (card == null)
            {
                cardNumberDisplay.Text = "XXXX XXXX XXXX XXXX";
                nameDisplay.Text = "XXXXX XXXXXX";
                label22.Text = "XXX"; // label22 is the CVC it just refuses  to change name with out crashing
                expDateDisplay.Text = "XX/XX";

                cardNumberTxtb.Text = "";
                cvcTxtb.Text = "";
                expTxtb.Text = "";
                return;
            }
            cardNumberDisplay.Text = card.cardNumber;
            nameDisplay.Text = $"{currentUser.firstName} {currentUser.lastName}";
            label22.Text = card.cvc; // label22 is the CVC it just refuses  to change name with out crashing
            expDateDisplay.Text = card.expirationDate.ToString("MM/yy");

            cardNumberTxtb.Text = card.cardNumber;
            cvcTxtb.Text = card.cvc;
            expTxtb.Text = card.expirationDate.ToString("MM/yy");
        }

        private void rbDebit_CheckedChanged(object sender, EventArgs e)
        {
            if (rbDebit.Checked)
            {
                panel4.BackgroundImage = Properties.Resources.card_front_debit;
                panel5.BackgroundImage = Properties.Resources.card_back_debit;
                selectedType = cardType.debit;

                if (linkedAccountSelect.SelectedItem is bankAccountClass account)
                {
                    selectedAccount = account;
                }
                card = cardsClass.generateCard(selectedType, selectedAccount.ownerId);
                updateDisplayInfo(card);
            }
        }

        private void rbCredit_CheckedChanged(object sender, EventArgs e)
        {
            if (rbCredit.Checked)
            {
                panel4.BackgroundImage = Properties.Resources.card_front_prepaid;
                panel5.BackgroundImage = Properties.Resources.card_back_prepaid; //ignore prepaid i like green better than purple
                selectedType = cardType.credit;

                if (linkedAccountSelect.SelectedItem is bankAccountClass account)
                {
                    selectedAccount = account;
                }
                card = cardsClass.generateCard(selectedType, selectedAccount.ownerId);
                updateDisplayInfo(card);
            }
        }

        private void rbRechargable_CheckedChanged(object sender, EventArgs e)
        {
            if (rbRechargable.Checked)
            {
                panel4.BackgroundImage = Properties.Resources.card_front_rechargeable;
                panel5.BackgroundImage = Properties.Resources.card_back_rechargeable;
                selectedType = cardType.rechargable;

                if (linkedAccountSelect.SelectedItem is bankAccountClass account)
                {
                    selectedAccount = account;
                }
                card = cardsClass.generateCard(selectedType, selectedAccount.ownerId);
                updateDisplayInfo(card);
            }
        }

        private void reGenerateBtn_Click(object sender, EventArgs e)
        {
            if (card == null)
            {
                return;
            }
            card = cardsClass.generateCard(selectedType, selectedAccount.ownerId);
            updateDisplayInfo(card);
        }

        private void CancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public cardsClass? CreatedCard { get; private set; }
        public bankAccountClass? LinkedAccount { get; private set; }

        private void button2_Click(object sender, EventArgs e) //confirm button
        {
            if (card == null || linkedAccountSelect.SelectedItem is not bankAccountClass account)
            {
                MessageBox.Show("Select an account and a card type first.");
                return;
            }

            CreatedCard = card;
            LinkedAccount = account;
            DialogResult = DialogResult.OK;
        }
    }
}
