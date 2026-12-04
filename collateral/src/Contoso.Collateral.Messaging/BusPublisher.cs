using System.Threading.Tasks;
using Contoso.Collateral.Contracts;
using MassTransit;

namespace Contoso.Collateral.Messaging
{
    public class BusPublisher
    {
        private readonly IPublishEndpoint _publish;

        public BusPublisher(IPublishEndpoint publish)
        {
            _publish = publish;
        }

        public Task PledgeCreated(int pledgeId) =>
            _publish.Publish(new PledgeCreated { PledgeId = pledgeId, OccurredAt = System.DateTime.UtcNow });

        public Task MarginCall(string agreementCode, decimal shortfall) =>
            _publish.Publish(new MarginCallIssued { AgreementCode = agreementCode, Shortfall = shortfall });
    }
}
