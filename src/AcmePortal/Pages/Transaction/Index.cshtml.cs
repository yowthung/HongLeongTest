

using AcmePortal.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AcmePortal.Pages.Transaction;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _db;

    public IndexModel(ApplicationDbContext db)
    {
        _db = db;
    }

    // Storage buckets for UI binding
    public List<Model.Transaction> PurchaseTransactions { get; set; } = new();

    public async Task OnGetAsync()
    {
        // 1. Fetch retail sales activity records, newest first
        PurchaseTransactions = await _db.Transactions
            .OrderByDescending(t => t.DateOfPurchase)
            .ToListAsync();
    }
}