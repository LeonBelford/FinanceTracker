using System.ComponentModel.DataAnnotations;
using System.Data.Common;

namespace financeBackend;

public class FixCost
{
    [Key]
    public int Id { get; set; }
    
    public required string FixCostName { get; set; }
    public string? FixCostDescription { get; set; }
    public required double FixCostAmount { get; set; }
}
