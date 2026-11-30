using CoBuild.Modules.Users.Application.Abstractions;

namespace CoBuild.Modules.Users.Infrastructure.Persistence;

public sealed class UsersUnitOfWork(UsersDatabaseContext context) : IUsersUnitOfWork
{
	public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
	{
		await context.SaveChangesAsync(cancellationToken);
	}
}