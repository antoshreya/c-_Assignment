using System.Collections.Frozen;

namespace CourseRosterApp.Services
{
    public class PrerequisiteService
    {
        private FrozenSet<string> prerequisites = new string[]
        {
            "C# Basics",
            "Programming Fundamentals",
            "Object-Oriented Programming"
        }.ToFrozenSet();

        public void DisplayPrerequisites()
        {
            Console.WriteLine("Prerequisite Courses:");

            foreach (string course in prerequisites)
            {
                Console.WriteLine(course);
            }
        }

        public bool CheckPrerequisite(string courseName)
        {
            return prerequisites.Contains(courseName);
        }
    }
}