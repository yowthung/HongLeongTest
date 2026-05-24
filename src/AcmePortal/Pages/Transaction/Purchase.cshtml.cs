using AcmePortal.Common;
using AcmePortal.Data;
using AcmePortal.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace AcmePortal.Pages.Transaction;

public class PurchaseModel : PageModel
{
    private readonly ApplicationDbContext _db;

    public PurchaseModel(ApplicationDbContext db)
    {
        _db = db;
    }

    // UI Bindings
    public List<Product> ActiveInventory { get; set; } = new();
    public List<Model.Customer> ActiveCustomer { get; set; } = new();
    public List<AcmePortal.Model.Transaction> TransactionHistory { get; set; } = new();

    [BindProperty]
    public TransactionInput NewOrder { get; set; } = new();

    [TempData]
    public string? SuccessMessage { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }

    public class TransactionInput
    {
        [Required(ErrorMessage = "Please select a product.")]
        public int SelectedProductId { get; set; }

        [Required(ErrorMessage = "Customer name is required.")]
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        [Range(1, 1000, ErrorMessage = "Quantity must be between 1 and 1000.")]
        public int Quantity { get; set; }
    }

    public async Task OnGetAsync()
    {
        // Hydrate UI elements
        ActiveInventory = await _db.Products.ToListAsync();
        ActiveCustomer = await _db.Customers.ToListAsync();
        TransactionHistory = await _db.Transactions.OrderByDescending(t => t.DateOfPurchase).ToListAsync();

        // Seed mock inventory items automatically if SQLite is empty
        if (!ActiveInventory.Any())
        {
            _db.Products.AddRange(
                new Product { Name = "iPhone 15 Pro", Price = 999.00m, Quantity = 15 },
                new Product { Name = "PlayStation 5", Price = 499.00m, Quantity = 5 },
                new Product { Name = "Mechanical Keyboard", Price = 120.00m, Quantity = 50 }
            );
            await _db.SaveChangesAsync();
            ActiveInventory = await _db.Products.ToListAsync();
        }
    }

    public async Task<IActionResult> OnPostProcessPurchaseAsync()
    {
        if (!ModelState.IsValid)
        {
            await OnGetAsync();
            return Page();
        }

        // 1. Fetch matching product profile
        var product = await _db.Products.FindAsync(NewOrder.SelectedProductId);
        if (product == null)
        {
            ErrorMessage = "Selected product does not exist.";
            return RedirectToPage();
        }

        // 2. Business Rule Validation: Inventory constraints
        if (NewOrder.Quantity > product.Quantity)
        {
            ErrorMessage = $"Transaction Rejected: Order quantity ({NewOrder.Quantity}) exceeds current available stock ({product.Quantity}) for {product.Name}.";
            return RedirectToPage();
        }

        // 3. Auto-Calculate Total Price & Generate Reference Key
        decimal calculatedTotal = product.Price * NewOrder.Quantity;
        string referenceNum = $"TXN-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}";

        // 4. Record the transaction entry
        var transaction = new Model.Transaction
        {
            ReferenceNumber = referenceNum,
            CustomerName = NewOrder.CustomerName,
            ProductId = product.Id,
            ProductName = product.Name,
            Quantity = NewOrder.Quantity,
            TotalPrice = calculatedTotal,
            DateOfPurchase = DateTime.UtcNow
        };

        // 5. Deduct product quantity from physical inventory
        product.Quantity -= NewOrder.Quantity;

        // 6. Queue modifications to unit of work
        _db.Transactions.Add(transaction);

        _db.AuditLogs.Add(new AuditLog
        {
            EntityName = "Transaction",
            EntityId = transaction.Id.ToString(),
            Action = AuditType.Created,
            ChangedBy = User.Identity!.Name!,
            ChangedAt = DateTime.UtcNow
        });


        // 7. Save changes triggers our Interceptor to write audit database records & NLog strings concurrently
        await _db.SaveChangesAsync();

     

        SuccessMessage = $"Transaction processed successfully! Ref: {referenceNum}. Stock updated.";
        return RedirectToPage();
    }
}
