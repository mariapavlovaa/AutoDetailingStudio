namespace AutoDetailingStudio.ViewModels.Subscription;

public class SubscriptionEditViewModel : SubscriptionCreateViewModel
{
    public string Id { get; set; } = null!;

    public bool IsActive { get; set; }
}