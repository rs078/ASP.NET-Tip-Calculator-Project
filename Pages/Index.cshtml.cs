using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class IndexModel : PageModel
{
    [BindProperty] public decimal BillAmount { get; set; } = 0;
    [BindProperty] public decimal TipPercent { get; set; } = 18.0m;
    [BindProperty] public int     People     { get; set; } = 1;

    public decimal TipAmount   { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PerPerson   { get; set; }
    public bool    Calculated  { get; set; }

    public void OnGet() { }

    public IActionResult OnPost()
    {
        if (BillAmount < 0) BillAmount = 0;
        if (TipPercent < 0) TipPercent = 0;
        if (People     < 1) People     = 1;

        TipAmount   = BillAmount * (TipPercent / 100m);
        TotalAmount = BillAmount + TipAmount;
        PerPerson   = TotalAmount / People;
        Calculated  = true;

        return Page();
    }
}
