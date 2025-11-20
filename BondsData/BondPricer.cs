using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BondsData
{
    public class BondPricer
    {
        private readonly Bond _bond;
        private readonly DateTime _settlementDate;
        private BondsScheduler _scheduler;
        private List<DateTime> _paymentDates;

        public BondPricer(Bond bond, DateTime settlementDate) 
        {
            _bond = bond;
            _settlementDate = settlementDate;
            _scheduler = new BondsScheduler(_bond);
            _paymentDates = _scheduler.BuildSchedule();
        }
        public double AccruedInterest()
        {
            var sinceLastPaymentIndex = _paymentDates.BinarySearch(_settlementDate);

            if (sinceLastPaymentIndex < 0)
            {
                sinceLastPaymentIndex = ~sinceLastPaymentIndex;   // insertion point = first index where date >= settlement
            }

            var daysSinceLastPayment = (_settlementDate - _paymentDates[sinceLastPaymentIndex-1]).TotalDays;

            var couponPerPeriod = _bond.FaceValue * _bond.Coupon / _bond.Frequency;

            var daysInPeriod = 365 / _bond.Frequency;

            double accruedInterest = couponPerPeriod*daysSinceLastPayment/daysInPeriod;

            return accruedInterest;
        }

        public double DirtyPrice()
        {
            double dirtyPrice = 0;
            
            var dateAfterSettlementIndex = _paymentDates.BinarySearch(_settlementDate);

            if (dateAfterSettlementIndex < 0)
            {
                dateAfterSettlementIndex = ~dateAfterSettlementIndex;   // insertion point = first index where date >= settlement
            }


            var futurePayments = _paymentDates.Skip(dateAfterSettlementIndex).ToList();

            var couponCashPerPeriod = _bond.FaceValue * _bond.Coupon / _bond.Frequency;

            foreach (var payment in futurePayments) 
            {
                var timeToNexPayment = (payment - _settlementDate).TotalDays / 365;
                var discountFactor = Math.Pow((1 + _bond.Ytm/ _bond.Frequency), -1*_bond.Frequency*timeToNexPayment);
                if (payment == _bond.MaturityDate)
                {
                    couponCashPerPeriod += _bond.FaceValue;
                }
                dirtyPrice += couponCashPerPeriod * discountFactor;
            }

            return dirtyPrice;
        }

        public double CleanPrice()
        {
            return DirtyPrice() - CleanPrice();
        }



        
    }
}
