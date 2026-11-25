using System;
using System.Collections.Generic;
using System.Text;

namespace OnlineStore
{
    internal class Customer : Acount
    {
        List<Product> CustomerCart { get; set; }
        
        public Customer() : base(0, string.Empty, string.Empty, string.Empty)
        {
            this.CustomerCart = new List<Product>();
        }
    }
}
