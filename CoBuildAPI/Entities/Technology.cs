namespace CoBuildAPI.Entities;

public class Technology
{
	public Guid Id { get; set; }

	public required string Name { get; set; }
	public required string Slug { get; set; }

	public DateTimeOffset CreatedAt { get; set; }
}
