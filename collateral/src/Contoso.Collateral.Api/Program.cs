using Autofac;
using Autofac.Extensions.DependencyInjection;
using AutoMapper;
using Contoso.Collateral.Business;
using Contoso.Collateral.Data;
using Microsoft.AspNetCore.Mvc;
using NLog.Web;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Host.UseNLog();
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(c =>
{
    c.RegisterModule<BusinessModule>();
    c.Register(_ => new PledgeRepository(builder.Configuration.GetConnectionString("AtlasCore")!)).AsSelf();
    c.Register(_ => new MapperConfiguration(m => m.AddProfile<BusinessMappingProfile>()).CreateMapper()).As<IMapper>().SingleInstance();
});

builder.Services.AddControllers();
builder.Services.AddApiVersioning(o =>
{
    o.DefaultApiVersion = new ApiVersion(1, 0);
    o.AssumeDefaultVersionWhenUnspecified = true;
    o.ReportApiVersions = true;
});
builder.Services.AddVersionedApiExplorer(o => o.GroupNameFormat = "'v'VVV");
builder.Services.AddSwaggerGen();
// IdentityServer4 issues and validates the bearer tokens for this API.
builder.Services.AddIdentityServer()
    .AddInMemoryApiScopes(new[] { new IdentityServer4.Models.ApiScope("collateral.api") })
    .AddInMemoryClients(Array.Empty<IdentityServer4.Models.Client>())
    .AddDeveloperSigningCredential(persistKey: false);
builder.Services.AddLocalApiAuthentication();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseIdentityServer();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
