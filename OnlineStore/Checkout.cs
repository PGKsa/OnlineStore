using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace OnlineStore
{
    public partial class Checkout : Form
    {
        private readonly int buyerId;
        private readonly IReadOnlyList<CartLine> lines;

        public int OrderId { get; private set; }
        public decimal OrderTotal { get; private set; }

        public Checkout(int buyerId, string fullName, IReadOnlyList<CartLine> lines)
        {
            InitializeComponent();
            this.buyerId = buyerId;
            this.lines = lines;

            foreach (CartLine line in lines)
            {
                summaryListView.Items.Add(new ListViewItem(new[]
                {
                    line.Title, line.Quantity.ToString(), $"${line.UnitPrice}", $"${line.Subtotal}"
                }));
            }
            totalLabel.Text = $"Total: ${lines.Sum(l => l.Subtotal)}";
            fullNameTextBox.Text = fullName;
        }

        private bool CanConfirm()
        {
            return !string.IsNullOrWhiteSpace(fullNameTextBox.Text)
                && Regex.IsMatch(phoneTextBox.Text.Trim(), @"^05[0-9]{8}\z")
                && !string.IsNullOrWhiteSpace(cityTextBox.Text)
                && !string.IsNullOrWhiteSpace(addressTextBox.Text)
                && (cashRadioButton.Checked || cardRadioButton.Checked);
        }

        private void input_Changed(object sender, EventArgs e)
        {
            confirmButton.Enabled = CanConfirm();
        }

        private void confirmButton_Click(object sender, EventArgs e)
        {
            if (!CanConfirm())
                return;

            string notes = notesTextBox.Text.Trim();
            var info = new OrderInfo(
                buyerId,
                fullNameTextBox.Text.Trim(),
                phoneTextBox.Text.Trim(),
                cityTextBox.Text.Trim(),
                addressTextBox.Text.Trim(),
                cashRadioButton.Checked ? cashRadioButton.Text : cardRadioButton.Text,
                notes.Length == 0 ? null : notes);

            confirmButton.Enabled = false;
            try
            {
                (OrderId, OrderTotal) = DatabaseOperation.SaveOrder(info, lines);
                DialogResult = DialogResult.OK; // closes the dialog
            }
            catch (OutOfStockException ex)
            {
                MessageBox.Show($"الكمية المطلوبة غير متوفرة من الكتاب: {ex.BookTitle}");
                confirmButton.Enabled = CanConfirm();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"تعذر حفظ الطلب. حاول مرة أخرى.\n{ex.Message}");
                confirmButton.Enabled = CanConfirm();
            }
        }
    }
}
