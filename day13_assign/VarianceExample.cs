
using System;
using System.Collections.Generic;

namespace AttendanceManagement
{
    // Parent class
    public class Person
    {
        public string Name { get; set; }
    }

    // Child class
    public class Student : Person
    {
        public int StudentId { get; set; }
    }

    public class VarianceExample
    {
        public void DemonstrateVariance()
        {
            Console.WriteLine("\nQUESTION 5: COVARIANCE AND CONTRAVARIANCE");

            // COVARIANCE
            Console.WriteLine("\nCOVARIANCE");

            List<Student> students = new List<Student>
            {
                new Student { Name = "Arun", StudentId = 101 },
                new Student { Name = "Priya", StudentId = 102 }
            };

            IEnumerable<Student> studentList = students;

            // Covariance: Child type to Parent type
            IEnumerable<Person> people = studentList;

            foreach (Person person in people)
            {
                Console.WriteLine("Student Name: " + person.Name);
            }

            // CONTRAVARIANCE
            Console.WriteLine("\nCONTRAVARIANCE");

            // Action that accepts a Person
            Action<Person> displayPerson = person =>
            {
                Console.WriteLine("Displaying details of: " + person.Name);
            };

            // Contravariance: Parent handler to Child handler
            Action<Student> displayStudent = displayPerson;

            Student student = new Student
            {
                Name = "Kumar",
                StudentId = 103
            };

            displayStudent(student);
        }
    }
}
