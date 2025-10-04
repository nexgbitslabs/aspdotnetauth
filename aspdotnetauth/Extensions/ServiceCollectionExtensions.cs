using System.Reflection;

namespace aspdotnetauth.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddScopedServicesByConvention(this IServiceCollection services, Assembly assembly)
        {
            var serviceTypes = assembly.GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract && t.Name.EndsWith("Service"));

            foreach (var implementation in serviceTypes)
            {
                var interfaceType = implementation.GetInterfaces()
                    .FirstOrDefault(i => i.Name == "I" + implementation.Name);

                if (interfaceType != null)
                {
                    services.AddScoped(interfaceType, implementation);
                }
            }

            return services;
        }
    }
}
