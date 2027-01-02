using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Channels;
using BankManagementSoftware.modules.account;
using Microsoft.VisualBasic.ApplicationServices;

namespace BankManagementSoftware.modules
{
    public enum cardType
    {
        credit,
        debit,
        rechargable,
    };

    public abstract class cardsClass
    {
        public String cardNumber { get; set; } //functions as ID
        public cardType cardType { get; }
        public String cvc { get; set; }
        public DateTime expirationDate { get; set; }
        public Guid accountId { get; set; } //coresponding account UUID
        public bool isFrozen { get; set; }

        protected cardsClass(cardType cardType, Guid accountId)
        {
            this.cardType = cardType;
            this.accountId = accountId;
            cardNumber = cardNumberGenerator();
            cvc = cvcGenerator();
            expirationDate = DateTime.Today.AddYears(4);
        }

        // card generator
        public static cardsClass generateCard(
            cardType type,
            Guid accountId,
            decimal creditLimit = 1000m
        )
        {
            return type switch
            {
                cardType.credit => new creditCard(accountId, creditLimit),
                cardType.debit => new debitCard(accountId),
                cardType.rechargable => new rechargableCard(accountId),
                _ => throw new ArgumentException("Unknown card type"),
            };
        }

        // card number generation code
        private static string cardNumberGenerator()
        {
            string number = "5" + RandomNumberGenerator.GetInt32(1, 6);

            for (int i = 0; i < 13; i++)
            {
                number += RandomNumberGenerator.GetInt32(0, 10);
            }

            number += luhnCheckDigit(number);

            return number;
        }

        private static int luhnCheckDigit(string number)
        {
            int sum = 0;
            bool doubleIt = true;

            for (int i = number.Length - 1; i >= 0; i--)
            {
                int digit = number[i] - '0';

                if (doubleIt)
                {
                    digit = digit * 2;
                    if (digit > 9)
                    {
                        digit = digit - 9;
                    }
                }

                sum = sum + digit;
                doubleIt = !doubleIt;
            }
            return (10 - sum % 10) % 10;
        }

        private static string cvcGenerator()
        {
            int cvc = RandomNumberGenerator.GetInt32(0, 1000);
            return cvc.ToString("D3");
        }
    }

    public class debitCard : cardsClass
    {
        public debitCard(Guid accountId)
            : base(cardType.debit, accountId) { }
    }

    public class creditCard : cardsClass
    {
        public decimal creditLimit { get; set; }
        public decimal amountOwed { get; set; }

        public creditCard(Guid accountId, decimal creditLimit)
            : base(cardType.credit, accountId)
        {
            this.creditLimit = creditLimit;
        }
    }

    public class rechargableCard : cardsClass
    {
        public decimal cardBalance { get; set; }

        public rechargableCard(Guid accountId)
            : base(cardType.rechargable, accountId) { }
    }
}
