namespace Assignment1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name = "Anto";

            decimal weight = 50;
            decimal height = 1.55m;

            decimal bmi = weight / (height * height);

            Console.WriteLine("Applicant Name: " + name);
            Console.WriteLine("BMI: " + bmi);

            string category = bmi switch
            {
                < 18.5m => "Underweight",
                < 25m => "Normal",
                < 30m => "Overweight",
                _ => "Obese"
            };

            Console.WriteLine("BMI Category: " + category);




            // ques 2) Create an init-only Applicant class with required members and a record version; compare the output of printing both.

            // it doesnt have default tostring() method
            Applicant applicant = new Applicant
            {
                Name = name,
                Age = 22,
                BMI = bmi
            };
            // using public override string ToString()-can print the output

            //it has tostring() so it will print the output
            ApplicantRecord applicantRecord = new ApplicantRecord
            {
                Name = name,
                Age = 22,
                BMI = bmi
            };

            Console.WriteLine("Class Output:");
            Console.WriteLine(applicant);

            Console.WriteLine("Record Output:");
            Console.WriteLine(applicantRecord);




            // Question 3 - Nullable value type and null-coalescing operators

            int? priorClaims = null;

            Console.WriteLine("\nPrior Claims: " + priorClaims);

            int claims = priorClaims ?? 0; // give  alternative value.

            Console.WriteLine("Claims using ?? : " + claims);

            priorClaims ??= 1; // it will provide value to varaible

            Console.WriteLine("Prior Claims using ??= : " + priorClaims);




            // Question 4 - Process eight applicants

            // Get batch file name
            string batchFileName = args.Length > 0 ? args[0] : "applicants.csv";

            // Check validation mode
            bool validationMode = args.Length > 1 &&
                                  args[1].Equals("validate");

            Console.WriteLine("Batch File: " + batchFileName);
            Console.WriteLine("Validation Mode: " + validationMode);

            // Create eight applicants
            Applicant[] applicants = new Applicant[]
            {
    new Applicant { Name = "Arun", Age = 25, BMI = 22.5m },
    new Applicant { Name = "Bala", Age = 30, BMI = 27.2m },
    new Applicant { Name = "Charan", Age = 17, BMI = 19.5m },
    new Applicant { Name = "Divya", Age = 40, BMI = 31.5m },
    new Applicant { Name = "Esha", Age = 28, BMI = 18.2m },
    new Applicant { Name = "Farhan", Age = 35, BMI = 24.1m },
    new Applicant { Name = "Gokul", Age = 50, BMI = 29.8m },
    new Applicant { Name = "Hari", Age = 16, BMI = 21.0m }
            };

            // Process applicants using a loop
            for (int i = 0; i < applicants.Length; i++)
            {
                Console.WriteLine("\nApplicant " + (i + 1));
                Console.WriteLine("Name: " + applicants[i].Name);
                Console.WriteLine("Age: " + applicants[i].Age);
                Console.WriteLine("BMI: " + applicants[i].BMI);

                if (validationMode)
                {
                    if (applicants[i].Age >= 18 && applicants[i].BMI > 0)
                        Console.WriteLine("Validation: Valid");
                    else
                        Console.WriteLine("Validation: Invalid");
                }
            }

            //ques 5) Explain value types versus reference types


            /*Value Types:

Value types store the actual data directly in a variable. When we copy a value type variable, a separate copy of the value is created. Changes made to the copied variable do not affect the original variable.

Examples: int, float, decimal, bool and struct.

Reference Types:

Reference types store a reference to an object rather than storing the actual object directly in the variable. When we copy a reference type variable, the reference is copied, so both variables point to the same object. Changes made to the object's properties through one variable can be seen through the other variable.

Examples: class, arrays and string.
            */

        }
    }
}