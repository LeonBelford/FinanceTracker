using System.ComponentModel.DataAnnotations;
using System.Data.Common;

namespace financeBackend;

public class FixCost
{
    [Key]
    public int Id { get; set; }

    public  string FixCostName { get; set; } = string.Empty; 
    public string? FixCostDescription { get; set; }
    public  double FixCostAmount { get; set; }

    public FixCost()
    {}
    public FixCost(string n, string d, double a)
    {
        this.FixCostName = n;
        this.FixCostDescription = d;
        this.FixCostAmount = a;
    }
}
