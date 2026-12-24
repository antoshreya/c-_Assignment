namespace day12_assign
{
    abstract class Visit : Payable
    {
        public string PatientName { get; set; }


        public Patient Patient { get; set; } 
        public Doctor Doctor { get; set; } 

        protected Visit(string name)
        {
            PatientName = name;
        }

        public abstract decimal CalculateBill();

        // verload method
        public decimal CalculateBill(decimal extraCharge)
        {
            return CalculateBill() + extraCharge;
        }
        public void Pay(decimal amount)
        {
            Console.WriteLine("Payment received: " + amount);
        }
    }
}