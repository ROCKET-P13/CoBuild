using CoBuild.Modules.DeveloperProfiles.Application.Abstractions;
using CoBuild.Modules.DeveloperProfiles.Application.Exceptions;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace CoBuild.Modules.DeveloperProfiles.Infrastructure.Persistence;

public sealed class DeveloperProfilesUnitOfWork(DeveloperProfilesDatabaseContext context)
	: IDeveloperProfilesUnitOfWork
{
	public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
	{
		try
		{
			await context.SaveChangesAsync(cancellationToken);
		}
		catch (DbUpdateException exception)
			when (exception.InnerException
					is PostgresException
					{
						SqlState: PostgresErrorCodes.UniqueViolation
					} postgresException
			)
		{
			switch (postgresException.ConstraintName)
			{
				case "uq_developer_profiles_user_id":
					throw new DeveloperProfileAlreadyExistsException();
				case "uq_developer_profiles_user_name":
					throw new DeveloperProfileUserNameAlreadyTakenException();

				default:
					throw;
			}
		}
	}
}
