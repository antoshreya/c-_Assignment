

using Microsoft.Extensions.Logging;
using System;
// ques 1) Create an AttendanceRecord as a positional record  compare equality behaviour.
namespace AttendanceManagement
{
    // Positional record
    public record AttendanceRecord(
        int StudentId,
        DateOnly AttendanceDate,
        bool IsPresent
    );

    internal class Program
    {
        static void Main(string[] args)
        {
         
            AttendanceRecord record1 =
                new(101, new DateOnly(2026, 11, 30), true);

            AttendanceRecord record2 =
                new(101, new DateOnly(2026, 11, 30), true);

            AttendanceRecord record3 =
                new(102, new DateOnly(2026, 11, 30), false);
            Console.WriteLine("ATTENDANCE DETAILS");
            Console.WriteLine("Student ID: " + record1.StudentId);
            Console.WriteLine("Date: " + record1.AttendanceDate);
            Console.WriteLine("Present: " + record1.IsPresent);

            
            Console.WriteLine("\nEQUALITY COMPARISON");
            Console.WriteLine(record1 == record2);
            Console.WriteLine(record1 == record3);


            // Q2: Attendance percentage and grade calculation
            
            Console.Write("\n Enter attendance percentage: ");
            int attendance = Convert.ToInt32(Console.ReadLine());

            string grade = attendance switch
            {
                >= 90 and <= 100 => "Excellent",
                >= 75 => "Good",
                >= 60 => "Average",
                >= 0 => "Poor",
                _ => "Invalid attendance percentage"
            };

            Console.WriteLine("Attendance Grade: " + grade);


            // ques 3: Partial class report

            TrainingReport report = new TrainingReport();

            report.ReportId = 1;
            report.ReportName = "November Attendance Report";
            report.TotalStudents = 50;
            report.PresentStudents = 45;
            report.DisplayReport();

            // q4 ) Validate input with guard clauses and throw custom exceptions with inner exceptions; log with ILogger.


            using var loggerFactory = LoggerFactory.Create(
                builder => builder.AddConsole()
            );

            ILogger<Program> logger =
                loggerFactory.CreateLogger<Program>();

            AttendanceValidator validator = new AttendanceValidator();

            Console.WriteLine("\nATTENDANCE VALIDATION");

            Console.Write("Enter total students: ");
            string totalInput = Console.ReadLine() ;

            Console.Write("Enter present students: ");
            string presentInput = Console.ReadLine() ;

            try
            {
                validator.ValidateAttendance(totalInput, presentInput);

                Console.WriteLine("Attendance details are valid.");
            }
            catch (AttendanceException ex)
            {
                logger.LogError(ex, "Attendance validation failed.");

                Console.WriteLine("Error: " + ex.Message);
            }

            // Q5: Covariance and Contravariance

            VarianceExample example = new VarianceExample();

            example.DemonstrateVariance();
        }
    }
}
