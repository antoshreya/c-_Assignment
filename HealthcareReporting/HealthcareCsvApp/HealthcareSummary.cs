
using System;
using System.IO;
using System.Linq;

string[] lines = File.ReadAllLines("appointments.csv");

var appointments = lines
    .Skip(1)
    .Select(line => line.Split(','))
    .ToList();

int totalAppointments = appointments.Count;

int completed = appointments.Count(a => a[3] == "Completed");

int pending = appointments.Count(a => a[3] == "Pending");

decimal totalAmount = appointments.Sum(a => decimal.Parse(a[2]));

Console.WriteLine("Healthcare Appointment Summary");
Console.WriteLine("--------------------------------");
Console.WriteLine($"Total Appointments : {totalAppointments}");
Console.WriteLine($"Completed          : {completed}");
Console.WriteLine($"Pending            : {pending}");
Console.WriteLine($"Total Amount       : {totalAmount}");
