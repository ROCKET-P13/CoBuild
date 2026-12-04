namespace CoBuild.Modules.DeveloperProfiles.Application.Abstractions;

public interface IDeveloperProfilesUnitOfWork
{
	Task SaveChangesAsync(CancellationToken cancellationToken = default);
}