using CoBuildAPI.Enums;

namespace CoBuildAPI.Entities;

public class DeveloperTechnology
{
	public Guid DeveloperProfileId { get; set; }
	public DeveloperProfile DeveloperProfile { get; set; } = null!;

	public TechnologyProficiency Proficiency { get; set; }
	public TechnologyGoal Goal { get; set; }

	public Guid TechnologyId { get; set; }
	public Technology Technology { get; set; } = null!;
}
