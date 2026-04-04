using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using New_folder__2_.Data;

public class IndexModel : PageModel
{
    private readonly TipDbContext _db;

    // ASP.NET Core injects TipDbContext automatically via the constructor.
    // This is called Dependency Injection — the framework handles creating
    // and disposing the DbContext for each request.
    public IndexModel(TipDbContext db)
    {
        _db = db;
    }

    [BindProperty] public decimal BillAmount { get; set; } = 25.00m;
    [BindProperty] public decimal TipPercent { get; set; } = 18.0m;
    [BindProperty] public int People { get; set; } = 2;

    public bool Calculated { get; set; }
    public decimal TipAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PerPerson { get; set; }

    // List of TipRecord rows fetched from the database
    public List<TipRecord> History { get; set; } = new();

    // async/await: the page waits for the DB query to finish without
    // blocking the server thread — standard pattern for DB-backed pages.
    public async Task OnGetAsync()
    {
        History = await _db.TipRecords
            .OrderByDescending(r => r.CreatedAt)
            .Take(25)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (BillAmount < 0) BillAmount = 0;
        if (TipPercent < 0) TipPercent = 0;
        if (People < 1) People = 1;

        TipAmount = BillAmount * (TipPercent / 100m);
        TotalAmount = BillAmount + TipAmount;
        PerPerson = TotalAmount / People;

        // Create a new row and add it to EF Core's change tracker
        var record = new TipRecord
        {
            CreatedAt  = DateTime.Now,
            BillAmount = BillAmount,
            TipPercent = TipPercent,
            People     = People,
            TipAmount  = TipAmount,
            TotalAmount = TotalAmount,
            PerPerson  = PerPerson
        };

        _db.TipRecords.Add(record);

        // SaveChangesAsync writes the INSERT SQL to the database
        await _db.SaveChangesAsync();

        // Reload history so the new row shows up immediately
        History = await _db.TipRecords
            .OrderByDescending(r => r.CreatedAt)
            .Take(25)
            .ToListAsync();

        Calculated = true;
        return Page();
    }
}
