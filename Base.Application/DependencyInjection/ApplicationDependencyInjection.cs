using Microsoft.Extensions.DependencyInjection;

namespace Base.Application.DependencyInjection;

public static class ApplicationDependencyInjection
{
  public static IServiceCollection AddApplication(this IServiceCollection services)
  {
    return services;
  }
}