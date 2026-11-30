using CoBuildAPI.Endpoints.Projects.Requests;
using CoBuildAPI.Endpoints.Projects.Responses;
using FastEndpoints;

namespace CoBuildAPI.Endpoints.Projects.Get;

sealed class Get : Endpoint<GetProjectRequest, GetProjectResponse>
{
	public override void Configure()
	{
		Get("/api/projects/{id:guid}");
		AllowAnonymous();
	}

	public override async Task HandleAsync(GetProjectRequest request, CancellationToken ct)
	{
		var res = new GetProjectResponse { Id = request.Id, Name = "Project Name" };
		await Send.OkAsync(res, ct);
	}
}
