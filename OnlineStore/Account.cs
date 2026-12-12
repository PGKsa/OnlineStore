using System;
using System.Collections.Generic;
using System.Text;

namespace OnlineStore
{
    public class Account
    {
        public int AccountId { get; }
        public string AccountName { get; }
        private string AccountEmail { get; }
        private List<Product> ProductList { get; set; }

        public Account(int accountId, string accountName, string accountEmail)
        {
            AccountId = accountId;
            AccountName = accountName;
            AccountEmail = accountEmail;
            ProductList = new List<Product>();
        }
    }
}
