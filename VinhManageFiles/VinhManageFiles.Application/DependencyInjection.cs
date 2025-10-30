using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using VinhManageFiles.Application.Common.Interfaces;
using VinhManageFiles.Application.Services;

namespace VinhManageFiles.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddVinhApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        // Register MediatR services
        services.AddMediatR(configuration =>
            configuration.RegisterServicesFromAssembly(assembly));

        // Register FluentValidation validators
        services.AddValidatorsFromAssembly(assembly);

        // Register application services
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<IChatService, ChatService>();
        services.AddScoped<ICookieService, CookieService>();

        return services;
    }
}
