using System.Security.Cryptography.X509Certificates;

namespace BondsData
{
    public class Bond
    {
        public string Isin { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime MaturityDate { get; set; }
        public int Frequency { get; set; }  
        public double Coupon { get; set; }
        public double Ytm { get; set; }
        public double FaceValue { get; set; }

    }
}
