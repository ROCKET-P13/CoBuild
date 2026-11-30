using CoBuildAPI.Endpoints.Users.DTOs;
using FastEndpoints;

namespace CoBuildAPI.Endpoints.Users.Get;

sealed class GetCurrentUser : EndpointWithoutRequest<GetCurrentUserResponse>
{
	public override void Configure()
	{
		Get("/api/users/me");
		AllowAnonymous();
	}

	public override async Task HandleAsync(CancellationToken cancellationToken)
	{
		await Send.OkAsync(new() { Message = "TODO: after auth0 setup" }, cancellationToken);
	}
}
