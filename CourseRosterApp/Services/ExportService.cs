using System.Text;
using System.Text.Json;
using CourseRosterApp.Models;
using CourseRosterApp.Serialization;

namespace CourseRosterApp.Services
{
    public class ExportService
    {
        public void ExportToJson(List<Learner> learners)
        {
            Directory.CreateDirectory("Exports");

            string json = JsonSerializer.Serialize(
                learners,
                RosterJsonContext.Default.ListLearner
            );

            File.WriteAllText("Exports/roster.json", json);

            Console.WriteLine("JSON exported successfully");
        }

        public void ExportToCsv(List<Learner> learners)
        {
            Directory.CreateDirectory("Exports");

            StringBuilder csv = new StringBuilder();

            csv.AppendLine("Id,Name,Age,RegistrationTime,CourseName");

            foreach (Learner learner in learners)
            {
                csv.AppendLine(
                    learner.Id + "," +
                    learner.Name + "," +
                    learner.Age + "," +
                    learner.RegistrationTime + "," +
                    learner.CourseName
                );
            }

            File.WriteAllText(
                "Exports/roster.csv",
                csv.ToString(),
                Encoding.UTF8
            );

            Console.WriteLine("CSV exported successfully");
        }
    }
}