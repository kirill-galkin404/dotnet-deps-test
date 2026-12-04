using System.Collections.Generic;
using Autofac;
using AutoMapper;
using Contoso.Collateral.Contracts;
using Contoso.Collateral.Data;
using Contoso.Collateral.Domain;
using Newtonsoft.Json;

namespace Contoso.Collateral.Business
{
    public class PledgeService
    {
        private readonly PledgeRepository _repository;
        private readonly IMapper _mapper;

        public PledgeService(PledgeRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public IReadOnlyList<PledgeResource> ForAgreement(string agreementCode) =>
            _mapper.Map<List<PledgeResource>>(_repository.ForAgreement(agreementCode));

        public string Snapshot(PledgeResource pledge) => JsonConvert.SerializeObject(pledge);
    }

    public class BusinessMappingProfile : Profile
    {
        public BusinessMappingProfile()
        {
            CreateMap<Pledge, PledgeResource>();
        }
    }

    public class BusinessModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<PledgeService>().AsSelf().InstancePerLifetimeScope();
        }
    }
}
