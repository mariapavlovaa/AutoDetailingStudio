using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AutoDetailingStudio.Data.Models;


namespace AutoDetailingStudio.Data.Configuration;

public class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
{
    private readonly List<Subscription> subscriptions = new List<Subscription>
    {
        new Subscription
        {
            Id = Guid.Parse("a4c80e71-89b2-4d63-91f5-26e83b7c104d"),
            Name = "Basic",
            Description = "Basic car care subscription with a 5% discount on all services.",
            Price = 29.99m,
            DiscountPercent = 0.05m,
            IsActive = true
        },
        new Subscription
        {
            Id = Guid.Parse("b7d92f83-36a1-4e52-8c74-19f60a5d238e"),
            Name = "Premium",
            Description = "Premium car care subscription with a 10% discount on all services.",
            Price = 59.99m,
            DiscountPercent = 0.10m,
            IsActive = true
        },
        new Subscription
        {
            Id = Guid.Parse("c6e14a95-57d3-4f81-a269-38b72c9e406f"),
            Name = "VIP",
            Description = "VIP car care subscription with a 20% discount on all services.",
            Price = 99.99m,
            DiscountPercent = 0.20m,
            IsActive = true
        }
    };

    public void Configure(EntityTypeBuilder<Subscription> builder)
    {
        builder.HasData(subscriptions);
    }
}