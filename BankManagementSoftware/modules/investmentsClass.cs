using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;
using BankManagementSoftware.modules.account;

namespace BankManagementSoftware.modules
{
    public class investmentsClass
    {
        public Guid UUID { get; set; } = Guid.CreateVersion7();
        public string Name { get; set; }
        public investmentType investmentType { get; set; }
        public decimal quantity { get; set; }
        public decimal purchasePrice { get; set; }
        public decimal currentPrice { get; set; }
        public currency currency { get; set; }
        public DateTime purchaseDate { get; set; }
        public decimal currentValue => quantity * currentPrice;
        public decimal profit => (currentPrice - purchasePrice) * quantity;

        public investmentsClass(
            string name,
            investmentType investmentType,
            decimal quantity,
            decimal purchasePrice,
            decimal currentPrice,
            currency curreny,
            DateTime purchesDate
        )
        {
            this.Name = name;
            this.investmentType = investmentType;
            this.quantity = quantity;
            this.purchasePrice = purchasePrice;
            this.currentPrice = currentPrice;
            this.currency = curreny;
            this.purchaseDate = purchesDate;
        }
    }

    public enum investmentType
    {
        stock,
        etf,
        fund,
        bond,
        deposit,
    };

    public enum currency
    {
        EUR,
        BAM,
        USD,
    };
}
