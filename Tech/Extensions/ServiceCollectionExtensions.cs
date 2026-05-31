using Tech.API.Extensions;
namespace Tech.Extensions
{
    public static  class ServiceCollectionExtensions
    {
        public static void ConfigureRepositories(this IServiceCollection services)
        {
            services.AddTech();

        }

    }
}
