using ApiGateway.Models.Configs;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace ApiGateway.Extensions;

internal static class ServiceCollectionExtensions
{
    // Add JWT authentication configuration to the service collection
    // 將 JWT 認證配置添加到服務集合中
    internal static IServiceCollection AddJwtAuthentication(
          this IServiceCollection services,
          IConfiguration configuration)
    {
        var jwtSection = configuration.GetSection(JwtOptions.SectionName);
        var jwtOptions = jwtSection.Get<JwtOptions>() ?? new JwtOptions();

        if (string.IsNullOrWhiteSpace(jwtOptions.SigningKey))
        {
            throw new InvalidOperationException("Jwt:SigningKey is not configured or empty. Please set it in appsettings.json or environment variables.");
        }

        // Create symmetric security key from the configured signing key
        // 從配置的簽名金鑰創建對稱安全金鑰
        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey));

        services.Configure<JwtOptions>(jwtSection);

        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = jwtOptions.ValidateIssuer,
                    ValidateAudience = jwtOptions.ValidateAudience,
                    ValidateLifetime = jwtOptions.ValidateLifetime,
                    ValidateIssuerSigningKey = jwtOptions.ValidateIssuerSigningKey,

                    ValidIssuer = jwtOptions.Issuer,
                    ValidAudience = jwtOptions.Audience,
                    IssuerSigningKey = signingKey,

                    // ClockSkew defines how much time drift (tolerance) is allowed between the token issuer's clock
                    // and the API server's clock when validating time-based claims like `exp` (expiration) and
                    // `nbf` (not before).
                    // ClockSkew 定義了在驗證基於時間的聲明（如 `exp` 過期時間和 `nbf` 不早於時間）時，
                    // 允許令牌發行者的時鐘和 API 服務器時鐘之間的時間偏差（容忍度）。
                    ClockSkew = TimeSpan.FromSeconds(jwtOptions.ClockSkewSeconds)
                };
            });

        return services;
    }
}
