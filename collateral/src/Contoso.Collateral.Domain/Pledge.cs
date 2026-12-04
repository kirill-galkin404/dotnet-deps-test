using System;

namespace Contoso.Collateral.Domain
{
    public class Pledge
    {
        public int Id { get; set; }
        public string AgreementCode { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public DateTime PledgedOn { get; set; }
    }

    public class Movement
    {
        public int Id { get; set; }
        public int PledgeId { get; set; }
        public decimal Delta { get; set; }
    }
}
