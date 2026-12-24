using System;
using System.Collections.Generic;
using System.Text;

namespace LearnerProgressApp.model
{
    public class Learner
    {
        public int LearnerID { get; set; }

        public string LearnerName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        // One learner can have multiple enrollments
        public virtual ICollection<Enrollment> Enrollments { get; set; }
            = new List<Enrollment>();
    }
}
