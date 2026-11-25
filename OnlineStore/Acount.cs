using System;
using System.Collections.Generic;
using System.Text;

namespace OnlineStore
{
    internal abstract class Acount
    {
        private int accountId { get; }
        private string AccountEmail { get; }
        private string AccountHashedPassword { get; }
        private string AccountSalt { get; }

        public Acount(int accountId, string accountEmail, string accountHashedPassword, string accountSalt)
        {
            this.accountId = accountId;
            this.AccountEmail = accountEmail;
            this.AccountHashedPassword = accountHashedPassword;
            this.AccountSalt = accountSalt;
        }
    }
}
