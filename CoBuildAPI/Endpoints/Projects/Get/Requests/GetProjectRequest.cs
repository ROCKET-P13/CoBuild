using FastEndpoints;

namespace CoBuildAPI.Endpoints.Projects.Requests;

public class GetProjectRequest
{
	[RouteParam]
	public Guid Id { get; set; }
}