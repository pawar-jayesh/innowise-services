using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using Services.InnoClinic.Helpers.Constants;
using System.Text;

namespace Services.InnoClinic.Extensions;

public static class ServiceApiExtensions
{

    public static IServiceCollection AddServiceAuthMiddleware(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(y =>
            {
                y.SaveToken = false;
                y.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(configuration["AppSettings:JWTSecret"]!)
                    ),
                    ValidateAudience = false,
                    ValidateIssuer = false
                };
            });

        services.AddAuthorization(options =>
        {
            options.FallbackPolicy = new AuthorizationPolicyBuilder()
                                        .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme)
                                        .RequireAuthenticatedUser()
                                        .Build();

            options.AddPolicy(AuthConstants.POLICY_USERID_REQUIRED, policy =>
            {
                policy.RequireClaim(AuthConstants.CLAIM_ACCOUNT_ID);
            });

            options.AddPolicy(AuthConstants.POLICY_RECEPTIONIST, policy =>
            {
                policy.RequireRole(AuthConstants.ROLE_RECEPTIONIST,
                                    AuthConstants.ROLE_ADMIN);
            });

            options.AddPolicy(AuthConstants.POLICY_DOCTOR_RECEPTIONIST, policy =>
            {
                policy.RequireRole(AuthConstants.ROLE_RECEPTIONIST,
                                    AuthConstants.ROLE_DOCTOR,
                                    AuthConstants.ROLE_ADMIN);
            });

        });

        return services;
    }

    public static WebApplication UseServiceAuthMiddleware(this WebApplication app)
    {
        app.UseAuthentication();
        app.UseAuthorization();

        return app;
    }

    public static IHostBuilder AddServiceSerilog(this IHostBuilder hostBuilder)
    {
        hostBuilder.UseSerilog((context, logConfig) =>
        {
            logConfig
            .MinimumLevel.Debug()
            .WriteTo.Console()
            .WriteTo.File("logs/service-logs.txt", rollingInterval: RollingInterval.Day);
        });

        return hostBuilder;
    }


}
