using System.ComponentModel.DataAnnotations;

namespace AcmePortal.Model
{
    public class Transaction
    {
        public int Id { get; set; }
        public string ReferenceNumber { get; set; } = string.Empty; // Unique Ref
        public DateTime DateOfPurchase { get; set; } = DateTime.UtcNow;

        [Required]
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty; // Snapshotted for history

        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
    }
}


