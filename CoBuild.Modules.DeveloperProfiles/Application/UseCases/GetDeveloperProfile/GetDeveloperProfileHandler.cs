using CoBuild.Modules.DeveloperProfiles.Domain.Repositories;

namespace CoBuild.Modules.DeveloperProfiles.Application.UseCases.GetDeveloperProfile;

public sealed class GetDeveloperProfileHandler(
	IDeveloperProfileRepository developerProfileRepository
)
{
	public async Task<GetDeveloperProfileResult?> HandleAsync(
		GetDeveloperProfileQuery query,
		CancellationToken cancellationToken = default
	)
	{
		var developerProfile = await developerProfileRepository.GetByUserIdAsync(
			query.UserId,
			cancellationToken
		);

		if (developerProfile is null)
		{
			return null;
		}

		return new GetDeveloperProfileResult(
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
