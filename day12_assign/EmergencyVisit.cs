using System;
using System.Collections.Generic;
using System.Text;

namespace day12_assign

{
    class EmergencyVisit : Visit
    {
        private decimal EmergencyFee;
        private decimal TreatmentCharge;

        private EmergencyVisit(string name, decimal fee, decimal treatment) : base(name)
        {
            EmergencyFee = fee;
            TreatmentCharge = treatment;
        }

        public static EmergencyVisit Create(string name, decimal fee, decimal treatment)
        {
            return new (name, fee, treatment);
        }

        public override decimal CalculateBill()
        {
            return EmergencyFee + TreatmentCharge;
        }
    }
}
