using OnlineStore;
using System;
using System.Collections.Generic;
using System.Text;

namespace OnlineStore
{
    public class Book
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int SellerId { get; set; }
        
        public Book(int bookId, string bookTitle, decimal BookPrice, int quantity, int SellerId)
        {
            this.BookId = bookId;
            this.Title = bookTitle;
            this.Price = BookPrice;
            this.Quantity = quantity;
            this.SellerId = SellerId;
        }

    }

}