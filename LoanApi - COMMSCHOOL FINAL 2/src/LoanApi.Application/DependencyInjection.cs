namespace LoanApi.Application;

using FluentValidation;
using LoanApi.Application.Interfaces;
using LoanApi.Application.Services;
using Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<DependencyInjectionMarker>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ILoanService, LoanService>();

        return services;
    }
}

/// <summary>Anchor type so FluentValidation's assembly scan can find this assembly.</summary>
public class DependencyInjectionMarker { }
