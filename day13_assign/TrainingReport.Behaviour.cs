namespace AttendanceManagement
{
    public partial class TrainingReport
    {
        public double CalculateAttendancePercentage()
        {
            if (TotalStudents == 0)
            {
                return 0;
            }

            return (double)PresentStudents / TotalStudents * 100;
        }

        public void DisplayReport()
        {
            Console.WriteLine("REPORT DETAILS");
            Console.WriteLine("Report ID: " + ReportId);
            Console.WriteLine("Report Name: " + ReportName);
            Console.WriteLine("Total Students: " + TotalStudents);
            Console.WriteLine("Present Students: " + PresentStudents);
            Console.WriteLine("Attendance Percentage: " +
                              CalculateAttendancePercentage() + "%");
        }
    }
}