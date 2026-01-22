using Microsoft.Extensions.DependencyInjection;
using service.LeetCode;
using Service.LeetCode.Interface;
using Service.S3;

namespace service;

public static class ServiceRegistrar
{

    public static IServiceCollection AddLeetCodeServices(this IServiceCollection services)
    {
        services.AddScoped<ILeetCodeService, LeetCodeService>();

        return services;
    }

    public static IServiceCollection AddGitHubServices(this IServiceCollection services)
    {
        services.AddScoped<IGitHubService, GitHubService>();

        return services;
    }

    public static IServiceCollection AddS3Services(this IServiceCollection services)
    {
        services.AddScoped<S3DataService>();

        return services;
    }

}
