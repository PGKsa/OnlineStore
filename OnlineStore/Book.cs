using System;
using System.Collections.Generic;
using System.Text;

namespace OnlineStore
{
    public class Book
    {
        public int BookId { get; }
        public string BookTitle { get; set; }
        public decimal BookPrice { get; set; }
        public int Quantity { get; set; }
        public int SellerId { get; }

        public Book(int bookId, string bookTitle, decimal BookPrice, int quantity, int SellerId)
        {
            this.BookId = bookId;
            this.BookTitle = bookTitle;
            this.BookPrice = bookPrice;
            this.Quantity = quantity;
            this.SellerId = sellerId;
        }

    }
}
