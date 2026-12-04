namespace CoBuild.Modules.DeveloperProfiles.Application.UseCases.GetDeveloperProfile;

public sealed record GetDeveloperProfileResult(
	Guid Id,
	Guid UserId,
	string UserName,
	string DisplayName,
	string? Bio,
	string? AvatarUrl,
	int? AvailableHoursPerWeek,
	string Timezone
);
