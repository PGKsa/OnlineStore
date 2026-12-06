using System;
using System.Collections.Generic;
using System.Text;

namespace OnlineStore
{
    public class Acount
    {
        private int accountId { get; }
        private string AccountEmail { get; }
        private string AccountPassword{ get; }
        private List<Product> productList { get; set; }

        public Acount(int accountId, string accountEmail, string accountPassword, List<product> productList)
        {
            this.accountId = accountId;
            this.AccountEmail = accountEmail;
            this.AccountPassword = accountPassword;
            this.productList = productList;
        }
    }
}
