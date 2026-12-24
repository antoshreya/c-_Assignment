using System;

namespace AttendanceManagement
{
    public class AttendanceValidator
    {
        public void ValidateAttendance(string totalInput, string presentInput)
        {
            int totalStudents;
            int presentStudents;

            try
            {
                totalStudents = int.Parse(totalInput);
                presentStudents = int.Parse(presentInput);
            }
            catch (FormatException ex)
            {
                throw new AttendanceException(
                    "Please enter valid numbers.",
                    ex
                );
            }

            // Guard clause 1
            if (totalStudents <= 0)
            {
                throw new AttendanceException(
                    "Total students must be greater than zero."
                );
            }

            // Guard clause 2
            if (presentStudents < 0 || presentStudents > totalStudents)
            {
                throw new AttendanceException(
                    "Invalid present student count."
                );
            }
        }
    }
}