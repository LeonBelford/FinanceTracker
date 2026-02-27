using System.ComponentModel.DataAnnotations;

namespace financeBackend;

public class Subscriptions
{
    [Key]
    public int Id { get; set; }
    public string SubscriptionName { get; set; } = string.Empty;
    public string? SubscriptionDescription { get; set; }
    public double SubscriptionAmount { get; set; }

    public Subscriptions() { }
    public Subscriptions(string n, string d, double a)
    {
        SubscriptionName = n;
        SubscriptionDescription = d;
        SubscriptionAmount = a;
    }
}
