using CoBuild.Modules.DeveloperProfiles.Entities;

namespace CoBuild.Modules.DeveloperProfiles.Domain.Repositories;

public interface IDeveloperProfileRepository
{
	Task<DeveloperProfile?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

	Task<DeveloperProfile?> GetByUserIdAsync(
		Guid userId,
		CancellationToken cancellationToken = default
	);

	Task<DeveloperProfile?> GetByUserNameAsync(
		string userName,
		CancellationToken cancellationToken = default
	);

	Task AddAsync(DeveloperProfile developerProfile, CancellationToken cancellationToken = default);

	Task UpdateAsync(
		DeveloperProfile developerProfile,
		CancellationToken cancellationToken = default
	);
}