using FastEndpoints;

namespace CoBuild.API.Endpoints;

public class HealthCheckEndpoint : EndpointWithoutRequest
{
	public override void Configure()
	{
		Get("/api/health");
		AllowAnonymous();
	}

	public override async Task HandleAsync(CancellationToken cancellationToken)
	{
		await Send.OkAsync(new { Status = "Healthy", Application = "CoBuild" }, cancellationToken);
	}
}
