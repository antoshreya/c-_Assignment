using System;

namespace day12_assign
{
    class OutpatientVisit : Visit
    {
        private decimal ConsultationFee;

        // Constructor using this
        public OutpatientVisit(string name)
            : this(name, 500)
        {
        }

        // Constructor using base
        private OutpatientVisit(string name, decimal fee) : base(name)
        {
            ConsultationFee = fee;
        }

        public static OutpatientVisit Create(string name, decimal fee)
        {
            return new(name, fee);
        }

        public override decimal CalculateBill()
        {
            return ConsultationFee;
        }
    }
}