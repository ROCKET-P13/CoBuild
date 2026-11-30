using CoBuild.Modules.Users.Application.Abstractions;
using CoBuild.Modules.Users.Application.Factories;
using CoBuild.Modules.Users.Domain.Repositories;

namespace CoBuild.Modules.Users.Application.UseCases.CreateOrGetUser;

public sealed class CreateOrGetUserHandler(
	IUserRepository userRepository,
	IUserFactory userFactory,
	IUsersUnitOfWork unitOfWork
)
{
	public async Task<CreateOrGetUserResult> HandleAsync(
		CreateOrGetUserCommand command,
		CancellationToken cancellationToken = default
	)
	{
		var existingUser = await userRepository.GetByAuthProviderAsync(
			command.AuthProvider,
			command.AuthProviderId,
			cancellationToken
		);

		if (existingUser is not null)
		{
			return new CreateOrGetUserResult(
				existingUser.Id,
				existingUser.Email,
				existingUser.FirstName,
				existingUser.LastName,
				existingUser.CreatedAt
			);
		}

		var user = userFactory.Create(
			new UserFactoryDTO
			{
				AuthProvider = command.AuthProvider,
				AuthProviderId = command.AuthProviderId,
				Email = command.Email,
				FirstName = command.FirstName,
				LastName = command.LastName,
			}
		);

		await userRepository.AddAsync(user, cancellationToken);

		await unitOfWork.SaveChangesAsync(cancellationToken);

		return new CreateOrGetUserResult(
			user.Id,
			user.Email,
			user.FirstName,
			user.LastName,
			user.CreatedAt
		);
	}
}
