namespace New_folder__2_.Models;

// The Model — holds all data flowing between the Controller and the View.
// MVC keeps data separate from both logic and presentation.
public class TipModel
{
    // Inputs — populated from the submitted form
    public decimal BillAmount { get; set; } = 0;
    public decimal TipPercent { get; set; } = 18.0m;
    public int     People     { get; set; } = 1;

    // Outputs — calculated by the Controller, read by the View
    public decimal TipAmount   { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PerPerson   { get; set; }
    public bool    Calculated  { get; set; }
}
