using System;
using System.Collections.Generic;
using System.Text;

namespace OnlineStore
{
    internal abstract class Acount
    {
        private int accountId { get; }
        private string AccountEmail { get; }
        private string AccountPassword{ get; }
        public Acount(int accountId, string accountEmail, string accountPassword)
        {
            this.accountId = accountId;
            this.AccountEmail = accountEmail;
            this.AccountPassword = accountPassword;
        }
    }
}
