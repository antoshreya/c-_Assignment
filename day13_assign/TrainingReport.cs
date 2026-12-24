namespace AttendanceManagement
{
    public partial class TrainingReport
    {
        public int ReportId { get; set; }
        public string ReportName { get; set; }
        public int TotalStudents { get; set; }
        public int PresentStudents { get; set; }
    }
}