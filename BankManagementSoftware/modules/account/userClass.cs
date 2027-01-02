using System;
using System.Collections.Generic;
using System.Text;

namespace BankManagementSoftware.modules.account
{
    public class userClass
    {
        public Guid UUID { get; set; }
        public string userName { get; set; } // this is used for login
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string email { get; set; }
        public string phoneNumber { get; set; }
        public string password { get; set; }
        public DateTime dateOfBirth { get; set; }
        public DateTime dateOfCreation = DateTime.Now;
        public bool isAdmin { get; set; }
        public bool isLocked { get; set; }
        public List<bankAccountClass> accounts { get; set; } = new List<bankAccountClass>();
        public List<investmentsClass> investments { get; set; } = new List<investmentsClass>();

        public userClass() { }

        public userClass(
            string userName,
            string firstName,
            string lastName,
            string email,
            string phoneNumber,
            string password,
            DateTime dateOfBirth,
            bool isAdmin,
            List<bankAccountClass> accounts,
            List<investmentsClass> investments
        )
        {
            this.userName = userName;
            this.firstName = firstName;
            this.lastName = lastName;
            this.email = email;
            this.phoneNumber = phoneNumber;
            this.password = password;
            this.dateOfBirth = dateOfBirth;
            this.isAdmin = isAdmin;
            this.accounts = accounts;
            this.investments = investments;
        }
    }
}
