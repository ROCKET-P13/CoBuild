using CoBuild.Modules.Users.Entities;

namespace CoBuild.Modules.Users.Application.Factories;

public sealed class UserFactory : IUserFactory
{
	public User Create(UserFactoryDTO dto)
	{
		return new User(
			Guid.NewGuid(),
			dto.AuthProvider,
			dto.AuthProviderId,
			dto.FirstName,
			dto.LastName,
			dto.Email,
			DateTimeOffset.UtcNow
		);
	}
}
