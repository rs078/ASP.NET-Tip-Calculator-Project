using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TipSplitterApp.Helpers;

public class IndexModel : PageModel
{
    private const string HistoryKey = "TipHistory";

    [BindProperty] public decimal BillAmount { get; set; } = 25.00m;
    [BindProperty] public decimal TipPercent { get; set; } = 18.0m;
    [BindProperty] public int People { get; set; } = 2;

    public bool Calculated { get; set; }

    public decimal TipAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PerPerson { get; set; }

    // ✅ This is what your Index.cshtml is expecting
    public List<BillRecord> History { get; set; } = new();

    public void OnGet()
    {
        History = LoadHistory();
        Calculated = false;
    }

    public void OnPost()
    {
        History = LoadHistory();

        if (BillAmount < 0) BillAmount = 0;
        if (TipPercent < 0) TipPercent = 0;
        if (People < 1) People = 1;

        TipAmount = BillAmount * (TipPercent / 100m);
        TotalAmount = BillAmount + TipAmount;
        PerPerson = TotalAmount / People;

        var record = new BillRecord
        {
            CreatedAt = DateTime.Now,
            BillAmount = BillAmount,
            TipPercent = TipPercent,
            People = People,
            TipAmount = TipAmount,
            TotalAmount = TotalAmount,
            PerPerson = PerPerson
        };

        History.Insert(0, record);

        // Optional: cap history
        if (History.Count > 25)
            History = History.Take(25).ToList();

        SaveHistory(History);

        Calculated = true;
    }

    private List<BillRecord> LoadHistory()
        => HttpContext.Session.GetJson<List<BillRecord>>(HistoryKey) ?? new List<BillRecord>();

    private void SaveHistory(List<BillRecord> history)
        => HttpContext.Session.SetJson(HistoryKey, history);

    public class BillRecord
    {
        public DateTime CreatedAt { get; set; }
        public decimal BillAmount { get; set; }
        public decimal TipPercent { get; set; }
        public int People { get; set; }
        public decimal TipAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PerPerson { get; set; }
    }
}