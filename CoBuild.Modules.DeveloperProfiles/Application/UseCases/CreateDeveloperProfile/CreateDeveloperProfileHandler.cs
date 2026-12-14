using CoBuild.Modules.DeveloperProfiles.Application.Abstractions;
using CoBuild.Modules.DeveloperProfiles.Application.Exceptions;
using CoBuild.Modules.DeveloperProfiles.Application.Factories;
using CoBuild.Modules.DeveloperProfiles.Domain.Repositories;

namespace CoBuild.Modules.DeveloperProfiles.Application.UseCases.CreateDeveloperProfile;

public sealed class CreateDeveloperProfileHandler(
	IDeveloperProfileRepository developerProfileRepository,
	IDeveloperProfileFactory developerProfileFactory,
	IDeveloperProfilesUnitOfWork unitOfWork
)
{
	public async Task<CreateDeveloperProfileResult> HandleAsync(
		CreateDeveloperProfileCommand command,
		CancellationToken cancellationToken = default
	)
	{
		var existingProfile = await developerProfileRepository.GetByUserIdAsync(
			command.UserId,
			cancellationToken
		);

		if (existingProfile is not null)
		{
			throw new DeveloperProfileAlreadyExistsException();
		}

		var userName = command.UserName.Trim().ToLowerInvariant();
		var existingUserName = await developerProfileRepository.GetByUserNameAsync(
			userName,
			cancellationToken
		);

		if (existingUserName is not null)
		{
			throw new DeveloperProfileUserNameAlreadyTakenException();
		}

		var developerProfile = developerProfileFactory.Create(
			new DeveloperProfileFactoryDTO
			{
				UserId = command.UserId,
				UserName = userName,
				DisplayName = command.DisplayName,
				Bio = command.Bio,
				AvatarUrl = command.AvatarUrl,
				AvailableHoursPerWeek = command.AvailableHoursPerWeek,
				Timezone = command.Timezone,
			}
		);

		await developerProfileRepository.AddAsync(developerProfile, cancellationToken);

		await unitOfWork.SaveChangesAsync(cancellationToken);

		return new CreateDeveloperProfileResult(
			developerProfile.Id,
			developerProfile.UserId,
			developerProfile.UserName,
			developerProfile.DisplayName,
			developerProfile.Bio,
			developerProfile.AvatarUrl,
			developerProfile.AvailableHoursPerWeek,
			developerProfile.Timezone
		);
	}
}
