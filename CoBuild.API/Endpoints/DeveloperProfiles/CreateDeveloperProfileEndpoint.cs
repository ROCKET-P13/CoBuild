using CoBuild.Modules.DeveloperProfiles.Application.UseCases.CreateDeveloperProfile;
using CoBuild.Modules.Users.Application.UseCases.GetUserByAuthIdentity;
using FastEndpoints;

namespace CoBuild.API.Endpoints.DeveloperProfiles;

public sealed class CreateDeveloperProfileEndpoint(
	GetUserByAuthIdentityHandler getUserByAuthIdentityHandler,
	CreateDeveloperProfileHandler createDeveloperProfileHandler
) : Endpoint<CreateDeveloperProfileRequest, CreateDeveloperProfileResponse>
{
	public override void Configure()
	{
		Post("/api/developer-profiles");
	}

	public override async Task HandleAsync(
		CreateDeveloperProfileRequest request,
		CancellationToken cancellationToken
	)
	{
		var principal = HttpContext.User;

		var issuer = principal.FindFirst("iss")?.Value;
		var subject = principal.FindFirst("sub")?.Value;

		if (string.IsNullOrWhiteSpace(issuer) || string.IsNullOrWhiteSpace(subject))
		{
			await Send.UnauthorizedAsync(cancellationToken);
			return;
		}

		var user = await getUserByAuthIdentityHandler.HandleAsync(
			new GetUserByAuthIdentityQuery(issuer, subject),
			cancellationToken
		);

		if (user is null)
		{
			await Send.NotFoundAsync(cancellationToken);
			return;
		}

		var result = await createDeveloperProfileHandler.HandleAsync(
			new CreateDeveloperProfileCommand(
				user.Id,
				request.UserName,
				request.DisplayName,
				request.Bio,
				request.AvatarUrl,
				request.AvailableHoursPerWeek,
				request.Timezone
			),
			cancellationToken
		);

		await Send.OkAsync(
			new CreateDeveloperProfileResponse(
				result.Id,
				result.UserId,
				result.UserName,
				result.DisplayName,
				result.Bio,
				result.AvatarUrl,
				result.AvailableHoursPerWeek,
				result.Timezone
			),
			cancellationToken
		);
	}
}

public sealed record CreateDeveloperProfileRequest(
	string UserName,
	string DisplayName,
	string? Bio,
	string? AvatarUrl,
	int? AvailableHoursPerWeek,
	string Timezone
);

public sealed record CreateDeveloperProfileResponse(
	Guid Id,
	Guid UserId,
	string UserName,
	string DisplayName,
	string? Bio,
	string? AvatarUrl,
	int? AvailableHoursPerWeek,
	string Timezone
);
