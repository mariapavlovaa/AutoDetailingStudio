namespace AutoDetailingStudio.Services.Data.Service.Response;

public class ServiceGetAllDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public decimal Price { get; set; }

    public string? ImageUrl { get; set; }
}