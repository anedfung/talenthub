using System.Reflection;
using talenthub.Mappers;

namespace talenthub.Configuration;

public static class MapperDependencyInjection
{
    public static IServiceCollection AddMappers(
        this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        var mapperTypes = assembly.GetTypes()
            .Where(type =>
                type.IsClass &&
                !type.IsAbstract &&
                type.GetInterfaces()
                    .Any(i =>
                        i.IsGenericType &&
                        i.GetGenericTypeDefinition() == typeof(IMapper<,,>)));

        foreach (var mapperType in mapperTypes)
        {
            var interfaces = mapperType.GetInterfaces()
                .Where(i =>
                    i.IsGenericType &&
                    i.GetGenericTypeDefinition() == typeof(IMapper<,,>));

            foreach (var @interface in interfaces)
            {
                services.AddScoped(@interface, mapperType);
            }
        }

        return services;
    }
}