using System.Threading.Tasks;
using Contoso.Core.APIClient;
using Contoso.Core.OAuth;

namespace Contoso.Collateral.Clients
{
    public class CallManagementClient
    {
        private readonly ApiClient _client;

        public CallManagementClient(ApiClientOptions options, ITokenProvider tokens)
        {
            _client = new ApiClient(options, tokens);
        }

        public Task<string> GetOpenCallsAsync(string agreementCode) =>
            _client.GetStringAsync($"calls/open?agreement={agreementCode}");
    }
}
