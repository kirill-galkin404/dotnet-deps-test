using System;

namespace Contoso.Collateral.Contracts
{
    public class PledgeResource
    {
        public int Id { get; set; }
        public string AgreementCode { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
    }

    public class PledgeCreated
    {
        public int PledgeId { get; set; }
        public DateTime OccurredAt { get; set; }
    }

    public class MarginCallIssued
    {
        public string AgreementCode { get; set; }
        public decimal Shortfall { get; set; }
    }
}
