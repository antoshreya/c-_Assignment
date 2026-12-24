
namespace HealthcareReporting;

public static class AppointmentExtensions
{
    extension(Appointment appointment)
    {
        public bool IsCompleted =>
            appointment.Status == "Completed";
    }
}
