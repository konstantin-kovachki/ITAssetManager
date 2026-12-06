using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.Web.Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection RegisterRepositories(
          this IServiceCollection services,
          Type markerType)
        {
            return RegisterByNameSuffix(services, markerType.Assembly, "Repository");
        }

        public static IServiceCollection RegisterApplicationServices(
            this IServiceCollection services,
            Type markerType)
        {
            return RegisterByNameSuffix(services, markerType.Assembly, "Service");
        }


        private static IServiceCollection RegisterByNameSuffix(
            IServiceCollection services,
            Assembly assembly,
            string suffix)
        {

            Type[] allTypes = assembly.GetTypes();

            IEnumerable<Type> interfaces = allTypes
                .Where(t => t.IsInterface &&
                            t.Name.StartsWith("I") &&
                            t.Name.EndsWith(suffix));

            foreach (Type interfaceType in interfaces)
            {
                    
                Type implementationType = allTypes
                    .Single(t => t.IsClass &&
                                 !t.IsAbstract &&
                                 interfaceType.IsAssignableFrom(t));


                services.AddScoped(interfaceType, implementationType);
            }

            return services;
        }
    }
}
