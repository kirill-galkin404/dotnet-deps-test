using System.Collections.Generic;
using AutoMapper;
using Contoso.Collateral.Business;
using Contoso.Collateral.Contracts;
using Contoso.Collateral.Domain;
using Contoso.Collateral.Templates;
using Xunit;

namespace Contoso.Collateral.Tests
{
    public class MappingTests
    {
        [Fact]
        public void Mapping_profile_is_valid()
        {
            var config = new MapperConfiguration(c => c.AddProfile<BusinessMappingProfile>());
            config.AssertConfigurationIsValid();
        }

        [Fact]
        public void Pledge_maps_to_resource()
        {
            IMapper mapper = new MapperConfiguration(c => c.AddProfile<BusinessMappingProfile>()).CreateMapper();
            var list = mapper.Map<List<PledgeResource>>(new[] { new Pledge { Id = 7, AgreementCode = "CSA-1", Amount = 10m } });
            Assert.Equal("CSA-1", list[0].AgreementCode);
        }

        [Fact]
        public void Template_renders()
        {
            Assert.Equal("Hi CSA-1", TemplateRenderer.Render("Hi {{ code }}", new { code = "CSA-1" }));
        }
    }
}
