using System;
using System.Collections.Generic;
using System.Text;

namespace LearnerProgressApp.model

{

    public class Course
    {
        public int CourseId { get; set; }

        public string Title { get; set; } = string.Empty;

        public int Duration { get; set; }

        // One course can have many enrollments
        public ICollection<Enrollment> Enrollments { get; set; }
            = new List<Enrollment>();
    }
}
