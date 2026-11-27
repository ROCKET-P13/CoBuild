namespace CoBuildAPI.Entities;

public class DeveloperProfile
{
	public Guid Id { get; set; }

	public Guid UserId { get; set; }
	public User User { get; set; } = null!;

	public required string UserName { get; set; }
	public required string DisplayName { get; set; }
	public string? Bio { get; set; }
	public string? AvatarUrl { get; set; }

	public int? AvailableHoursPerWeek { get; set; }
	public required string Timezone { get; set; }

	public ICollection<Technology> Technologies { get; set; } = [];
}
