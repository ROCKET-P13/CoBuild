namespace CoBuild.Modules.DeveloperProfiles.Entities;

public class DeveloperProfile
{
	public Guid Id { get; private set; }
	public Guid UserId { get; private set; }

	public string UserName { get; private set; } = string.Empty;
	public string DisplayName { get; private set; } = string.Empty;

	public string? Bio { get; private set; }
	public string? AvatarUrl { get; private set; }

	public int? AvailableHoursPerWeek { get; private set; }
	public string Timezone { get; private set; } = string.Empty;

	private DeveloperProfile() { }

	public DeveloperProfile(
		Guid id,
		Guid userId,
		string userName,
		string displayName,
		string? bio,
		string? avatarUrl,
		int? availableHoursPerWeek,
		string timezone
	)
	{
		Id = id;
		UserId = userId;
		UserName = userName;
		DisplayName = displayName;
		Bio = bio;
		AvatarUrl = avatarUrl;
		AvailableHoursPerWeek = availableHoursPerWeek;
		Timezone = timezone;
	}
}
