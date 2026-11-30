using CoBuild.Modules.Users.Entities;
using Microsoft.EntityFrameworkCore;

namespace CoBuild.Modules.Users.Infrastructure.Persistence;

// using Microsoft.EntityFrameworkCore;

public sealed class UsersDatabaseContext(DbContextOptions<UsersDatabaseContext> options)
	: DbContext(options)
{
	public DbSet<User> Users => Set<User>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.ApplyConfigurationsFromAssembly(typeof(UsersDatabaseContext).Assembly);
	}
}
