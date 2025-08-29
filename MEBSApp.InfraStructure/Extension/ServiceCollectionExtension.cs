using MEBSApp.Domain.Interfaces;
using MEBSApp.Infrastructure.JWTService;
using MEBSApp.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MEBSApp.Infrastructure.Extension
{
    public static class ServiceCollectionExtension
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<OracleDbContext>(options =>
            options.UseOracle(configuration.GetConnectionString("OracleConnection")));

            services.AddScoped<IInfosecAcessRepository, InfosecAcessRepository>();
            services.AddScoped<IEmployeeMasterRepository, EmployeeMasterRepository>();
            services.AddScoped<IJwtService, JwtService>();

            return services;
        }
    }
}
