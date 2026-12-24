namespace day12_assign
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // ques 1) Create an abstract Visit class with CalculateBill() and three subclasses with different rules; use private constructors and a static factory for creating visits.

            

            InpatientVisit ip = InpatientVisit.Create("Priya", 3, 2000);

            EmergencyVisit em = EmergencyVisit.Create("Kumar", 1000, 3000);

            OutpatientVisit op = OutpatientVisit.Create("Arun", 500);
            Console.WriteLine("\nPatient Name: " + op.PatientName);
            Console.WriteLine("Outpatient Bill: " + op.CalculateBill());

            Console.WriteLine("\nPatient Name: " + ip.PatientName);
            Console.WriteLine("Inpatient Bill: " + ip.CalculateBill());

            Console.WriteLine("\nPatient Name: " + em.PatientName);
            Console.WriteLine("Emergency Bill: " + em.CalculateBill());

            // 2) Create Patient and Doctor classes associated with a Visit by composition; show overloading for two CalculateBill variants.

            
            op.Patient = new Patient("anto");
            op.Doctor = new Doctor();
            Console.WriteLine("second question");
            Console.WriteLine("\nPatient: " + op.Patient.Name);
            Console.WriteLine("Doctor: " + op.Doctor.Name);

            Console.WriteLine("Normal Bill: " + op.CalculateBill());
            Console.WriteLine("Bill with Extra Charge: " + op.CalculateBill(200));


            // Question 3: Constructor chaining and static vs instance constructors

            Console.WriteLine("\nQuestion 3");

            // Static and instance constructors
            Patient p1 = new Patient("shreya");
            Patient p2 = new Patient("Priya");

            
            OutpatientVisit op2 = new OutpatientVisit("Kumar");

            Console.WriteLine("Patient Name: " + op2.PatientName);
            Console.WriteLine("Bill: " + op2.CalculateBill());


            // Question 4: Abstract class and interface

            Console.WriteLine("\nQuestion 4");

            decimal bill = op.CalculateBill();

            op.Pay(bill);

            // Question 5: Polymorphic bill summary

            Visit[] visits =
            {
    op,
    ip,
    em
};

            Console.WriteLine("\n----- BILL SUMMARY -----");

            foreach (Visit visit in visits)
            {
                Console.WriteLine(
                    "Patient: " + visit.PatientName +
                    "   Bill: " + visit.CalculateBill()
                );
            }
        }

    }
}
