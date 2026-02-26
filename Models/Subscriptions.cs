using System.ComponentModel.DataAnnotations;

namespace financeBackend;

public class Subscriptions
{
    [Key]
    public int Id { get; set; }
    public required string SubscriptionName { get; set; }
    public string? SubscriptionDescription { get; set; }
    public double SubscriptionAmount { get; set; }
}
