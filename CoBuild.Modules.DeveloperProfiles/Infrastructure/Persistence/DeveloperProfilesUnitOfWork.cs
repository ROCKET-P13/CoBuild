using CoBuild.Modules.DeveloperProfiles.Application.Abstractions;

namespace CoBuild.Modules.DeveloperProfiles.Infrastructure.Persistence;

public sealed class DeveloperProfilesUnitOfWork(DeveloperProfilesDatabaseContext context)
	: IDeveloperProfilesUnitOfWork
{
	public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
	{
		await context.SaveChangesAsync(cancellationToken);
	}
}