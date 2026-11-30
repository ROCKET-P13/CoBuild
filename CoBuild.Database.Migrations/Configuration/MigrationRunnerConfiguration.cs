using CoBuild.Database.Configuration;
using CoBuild.Database.Extensions;
using FluentMigrator.Runner;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CoBuild.Database.Migrations.Configuration;

public static class MigrationRunnerConfiguration
{
	public static IServiceCollection AddMigrationRunner(
		this IServiceCollection services,
		IConfiguration configuration
	)
	{
		var databaseOptions = configuration
			.GetSection(DatabaseOptions.SectionName)
			.Get<DatabaseOptions>();

		var connectionString = databaseOptions?.ConnectionString;

		if (string.IsNullOrWhiteSpace(connectionString))
		{
			throw new InvalidOperationException("Database connection string is required");
		}

		services.AddCoBuildDatabase(configuration);

		services
			.AddFluentMigratorCore()
			.ConfigureRunner(runner =>
				runner
					.AddPostgres()
					.WithGlobalConnectionString(connectionString)
					.ScanIn(typeof(MigrationRunnerConfiguration).Assembly)
					.For.Migrations()
			)
			.AddLogging(logging => logging.AddFluentMigratorConsole());

		return services;
	}
}
