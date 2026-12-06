using OnlineStore;
using System;
using System.Collections.Generic;
using System.Text;

namespace OnlineStore
{
    public class Book
    {
        public Book() { }
        public int BookId { get; set; }
        public string BookTitle { get; set; }
        public decimal BookPrice { get; set; }
        public int Quantity { get; set; }
        public int SellerId { get; set; }
        public string Title { get => BookTitle; set => BookTitle = value; }
        public decimal Price { get => BookPrice; set => BookPrice = value; }
    
        public Book(int bookId, string bookTitle, decimal BookPrice, int quantity, int SellerId)
        {
            this.BookId = bookId;
            this.BookTitle = bookTitle;
            this.BookPrice = BookPrice;
            this.Quantity = quantity;
            this.SellerId = SellerId;
        }

    }

}
public class Product : Book { }
public class product : Book { }

