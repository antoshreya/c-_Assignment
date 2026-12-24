
using System;
using System.Linq;
using System.Collections.Generic;

namespace FeeDiscountEngine
{
    internal class Student
    {
        public string Name { get; set; }
        public string ClassName { get; set; }
        public decimal Fee { get; set; }
        public decimal Discount { get; set; }
    }

    internal class Program
    {
        // Expression-bodied method
        static decimal CalculateFee(decimal fee)
            => fee - (fee * 10 / 100);

        // Expression-bodied method with default parameter
        static decimal ApplyDiscount(decimal fee, decimal percentage = 10)
            => fee - (fee * percentage / 100);

        // ref modifier
        static void ApplyExtraDiscount(ref decimal fee)
            => fee = fee - 1000;

        // out modifier
        static void GetDiscount(decimal fee, out decimal amount)
            => amount = fee * 10 / 100;

        // in modifier
        static decimal DisplayFee(in decimal fee)
            => fee;

        static void Main(string[] args)
        {
            decimal fee = 50000m;

            // QUESTION 1: Creating discount rules
            Func<decimal, decimal> earlyBird =
                amount => amount - (amount * 10 / 100);

            Func<decimal, decimal> sibling =
                amount => amount - 2000m;

            Func<decimal, decimal> scholarship =
                amount => amount - (amount * 10 / 100);

            var discounts = new[]
            {
                earlyBird,
                sibling,
                scholarship
            };

            decimal finalFee = discounts.Aggregate(
                fee,
                (currentFee, discount) => discount(currentFee)
            );

            Console.WriteLine("===== QUESTION 1 =====");
            Console.WriteLine("Original Fee: " + fee);
            Console.WriteLine("Final Fee: " + finalFee);

            // Verify changed discount order
            var changedOrder = new[]
            {
                sibling,
                earlyBird,
                scholarship
            };

            decimal changedFee = changedOrder.Aggregate(
                fee,
                (currentFee, discount) => discount(currentFee)
            );

            Console.WriteLine("Changed Order Fee: " + changedFee);

            // QUESTION 2
            Console.WriteLine("\n===== QUESTION 2 =====");

            Console.WriteLine("Fee after 10% discount: "
                + CalculateFee(fee));

            Console.WriteLine("Default discount (10%): "
                + ApplyDiscount(fee));

            Console.WriteLine("Custom discount (20%): "
                + ApplyDiscount(fee, 20));

            // ref modifier
            decimal extraFee = 50000m;
            ApplyExtraDiscount(ref extraFee);
            Console.WriteLine("After extra discount: " + extraFee);

            // out modifier
            decimal discountAmount;
            GetDiscount(fee, out discountAmount);
            Console.WriteLine("Discount amount: " + discountAmount);

            // in modifier
            Console.WriteLine("Original fee using in: "
                + DisplayFee(in fee));


            // QUESTION 3: IEnumerable, IQueryable and ToList()

            Console.WriteLine("\n===== QUESTION 3 =====");

            var students = new List<Student>
            {
                new Student { Name = "Arun", Fee = 50000m },
                new Student { Name = "Priya", Fee = 40000m },
                new Student { Name = "Ravi", Fee = 60000m },
                new Student { Name = "Divya", Fee = 45000m }
            };

            IEnumerable<Student> enumerableResult = students
                .Where(s => s.Fee > 45000m);

            Console.WriteLine("\nIEnumerable Results:");

            foreach (var student in enumerableResult)
            {
                Console.WriteLine(student.Name + " - " + student.Fee);
            }

            // IQueryable example
            IQueryable<Student> queryableResult = students //change list to queryable
                .AsQueryable()
                .Where(s => s.Fee > 45000m);

            Console.WriteLine("\nIQueryable Results:");

            foreach (var student in queryableResult)
            {
                Console.WriteLine(student.Name + " - " + student.Fee);
            }

            // ToList() 
            //executes the query and stores result in new list.
            var listResult = students
                .Where(s => s.Fee > 45000m)
                .ToList();

            Console.WriteLine("\nToList() Results:");

            foreach (var student in listResult)
            {
                Console.WriteLine(student.Name + " - " + student.Fee);
            }
            /*Wrong approach — ToList() too early
var result = db.Students
    .ToList()
    .Where(s => s.Fee > 45000m);
Inefficient
1. Retrieves all 10,000 students from the database.
2. Stores them in application memory.
3. Filters them in the application.*/





            // QUESTION 4: Group students by class and calculate fee details

            Console.WriteLine("\n===== QUESTION 4 =====");

            // Creating student records
            var classStudents = new List<Student>
{
    new Student { Name = "Arun", ClassName = "10th", Fee = 50000m, Discount = 5000m },
    new Student { Name = "Priya", ClassName = "10th", Fee = 40000m, Discount = 4000m },
    new Student { Name = "Ravi", ClassName = "9th", Fee = 60000m, Discount = 6000m },
    new Student { Name = "Divya", ClassName = "9th", Fee = 45000m, Discount = 3000m },
    new Student { Name = "Kavin", ClassName = "10th", Fee = 55000m, Discount = 8000m }
};

            // Grouping and calculating using one LINQ query
            var classSummary = classStudents
                .GroupBy(s => s.ClassName)
                .Select(group => new
                {
                    ClassName = group.Key,
                    TotalFee = group.Sum(s => s.Fee),
                    AverageDiscount = group.Average(s => s.Discount),
                    HighestDiscount = group.Max(s => s.Discount)
                });

            foreach (var item in classSummary)
            {
                Console.WriteLine("\nClass: " + item.ClassName);
                Console.WriteLine("Total Fee: " + item.TotalFee);
                Console.WriteLine("Average Discount: " + item.AverageDiscount);
                Console.WriteLine("Highest Discount: " + item.HighestDiscount);
            }

        }





    }
}
