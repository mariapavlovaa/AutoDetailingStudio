namespace AutoDetailingStudio.ViewModels.Subscription;

public class SubscriptionAllViewModel
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
    public bool IsActive { get; set; }
}