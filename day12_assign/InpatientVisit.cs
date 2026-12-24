using System;
using System.Collections.Generic;
using System.Text;

namespace day12_assign

{
    class InpatientVisit : Visit
    {
        private int Days;
        private decimal RoomCharge;

        private InpatientVisit(string name, int days, decimal charge) : base(name)
        {
            Days = days;
            RoomCharge = charge;
        }

        public static InpatientVisit Create(string name, int days, decimal charge)
        {
            return new (name, days, charge);
        }

        public override decimal CalculateBill()
        {
            return Days * RoomCharge;
        }
    }
}
