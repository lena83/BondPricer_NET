using CsvHelper.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BondsData
{
    public sealed class BondRecordMap : ClassMap<Bond>
    {
        public BondRecordMap()
        {
            Map(m => m.Isin).Name("Isin");
            Map(m => m.FaceValue).Name("Nominal");
            Map(m => m.Coupon).Name("Coupon");
            Map(m => m.Frequency).Name("Frequency");
            Map(m => m.IssueDate).Name("IssueDate");
            Map(m => m.MaturityDate).Name("Maturity");
            Map(m => m.Ytm).Name("YTD");
        }
    }
}
