namespace CoBuild.Modules.DeveloperProfiles.Application.UseCases.CreateDeveloperProfile;

public sealed record CreateDeveloperProfileResult(
	Guid Id,
	Guid UserId,
	string UserName,
	string DisplayName,
	string? Bio,
	string? AvatarUrl,
	int? AvailableHoursPerWeek,
	string Timezone
);
