using System;
using System.Collections.Generic;

namespace ApexPOS.Shared.Models
{
    public class Sale
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string TransactionId { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;
        public decimal Subtotal { get; set; }
        public decimal Tax { get; set; }
        public decimal Discount { get; set; }
        public decimal Total { get; set; }
        public string PaymentMethod { get; set; } = "Cash"; // Cash, Card, Digital
        public string Status { get; set; } = "Completed"; // Completed, Refunded
        public Guid? CustomerId { get; set; }
        public List<SaleItem> Items { get; set; } = new List<SaleItem>();
    }
}
