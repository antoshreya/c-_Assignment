using System;

namespace day12_assign
{
    internal class Patient
    {
        public string Name { get; set; } = "Arun";

        // Static constructor to initialize static data
        static Patient()
        {
            Console.WriteLine("Static constructor called");
        }

        //  to initialize object data
        public Patient(string name)
        {
            Name = name;
            Console.WriteLine("Instance constructor called: " + name);
        }
    }
}