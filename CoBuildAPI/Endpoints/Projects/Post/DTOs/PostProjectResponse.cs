namespace CoBuildAPI.Endpoints.Projects.Post.DTOs;

public class PostProjectResponse
{
	public required Guid Id { get; set; }
	public required string Name { get; set; }
}