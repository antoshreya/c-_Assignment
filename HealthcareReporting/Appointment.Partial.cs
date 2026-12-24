namespace HealthcareReporting;

public partial class Appointment
{
    public partial Appointment(
        int appointmentId,
        string patientName,
        string doctorName,
        string department,
        decimal amount,
        string status)
    {
        AppointmentId = appointmentId;
        PatientName = patientName;
        DoctorName = doctorName;
        Department = department;
        Amount = amount;
        Status = status;
    }
}