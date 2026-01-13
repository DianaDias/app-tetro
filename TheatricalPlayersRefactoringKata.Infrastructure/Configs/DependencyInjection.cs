using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using Microsoft.Extensions.DependencyInjection;
using TheatricalPlayersRefactoringKata.Application.Common.Interfaces.Repositories;
using TheatricalPlayersRefactoringKata.Application.Common.Interfaces.Statemant;
using TheatricalPlayersRefactoringKata.Application.Statemant.StatemantCalculate;
using TheatricalPlayersRefactoringKata.Application.Statemant.StatemantExport;
using TheatricalPlayersRefactoringKata.Infrastructure.Repositores;

namespace TheatricalPlayersRefactoringKata.Infrastructure.Configs
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {

            services.AddScoped<IPlaysRepository, PlaysRepository>();
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<IGenderRepository, GenderRepository>();
            services.AddScoped<IPerformanceRepository, PerformanceRepository>();
            services.AddTransient<IStatementCalculator, StatementCalculator>();
            services.AddTransient<TextStatementExporter>();
            services.AddTransient<XmlStatementExporter>();

            return services;
        }
    }
}
