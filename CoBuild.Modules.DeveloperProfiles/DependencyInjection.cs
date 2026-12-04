using CoBuild.Database.Configuration;
using CoBuild.Database.Extensions;
using CoBuild.Modules.DeveloperProfiles.Application.Abstractions;
using CoBuild.Modules.DeveloperProfiles.Application.Factories;
using CoBuild.Modules.DeveloperProfiles.Application.UseCases.CreateDeveloperProfile;
using CoBuild.Modules.DeveloperProfiles.Application.UseCases.GetDeveloperProfile;
using CoBuild.Modules.DeveloperProfiles.Domain.Repositories;
using CoBuild.Modules.DeveloperProfiles.Infrastructure.Persistence;
using CoBuild.Modules.DeveloperProfiles.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace CoBuild.Modules.DeveloperProfiles;

public static class DependencyInjection
{
	public static IServiceCollection AddDeveloperProfilesModule(
		this IServiceCollection services,
		IConfiguration configuration
	)
	{
		services.AddCoBuildDatabase(configuration);
		services.AddDbContext<DeveloperProfilesDatabaseContext>(
			(serviceProvider, options) =>
			{
				var databaseOptions = serviceProvider
					.GetRequiredService<IOptions<DatabaseOptions>>()
					.Value;

				options.UseNpgsql(databaseOptions.ConnectionString);
			}
		);

		services.AddScoped<IDeveloperProfileRepository, DeveloperProfileRepository>();
		services.AddScoped<IDeveloperProfilesUnitOfWork, DeveloperProfilesUnitOfWork>();
		services.AddScoped<IDeveloperProfileFactory, DeveloperProfileFactory>();

		services.AddScoped<GetDeveloperProfileHandler>();
		services.AddScoped<CreateDeveloperProfileHandler>();

		return services;
	}
}
