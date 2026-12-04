namespace CoBuild.Modules.DeveloperProfiles.Application.UseCases.CreateDeveloperProfile;

public sealed record CreateDeveloperProfileCommand(
	Guid UserId,
	string UserName,
	string DisplayName,
	string? Bio,
	string? AvatarUrl,
	int? AvailableHoursPerWeek,
	string Timezone
);
