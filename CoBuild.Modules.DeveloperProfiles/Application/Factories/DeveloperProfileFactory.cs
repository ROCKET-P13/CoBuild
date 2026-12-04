using CoBuild.Modules.DeveloperProfiles.Entities;

namespace CoBuild.Modules.DeveloperProfiles.Application.Factories;

public sealed class DeveloperProfileFactory : IDeveloperProfileFactory
{
	public DeveloperProfile Create(DeveloperProfileFactoryDTO dto)
	{
		return new DeveloperProfile(
			Guid.NewGuid(),
			dto.UserId,
			dto.UserName,
			dto.DisplayName,
			dto.Bio,
			dto.AvatarUrl,
			dto.AvailableHoursPerWeek,
			dto.Timezone
		);
	}
}
