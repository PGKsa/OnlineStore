using System;
using System.Collections.Generic;
using System.Text;

namespace OnlineStore
{
    internal class Product
    {
        int ProductId { get; }
        string ProductTitle { get; set; }
        string ProductDescription { get; set; }
        decimal ProductPrice { get; set; }
        int ProductQuantity { get; set; }
        decimal ProductDiscount { get; set; }

        public Product(int productId, string productTitle, string productDescription, decimal productPrice, int productQuantity, decimal productDiscount)
        {
            this.ProductId = productId;
            this.ProductTitle = productTitle;
            this.ProductDescription = productDescription;
            this.ProductPrice = productPrice;
            this.ProductQuantity = productQuantity;
            this.ProductDiscount = productDiscount;
        }

    }
}
