using Contoso.Collateral.Business;
using Contoso.Collateral.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Contoso.Collateral.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Authorize]
[Route("api/v{version:apiVersion}/agreements/{agreementCode}/pledges")]
public class PledgesController : ControllerBase
{
    private readonly PledgeService _pledges;

    public PledgesController(PledgeService pledges)
    {
        _pledges = pledges;
    }

    [HttpGet]
    public ActionResult<IReadOnlyList<PledgeResource>> List(string agreementCode) =>
        Ok(_pledges.ForAgreement(agreementCode));
}
