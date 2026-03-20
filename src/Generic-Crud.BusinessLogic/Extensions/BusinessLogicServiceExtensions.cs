using Generic_Crud.BusinessLogic.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Generic_Crud.BusinessLogic.Extensions;

public static class BusinessLogicServiceExtensions
{
    public static IServiceCollection AddBusinessLogic(this IServiceCollection services)
    {
        services.AddScoped<IGenericService, GenericService>();
        return services;
    }
}
