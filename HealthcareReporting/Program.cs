using System;
using System.Collections.Generic;

HealthcareReport report = new HealthcareReport();

report.Title = "Monthly Healthcare Report";

Console.WriteLine(report.Title);

foreach (var department in report.Departments)
{
    Console.WriteLine(department);
}

List<Report> reports =
[
    new Report(5000),
    new Report(7000),
    new Report(3000)
];

Console.WriteLine("Total Revenue: " + reports.TotalRevenue);
Console.WriteLine("Report Count: " + reports.ReportCount);

ReportService service = new ReportService();