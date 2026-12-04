using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using System.Reflection;

namespace ITAssetManager.Services.AutoMapping
{
    public static class AutoMapperConfig
    {
        public static IMapper MapperInstance { get; private set; } = null!;

        public static void RegisterMappings(params Assembly[] assemblies)
        {
            if (MapperInstance != null)
            {
                return;
            }

            List<Type> types = assemblies
                .SelectMany(a => a.GetExportedTypes())
                .Where(t => t.IsClass && !t.IsAbstract)
                .ToList();

            MapperConfiguration configuration = new MapperConfiguration(cfg =>
            {
                foreach (Type type in types)
                {
                    foreach (Type implementedInterface in type.GetInterfaces())
                    {
                        if (!implementedInterface.IsGenericType)
                        {
                            continue;
                        }

                        Type genericDefinition = implementedInterface.GetGenericTypeDefinition();
                        Type genericArgument = implementedInterface.GetGenericArguments()[0];

                        if (genericDefinition == typeof(IMapFrom<>))
                        {

                            cfg.CreateMap(genericArgument, type);
                        }
                        else if (genericDefinition == typeof(IMapTo<>))
                        {

                            cfg.CreateMap(type, genericArgument);
                        }
                    }

                    if (typeof(IHaveCustomMappings).IsAssignableFrom(type))
                    {

                        var customMapping = (IHaveCustomMappings)Activator.CreateInstance(type)!;
                        customMapping.CreateMappings(cfg);
                    }
                }
            });

            MapperInstance = configuration.CreateMapper();
        }
    }
}
