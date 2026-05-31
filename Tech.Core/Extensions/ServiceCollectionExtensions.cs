using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tech.Core.Services;

namespace Tech.Core.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddTechCore(this IServiceCollection services)
        {
            services.AddScoped<IUserService, UserService>();
            return services;
        }
    }
}
