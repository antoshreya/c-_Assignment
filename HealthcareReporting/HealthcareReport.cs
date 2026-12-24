using System;
using System.Collections.Generic;
using System.Linq;

// Feature 1: Field Keyword
public class HealthcareReport
{
    public string Title
    {
        get;
        set => field = value
            ?? throw new ArgumentNullException();
    }

    // Feature 3: Collection Expressions
    public List<string> Departments =
    [
        "Cardiology",
        "Neurology",
        "Dermatology"
    ];
}

// Feature 2: Extension Members
public record Report(decimal Revenue);

public static class ReportExtensions
{
    extension(IEnumerable<Report> reports)
    {
        public decimal TotalRevenue =>
            reports.Sum(r => r.Revenue);

        public int ReportCount =>
            reports.Count();
    }
}

// Feature 4: Partial Constructors
public partial class ReportService
{
    public partial ReportService();
}

public partial class ReportService
{
    public partial ReportService()
    {
        Console.WriteLine(
            "Healthcare Reporting Service Initialized"
        );
    }
}