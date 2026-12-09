namespace AutoDetailingStudio.Services.Data.Subscription.Response;

public class SubscriptionGetAllDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public decimal Price { get; set; }
    public bool IsActive { get; set; }
}