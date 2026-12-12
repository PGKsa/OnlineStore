namespace OnlineStore
{
    public class CartLine
    {
        public int BookId { get; init; }
        public string Title { get; init; } = "";
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Subtotal => UnitPrice * Quantity;

        public override string ToString() => $"{BookId} | {Title} | Qty: {Quantity} | ${Subtotal}";
    }

    public record OrderInfo(int BuyerId, string FullName, string Phone, string City,
                            string Address, string PaymentMethod, string? Notes);

    public class OutOfStockException : Exception
    {
        public string BookTitle { get; }

        public OutOfStockException(string bookTitle) : base($"Not enough stock: {bookTitle}")
        {
            BookTitle = bookTitle;
        }
    }
}
