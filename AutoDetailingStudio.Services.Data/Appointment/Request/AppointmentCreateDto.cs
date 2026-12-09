namespace AutoDetailingStudio.Services.Data.Appointment.Request;

public class AppointmentCreateDto
{
    public Guid ServiceId { get; set; }

    public Guid CarId { get; set; }

    public DateTime StartTime { get; set; }

    public string? Notes { get; set; }
}