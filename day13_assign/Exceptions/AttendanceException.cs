using System;

namespace AttendanceManagement
{
    public class AttendanceException : Exception
    {
        public AttendanceException(string message)
            : base(message)
        {
        }

        public AttendanceException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}