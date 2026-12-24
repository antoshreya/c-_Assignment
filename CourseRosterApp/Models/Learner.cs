namespace CourseRosterApp.Models
{
    public class Learner
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public DateTime RegistrationTime { get; set; }
        public string CourseName { get; set; }

        public Learner(int id, string name, int age,
                       DateTime registrationTime, string courseName)
        {
            Id = id;
            Name = name;
            Age = age;
            RegistrationTime = registrationTime;
            CourseName = courseName;
        }
    }
}