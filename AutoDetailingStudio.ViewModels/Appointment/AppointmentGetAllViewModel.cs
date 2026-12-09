using AutoDetailingStudio.Data.Models.Enums;

namespace AutoDetailingStudio.ViewModels.Appointment;

public class AppointmentGetAllViewModel
{
    public string Id { get; set; } = null!;

    public string CarBrand { get; set; } = null!;

    public string RegistrationNumber { get; set; } = null!;

    public string ServiceName { get; set; } = null!;

    public DateTime StartTime { get; set; }

    public AppointmentStatus Status { get; set; }
}