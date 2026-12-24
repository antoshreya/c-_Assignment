
using CourseRosterApp.Models;

namespace CourseRosterApp.Services
{
    public class WaitlistService
    {
        private PriorityQueue<Learner, (DateTime, int)> waitlist = new();

        public void AddLearner(Learner learner)
        {
            waitlist.Enqueue(
                learner,
                (learner.RegistrationTime, -learner.Age)
            );

            Console.WriteLine(learner.Name + " added to waitlist");
        }

        public void PromoteLearner()
        {
            if (waitlist.Count > 0)
            {
                Learner learner = waitlist.Dequeue();

                Console.WriteLine(learner.Name + " promoted");
            }
            else
            {
                Console.WriteLine("No learners in waitlist");
            }
        }
    }
}
