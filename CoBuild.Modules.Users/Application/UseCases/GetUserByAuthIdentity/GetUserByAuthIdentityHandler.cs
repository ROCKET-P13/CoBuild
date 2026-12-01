using CoBuild.Modules.Users.Domain.Repositories;

namespace CoBuild.Modules.Users.Application.UseCases.GetUserByAuthIdentity;

public sealed class GetUserByAuthIdentityHandler(IUserRepository userRepository)
{
	public async Task<GetUserByAuthIdentityResult?> HandleAsync(
		GetUserByAuthIdentityQuery query,
		CancellationToken cancellationToken = default
	)
	{
		var user = await userRepository.GetByAuthProviderAsync(
			query.AuthProvider,
			query.AuthProviderId,
			cancellationToken
		);

		if (user is null)
		{
			return null;
		}

		return new GetUserByAuthIdentityResult(
			user.Id,
			user.Email,
			user.FirstName,
			user.LastName,
			user.CreatedAt
		);
	}
}
