
using CourseRosterApp.Models;
using CourseRosterApp.Services;

namespace CourseRosterApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // ques 1 PriorityQueue implementation

            WaitlistService waitlist = new WaitlistService();

            waitlist.AddLearner(new Learner(
                101, "Arun", 22, new DateTime(2026, 12, 1, 9, 30, 0), "C#"));

            waitlist.AddLearner(new Learner(
                102, "Priya", 25, new DateTime(2026, 12, 1, 9, 10, 0), "C#"));

            waitlist.AddLearner(new Learner(
                103, "Karthik", 30, new DateTime(2026, 12, 1, 9, 10, 0), "C#"));

            Console.WriteLine("\nPromoting learners:");

            waitlist.PromoteLearner();
            waitlist.PromoteLearner();
            waitlist.PromoteLearner();
            waitlist.PromoteLearner();


            // ques : Remove duplicate registrations

            List<Learner> learners = new List<Learner>
            {
                new Learner(101, "Arun", 22, new DateTime(2026, 12, 1, 9, 0, 0), "C#"),
                new Learner(102, "Priya", 25, new DateTime(2026, 12, 1, 9, 5, 0), "C#"),
                new Learner(103, "Karthik", 30, new DateTime(2026, 12, 1, 9, 10, 0), "C#"),
                new Learner(101, "Arun", 22, new DateTime(2026, 12, 1, 9, 0, 0), "C#"),
                new Learner(104, "Divya", 24, new DateTime(2026, 12, 1, 9, 15, 0), "C#"),
                new Learner(102, "Priya", 25, new DateTime(2026, 12, 1, 9, 5, 0), "C#")
            };

            RegistrationService service = new RegistrationService();

            List<Learner> uniqueLearners = service.RemoveDuplicates(learners);

            Console.WriteLine("\nUnique registrations:");

            foreach (Learner learner in uniqueLearners)
            {
                Console.WriteLine(learner.Id + " - " + learner.Name);
            }


            // FrozenSet for prerequisite courses

            PrerequisiteService prerequisiteService = new PrerequisiteService();

            prerequisiteService.DisplayPrerequisites();

            Console.WriteLine();

            Console.WriteLine(
                prerequisiteService.CheckPrerequisite("C# Basics")
            );

            Console.WriteLine(
                prerequisiteService.CheckPrerequisite("Java")
            );

            //ques 4 Export roster

            ExportService exportService = new ExportService();

            exportService.ExportToJson(uniqueLearners);

            exportService.ExportToCsv(uniqueLearners);

            // ques 5) Archive exported files

            ArchiveService archiveService = new ArchiveService();

            archiveService.ArchiveExports();
        }
    }
}
