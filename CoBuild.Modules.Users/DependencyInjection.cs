using CoBuild.Database.Configuration;
using CoBuild.Database.Extensions;
using CoBuild.Modules.Users.Application.Abstractions;
using CoBuild.Modules.Users.Application.Factories;
using CoBuild.Modules.Users.Application.UseCases.CreateOrGetUser;
using CoBuild.Modules.Users.Application.UseCases.GetUserByAuthIdentity;
using CoBuild.Modules.Users.Domain.Repositories;
using CoBuild.Modules.Users.Infrastructure.Persistence;
using CoBuild.Modules.Users.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace CoBuild.Modules.Users;

public static class DependencyInjection
{
	public static IServiceCollection AddUsersModule(
		this IServiceCollection services,
		IConfiguration configuration
	)
	{
		services.AddCoBuildDatabase(configuration);
		services.AddDbContext<UsersDatabaseContext>(
			(serviceProvider, options) =>
			{
				var databaseOptions = serviceProvider
					.GetRequiredService<IOptions<DatabaseOptions>>()
					.Value;

				options.UseNpgsql(databaseOptions.ConnectionString);
			}
		);

		services.AddScoped<IUserRepository, UserRepository>();
		services.AddScoped<IUserFactory, UserFactory>();
		services.AddScoped<IUsersUnitOfWork, UsersUnitOfWork>();
		services.AddScoped<CreateOrGetUserHandler>();
		services.AddScoped<GetUserByAuthIdentityHandler>();

		return services;
	}
}