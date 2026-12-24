using CourseRosterApp.Models;

namespace CourseRosterApp.Services
{
    public class RegistrationService
    {
        public List<Learner> RemoveDuplicates(List<Learner> learners)
        {
            HashSet<string> registered = new HashSet<string>();

            List<Learner> uniqueLearners = new List<Learner>();

            int duplicatesRemoved = 0;

            foreach (Learner learner in learners)
            {
                string key = learner.Id + "-" + learner.CourseName;

                if (registered.Add(key))
                {
                    uniqueLearners.Add(learner);
                }
                else
                {
                    duplicatesRemoved++;
                }
            }

            Console.WriteLine("Duplicates removed: " + duplicatesRemoved);

            return uniqueLearners;
        }
    }
}