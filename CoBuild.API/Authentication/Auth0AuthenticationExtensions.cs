using CoBuild.API.Configuration;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;

namespace CoBuild.API.Authentication;

public static class Auth0AuthenticationExtensions
{
	public static IServiceCollection AddAuth0Authentication(
		this IServiceCollection services,
		IConfiguration configuration
	)
	{
		var auth0Options = configuration.GetSection(Auth0Options.SectionName).Get<Auth0Options>();

		if (
			auth0Options is null
			|| string.IsNullOrWhiteSpace(auth0Options.Domain)
			|| string.IsNullOrWhiteSpace(auth0Options.Audience)
		)
		{
			throw new InvalidOperationException(
				"Auth0 configuration is missing. Check Auth0 section"
			);
		}

		services
			.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
			.AddJwtBearer(options =>
			{
				options.Authority = auth0Options.Authority;
				options.Audience = auth0Options.Audience;

				options.MapInboundClaims = false;
			});

		services
			.AddAuthorizationBuilder()
			.SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

		return services;
	}
}
