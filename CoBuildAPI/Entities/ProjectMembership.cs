using CoBuildAPI.Enums;

namespace CoBuildAPI.Entities;

public class ProjectMembership
{
	public Guid Id { get; set; }
	public Guid ProjectId { get; set; }
	public Project Project { get; set; } = null!;
	public bool IsActive { get; set; }

	public ProjectRole Role { get; set; }

	public DateTimeOffset JoinedAt { get; set; }
	public DateTimeOffset? LeftAt { get; set; }
}
