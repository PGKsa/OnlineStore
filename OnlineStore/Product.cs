using System;
using System.Collections.Generic;
using System.Text;

namespace OnlineStore
{
    public class Product
    {
        public int ProductId { get; }
        public string ProductTitle { get; set; }
        public string ProductDescription { get; set; }
        public decimal ProductPrice { get; set; }
        public int ProductQuantity { get; set; }
        public decimal ProductDiscount { get; set; }
        public Image Image { get; set; }

        public Product(int productId, string productTitle, string productDescription, decimal productPrice, int productQuantity, decimal productDiscount, Image image)
        {
            this.ProductId = productId;
            this.ProductTitle = productTitle;
            this.ProductDescription = productDescription;
            this.ProductPrice = productPrice;
            this.ProductQuantity = productQuantity;
            this.ProductDiscount = productDiscount;
            this.Image = image;
        }

    }
}
