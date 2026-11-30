namespace CoBuildAPI.Endpoints.Projects.Responses;

public class GetProjectResponse
{
	public required Guid Id { get; set; }
	public required string Name { get; set; }
}
