using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BondsData
{
    public record BondPriceDto
    {
        public string Isin { get; set; } = default!;
        public DateTime SettlementDate { get; set; }

        public double CleanPrice { get; set; }
        public double DirtyPrice { get; set; }
        public double AccruedInterest { get; set; }
    }
}
