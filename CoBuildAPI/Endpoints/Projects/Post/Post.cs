using CoBuildAPI.Endpoints.Projects.Post.DTOs;
using FastEndpoints;

namespace CoBuildAPI.Endpoints.Projects.Post;

sealed class Post : Endpoint<PostProjectRequest, PostProjectResponse>
{
	public override void Configure()
	{
		Post("/api/projects");
		AllowAnonymous();
	}

	public override async Task HandleAsync(
		PostProjectRequest request,
		CancellationToken cancellationToken
	)
	{
		var res = new PostProjectResponse { Id = Guid.NewGuid(), Name = request.Name! };

		await Send.OkAsync(res, cancellationToken);
	}
}
