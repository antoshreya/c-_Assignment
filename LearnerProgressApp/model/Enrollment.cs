using System;
using System.Collections.Generic;
using System.Text;

namespace LearnerProgressApp.model

{

    public class Enrollment
    {
        public int EnrollmentId { get; set; }

        public int LearnerId { get; set; }

        public int CourseId { get; set; }

        public DateTime EnrollmentDate { get; set; }

        // Navigation properties
        public Learner Learner { get; set; } = null!;

        public Course Course { get; set; } = null!;
    }

}