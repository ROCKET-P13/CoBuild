using CoBuild.Modules.Users.Application.Factories;
using CoBuild.Modules.Users.Domain.Repositories;
using CoBuild.Modules.Users.Infrastructure.Persistence;
using CoBuild.Modules.Users.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CoBuild.Modules.Users;

public static class DependencyInjection
{
	public static IServiceCollection AddUsersModule(
		this IServiceCollection services,
		IConfiguration configuration
	)
	{
		var connectionString = configuration.GetConnectionString("DefaultConnection");

		if (string.IsNullOrWhiteSpace(connectionString))
		{
			throw new InvalidOperationException("Database connection string is required");
		}

		services.AddDbContext<UsersDatabaseContext>(options => options.UseNpgsql(connectionString));

		services.AddScoped<IUserRepository, UserRepository>();
		services.AddScoped<IUserFactory, UserFactory>();

		return services;
	}
}