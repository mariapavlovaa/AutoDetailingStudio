using AutoDetailingStudio.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoDetailingStudio.Data.Configuration;

public class ServiceConfiguration : IEntityTypeConfiguration<Service>
{
    private readonly List<Service> services = new List<Service>
    {
        new Service
        {
            Id = Guid.Parse("d92a74b1-38c6-4e15-9f20-7b83a6c502d1"),
            Name = "Exterior Wash",
            Description = "Professional exterior wash, wheel cleaning and drying.",
            ImageUrl = "/images/exterior-wash.jpg",
            Price = 30.00m,
            DurationMinutes = 30,
            IsActive = true
        },
        new Service
        {
            Id = Guid.Parse("e83b65c2-49d7-4f26-a031-8c94b7d613e2"),
            Name = "Interior Cleaning",
            Description = "Vacuuming, dashboard cleaning and interior surface treatment.",
            ImageUrl = "/images/interior-cleaning.jpg",
            Price = 50.00m,
            DurationMinutes = 60,
            IsActive = true
        },
        new Service
        {
            Id = Guid.Parse("f74c56d3-50e8-4037-b142-9da5c8e724f3"),
            Name = "Full Car Wash",
            Description = "Complete exterior and interior vehicle cleaning.",
            ImageUrl = "/images/full-car-wash.jpg",
            Price = 75.00m,
            DurationMinutes = 90,
            IsActive = true
        },
        new Service
        {
            Id = Guid.Parse("a65d47e4-61f9-4148-8253-aeb6d9f835a4"),
            Name = "Interior Detailing",
            Description = "Deep cleaning of seats, carpets and upholstery.",
            ImageUrl = "/images/interior-detailing.jpg",
            Price = 180.00m,
            DurationMinutes = 180,
            IsActive = true
        },
        new Service
        {
            Id = Guid.Parse("b56e38f5-720a-4259-9364-bfc7ea0946b5"),
            Name = "Paint Polishing",
            Description = "Machine polishing to reduce scratches and restore paint gloss.",
            ImageUrl = "/images/paint-polishing.jpg",
            Price = 350.00m,
            DurationMinutes = 300,
            IsActive = true
        },
        new Service
        {
            Id = Guid.Parse("c47f2906-831b-436a-a475-c0d8fb1a57c6"),
            Name = "Ceramic Coating",
            Description = "Application of protective ceramic coating for long-lasting paint protection.",
            ImageUrl = "/images/ceramic-coating.jpg",
            Price = 650.00m,
            DurationMinutes = 480,
            IsActive = true
        }
    };


    public void Configure(EntityTypeBuilder<Service> builder)
    {
        builder.HasData(services);
    }
}