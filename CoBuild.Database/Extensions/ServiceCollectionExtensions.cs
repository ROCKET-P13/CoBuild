using CoBuild.Database.Configuration;
using CoBuild.Database.Connections;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CoBuild.Database.Extensions;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddCoBuildDatabase(
		this IServiceCollection services,
		IConfiguration configuration
	)
	{
		services
			.AddOptions<DatabaseOptions>()
			.Bind(configuration.GetSection(DatabaseOptions.SectionName))
			.Validate(
				options => !string.IsNullOrWhiteSpace(options.ConnectionString),
				"Database connection string is required"
			)
			.ValidateOnStart();

		services.AddSingleton<IDatabaseConnectionFactory, DatabaseConnectionFactory>();

		return services;
	}
}