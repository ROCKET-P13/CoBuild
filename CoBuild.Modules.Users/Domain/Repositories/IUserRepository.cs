using CoBuild.Modules.Users.Entities;

namespace CoBuild.Modules.Users.Domain.Repositories;

public interface IUserRepository
{
	Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
	Task<User?> GetByAuthProviderAsync(
		string authProvider,
		string authProviderId,
		CancellationToken cancellationToken = default
	);

	Task AddAsync(User user, CancellationToken cancellationToken = default);
	Task UpdateAsync(User user, CancellationToken cancellationToken = default);
}
