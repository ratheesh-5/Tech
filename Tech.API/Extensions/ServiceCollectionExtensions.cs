using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Core.Extensions;
using Tech.Repositories.Extensions;
namespace Tech.API.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddTech(this IServiceCollection services)
        {
            services.AddTechManagement();
            return services;
        }

        public static IServiceCollection AddTechManagement(this IServiceCollection services)
        {
            services.AddTechRepository();
            services.AddTechCore();
            return services;
        }
    }
}
