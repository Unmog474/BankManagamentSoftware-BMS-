using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;
using BankManagementSoftware.modules;
using BankManagementSoftware.modules.account;

namespace BankManagementSoftware.data
{
    public class dataBase
    {
        public static readonly List<String> validKeys = new List<string>
        {
            "asdfghjklzxc",
            "123456789012",
        };
        public event EventHandler? Changed;
        private long _nextAccountNumber = 1000000001;

        private readonly List<userClass> _users = new List<userClass>();
        public IReadOnlyList<userClass> Users => _users;

        public static dataBase Instance { get; } = new dataBase();

        private dataBase()
        {
            AddTestAccounts();
        }

        // get everything
        public List<bankAccountClass> GetAllAccounts()
        {
            return _users.SelectMany(u => u.accounts).ToList();
        }

        public void updateUser(userClass user)
        {
            Changed?.Invoke(this, EventArgs.Empty);
        }

        public List<cardsClass> GetAllCards()
        {
            return GetAllAccounts().SelectMany(a => a.cards).ToList();
        }

        public List<investmentsClass> GetAllInvestments()
        {
            return _users.SelectMany(u => u.investments).ToList();
        }

        // User addition / deletion
        public void AddUser(userClass account)
        {
            account.UUID = Guid.CreateVersion7();
            _users.Add(account);
            Changed?.Invoke(this, EventArgs.Empty);
        }

        public bool RemoveUser(Guid uuid)
        {
            userClass account = _users.FirstOrDefault(a => a.UUID == uuid);
            if (account == null)
                return false;
            _users.Remove(account);
            Changed?.Invoke(this, EventArgs.Empty);
            return true;
        }

        // account addition / deletion
        public void addBankAccount(bankAccountClass bankAccount, userClass owner)
        {
            bankAccount.accountNumber = $"BA39-{_nextAccountNumber++}";

            bankAccount.ownerId = owner.UUID;
            owner.accounts.Add(bankAccount);
            Changed?.Invoke(this, EventArgs.Empty);
        }

        public bool RemoveBankAccount(Guid accountUuid, Guid userUuid)
        {
            userClass selectedUser = _users.FirstOrDefault(a => a.UUID == userUuid);
            if (selectedUser == null)
                return false;

            List<bankAccountClass> userAccounts = selectedUser.accounts;

            bankAccountClass selectedAccount = userAccounts.FirstOrDefault(a =>
                a.UUID == accountUuid
            );
            if (selectedAccount == null)
                return false;

            userAccounts.Remove(selectedAccount);
            Changed?.Invoke(this, EventArgs.Empty);
            return true;
        }

        // fined user by accountNumber
        public string? FindUserByAccountNumber(string accountNumber)
        {
            foreach (userClass user in _users)
            {
                foreach (bankAccountClass account in user.accounts)
                {
                    if (account.accountNumber == accountNumber)
                    {
                        return $"{user.firstName} {user.lastName}";
                    }
                }
            }
            return null;
        }

        // find account by accountNumber
        public bankAccountClass? findAccountByNumber(string accountNumber)
        {
            foreach (userClass user in _users)
            {
                foreach (bankAccountClass account in user.accounts)
                {
                    if (account.accountNumber == accountNumber)
                    {
                        return account;
                    }
                }
            }
            return null;
        }

        // investments
        public void addInvestment(investmentsClass investment, userClass owner)
        {
            owner.investments.Add(investment);
            Changed?.Invoke(this, EventArgs.Empty);
        }

        public bool removeInvestment(Guid investmentUuid, userClass owner)
        {
            investmentsClass investment = owner.investments.FirstOrDefault(i =>
                i.UUID == investmentUuid
            );
            if (investment == null)
                return false;

            owner.investments.Remove(investment);
            Changed?.Invoke(this, EventArgs.Empty);
            return true;
        }

        //remove/add card
        public void addCard(cardsClass card, bankAccountClass account)
        {
            account.cards.Add(card);
            Changed?.Invoke(this, EventArgs.Empty);
        }

        public bool removeCard(String cardNumber, bankAccountClass account)
        {
            cardsClass card = account.cards.FirstOrDefault(a => a.cardNumber == cardNumber);
            if (card == null)
                return false;

            if (card is creditCard cc && cc.amountOwed > 0)
                return false;

            if (card is rechargableCard rc)
                account.balance += rc.cardBalance;

            account.cards.Remove(card);
            Changed?.Invoke(this, EventArgs.Empty);
            return true;
        }

        //Cash transfer
        public bool Transfer(bankAccountClass from, bankAccountClass to, decimal amount)
        {
            if (amount <= 0)
                return false;
            if (from == to)
                return false;
            if (from.balance < amount)
                return false;

            from.balance -= amount;
            to.balance += amount;

            Changed?.Invoke(this, EventArgs.Empty);
            return true;
        }

        // lookup function
        public userClass? FindUserByNameAndPassowrd(string userName, string password) =>
            _users.FirstOrDefault(u => u.userName == userName && u.password == password);

        public userClass? FindUserByUUID(Guid UUID) => _users.FirstOrDefault(u => u.UUID == UUID);

        //Test
        private void AddTestAccounts()
        {
            var admin = new userClass
            {
                userName = "admin",
                firstName = "Amer",
                lastName = "Hodžić",
                email = "amer.hodzic@gmail.com",
                phoneNumber = "061234567",
                password = "Admin123",
                dateOfBirth = new DateTime(1985, 3, 12),
                isAdmin = true,
            };
            AddUser(admin);

            var user = new userClass
            {
                userName = "unmog",
                firstName = "John",
                lastName = "Doe",
                email = "example@gmail.com",
                phoneNumber = "054334188",
                password = "Example123123123",
                dateOfBirth = new DateTime(2000, 6, 14),
            };
            AddUser(user);

            var student = new bankAccountClass(accountType.StudentAccount) { balance = 500 };
            addBankAccount(student, user);
            student.cards.Add(cardsClass.generateCard(cardType.debit, student.UUID));

            var savings = new bankAccountClass(accountType.SavingsAccount) { balance = 2000 };
            addBankAccount(savings, user);
            savings.cards.Add(cardsClass.generateCard(cardType.debit, savings.UUID));
            savings.cards.Add(cardsClass.generateCard(cardType.credit, savings.UUID, 1500m));
            savings.cards.Add(cardsClass.generateCard(cardType.rechargable, savings.UUID));

            var user2 = new userClass
            {
                userName = "emina99",
                firstName = "Emina",
                lastName = "Begić",
                email = "emina.begic@yahoo.com",
                phoneNumber = "063111222",
                password = "EminaSavings99",
                dateOfBirth = new DateTime(1999, 1, 23),
            };
            AddUser(user2);

            var checking = new bankAccountClass(accountType.Checking) { balance = 1000 };
            addBankAccount(checking, user2);
            checking.cards.Add(cardsClass.generateCard(cardType.debit, checking.UUID));

            // John's investments
            user.investments.Add(
                new investmentsClass(
                    "Apple",
                    investmentType.stock,
                    10m,
                    180.00m,
                    195.50m,
                    currency.USD,
                    new DateTime(2025, 3, 10)
                )
            );

            user.investments.Add(
                new investmentsClass(
                    "MSCI World ETF",
                    investmentType.etf,
                    25m,
                    95.00m,
                    88.20m,
                    currency.EUR,
                    new DateTime(2025, 9, 1)
                )
            );

            user.investments.Add(
                new investmentsClass(
                    "Government Bond 2030",
                    investmentType.bond,
                    5m,
                    1000.00m,
                    1012.00m,
                    currency.BAM,
                    new DateTime(2024, 11, 20)
                )
            );

            // Emina's investments
            user2.investments.Add(
                new investmentsClass(
                    "Tesla",
                    investmentType.stock,
                    4m,
                    250.00m,
                    231.40m,
                    currency.USD,
                    new DateTime(2025, 6, 15)
                )
            );

            user2.investments.Add(
                new investmentsClass(
                    "Term Deposit 12M",
                    investmentType.deposit,
                    1m,
                    3000.00m,
                    3090.00m,
                    currency.BAM,
                    new DateTime(2026, 1, 5)
                )
            );
        }
    }
}
