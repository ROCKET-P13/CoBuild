namespace CoBuild.Modules.Users.Application.Abstractions;

public interface IUsersUnitOfWork
{
	Task SaveChangesAsync(CancellationToken cancellationToken = default);
}