
namespace HealthcareReporting;

public partial class Appointment
{
    public int AppointmentId { get; set; }

    // C# 14 Field Keyword
    public string PatientName
    {
        get;
        set => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public string DoctorName { get; set; } = "";

    public string Department { get; set; } = "";

    public decimal Amount { get; set; }

    public string Status { get; set; } = "";

    // C# 14 Partial Constructor Declaration
    public partial Appointment(
        int appointmentId,
        string patientName,
        string doctorName,
        string department,
        decimal amount,
        string status);
}
