using System;
using System.Collections.Generic;
using System.Text;

namespace BankManagementSoftware.modules.account
{
    public class bankAccountClass
    {
        public Guid UUID { get; set; } = Guid.CreateVersion7(); // used for deletion and dataBase work, auto generated here
        public string accountNumber { get; set; } // unique to account instance
        public accountType accountType { get; set; }
        public Guid ownerId { get; set; }
        public List<cardsClass> cards { get; set; } = new List<cardsClass>();
        public decimal balance { get; set; }

        public bankAccountClass() { }

        public bankAccountClass(accountType accountType)
        {
            this.accountType = accountType;
        }
    }

    public enum accountType
    {
        Checking,
        SavingsAccount,
        StudentAccount,
        BusinessAccount,
    };
}
