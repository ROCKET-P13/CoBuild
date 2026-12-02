using CoBuild.Modules.DeveloperProfiles.Entities;
using Microsoft.EntityFrameworkCore;

namespace CoBuild.Modules.DeveloperProfiles.Infrastructure.Persistence;

public sealed class DeveloperProfilesDatabaseContext(
	DbContextOptions<DeveloperProfilesDatabaseContext> options
) : DbContext(options)
{
	public DbSet<DeveloperProfile> DeveloperProfiles => Set<DeveloperProfile>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.ApplyConfigurationsFromAssembly(
			typeof(DeveloperProfilesDatabaseContext).Assembly
		);
	}
}
