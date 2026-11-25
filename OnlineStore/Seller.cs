using System;
using System.Collections.Generic;
using System.Text;

namespace OnlineStore
{
    internal class Seller : Acount
    {
        List<Product> SellerProducts { get; set; }
        public Seller() : base(0, string.Empty, string.Empty, string.Empty)
        {
            this.SellerProducts = new List<Product>();
        }
    }
}
