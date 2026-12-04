namespace CoBuild.Modules.DeveloperProfiles.Application.Factories;

public class DeveloperProfileFactoryDTO
{
	public required Guid UserId { get; set; }
	public required string UserName { get; set; }
	public required string DisplayName { get; set; }

	public string? Bio { get; set; }
	public string? AvatarUrl { get; set; }

	public int? AvailableHoursPerWeek { get; set; }
	public required string Timezone { get; set; }
}