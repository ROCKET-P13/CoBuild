using CoBuild.Modules.DeveloperProfiles.Domain.Repositories;
using CoBuild.Modules.DeveloperProfiles.Entities;
using CoBuild.Modules.DeveloperProfiles.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CoBuild.Modules.DeveloperProfiles.Infrastructure.Repositories;

public sealed class DeveloperProfileRepository(DeveloperProfilesDatabaseContext context)
	: IDeveloperProfileRepository
{
	public Task<DeveloperProfile?> GetByIdAsync(
		Guid id,
		CancellationToken cancellationToken = default
	)
	{
		return context.DeveloperProfiles.FirstOrDefaultAsync(
			profile => profile.Id == id,
			cancellationToken
		);
	}

	public Task<DeveloperProfile?> GetByUserIdAsync(
		Guid userId,
		CancellationToken cancellationToken = default
	)
	{
		return context.DeveloperProfiles.FirstOrDefaultAsync(
			profile => profile.UserId == userId,
			cancellationToken
		);
	}

	public Task<DeveloperProfile?> GetByUserNameAsync(
		string userName,
		CancellationToken cancellationToken = default
	)
	{
		return context.DeveloperProfiles.FirstOrDefaultAsync(
			profile => profile.UserName == userName,
			cancellationToken
		);
	}

	public async Task AddAsync(
		DeveloperProfile developerProfile,
		CancellationToken cancellationToken = default
	)
	{
		await context.DeveloperProfiles.AddAsync(developerProfile, cancellationToken);
	}

	public Task UpdateAsync(
		DeveloperProfile developerProfile,
		CancellationToken cancellationToken = default
	)
	{
		context.DeveloperProfiles.Update(developerProfile);
		return Task.CompletedTask;
	}
}