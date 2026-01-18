using Microsoft.Extensions.DependencyInjection;
using Person.Dal;

namespace Person.DalMock;

public static class ConfigurationExtensions
{
    public static IServiceCollection AddDalMock(this IServiceCollection services)
    {
        services.AddTransient<IPersonDal, PersonDalMock>();
        return services;
    }
}
