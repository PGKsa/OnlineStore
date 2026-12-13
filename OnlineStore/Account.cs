using System;
using System.Collections.Generic;
using System.Text;

namespace OnlineStore
{
    public class Account
    {
        public int AccountId { get; }
        public string AccountName { get; }
        public string AccountEmail { get; }
        public List<Book> BookList { get; set; }

        public Account(int accountId, string accountName, string accountEmail)
        {
            AccountId = accountId;
            AccountName = accountName;
            AccountEmail = accountEmail;
            BookList = new List<Book>();
        }
    }
}
