using CoBuild.Modules.Users.Domain.Repositories;
using CoBuild.Modules.Users.Entities;
using CoBuild.Modules.Users.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CoBuild.Modules.Users.Infrastructure.Repositories;

public sealed class UserRepository(UsersDatabaseContext context) : IUserRepository
{
	public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
	{
		return context.Users.FirstOrDefaultAsync(user => user.Id == id, cancellationToken);
	}

	public Task<User?> GetByAuthProviderAsync(
		string authProvider,
		string authProviderId,
		CancellationToken cancellationToken = default
	)
	{
		return context.Users.FirstOrDefaultAsync(
			user => user.AuthProvider == authProvider && user.AuthProviderId == authProviderId,
			cancellationToken
		);
	}

	public async Task AddAsync(User user, CancellationToken cancellationToken = default)
	{
		await context.Users.AddAsync(user, cancellationToken);
	}

	public Task UpdateAsync(User user, CancellationToken cancellationToken = default)
	{
		context.Users.Update(user);
		return Task.CompletedTask;
	}
}
