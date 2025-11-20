using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BondsData
{
    public class BondsScheduler
    {
        private readonly Bond _bond;
        private const int months = 12;
        public BondsScheduler(Bond bond)
        { 
            _bond = bond;
        }

        public List<DateTime> BuildSchedule()
        {
            var schedule = new List<DateTime>();
            DateTime couponPayment = _bond.IssueDate;
            var offset = months/_bond.Frequency;
            while (couponPayment < _bond.MaturityDate)
            {
                couponPayment = couponPayment.AddMonths(offset);
                schedule.Add(couponPayment);
            }

            return schedule;
        }
    }
}
