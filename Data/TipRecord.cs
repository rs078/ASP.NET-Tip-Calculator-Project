using System.ComponentModel.DataAnnotations;

namespace New_folder__2_.Data;

// Each row in the TipRecords table maps to one instance of this class.
// EF Core reads the properties and creates the SQL columns automatically.
public class TipRecord
{
    [Key]                          // PRIMARY KEY — EF auto-increments this
    public int Id { get; set; }

    public DateTime CreatedAt { get; set; }
    public decimal BillAmount { get; set; }
    public decimal TipPercent { get; set; }
    public int People { get; set; }
    public decimal TipAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PerPerson { get; set; }
}
