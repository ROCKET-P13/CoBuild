using CoBuild.Modules.DeveloperProfiles.Application.UseCases.GetDeveloperProfile;
using CoBuild.Modules.Users.Application.UseCases.GetUserByAuthIdentity;
using FastEndpoints;

namespace CoBuild.API.Endpoints.DeveloperProfiles;

public sealed class GetDeveloperProfileEndpoint(
	GetUserByAuthIdentityHandler getUserByAuthIdentityHandler,
	GetDeveloperProfileHandler getDeveloperProfileHandler
) : EndpointWithoutRequest<GetDeveloperProfileResponse>
{
	public override void Configure()
	{
		Get("/api/developer-profiles/me");
	}

	public override async Task HandleAsync(CancellationToken cancellationToken)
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

		var developerProfile = await getDeveloperProfileHandler.HandleAsync(
			new GetDeveloperProfileQuery(user.Id),
			cancellationToken
		);

		if (developerProfile is null)
		{
			await Send.NotFoundAsync(cancellationToken);
			return;
		}

		await Send.OkAsync(
			new GetDeveloperProfileResponse(
				developerProfile.Id,
				developerProfile.UserId,
				developerProfile.UserName,
				developerProfile.DisplayName,
				developerProfile.Bio,
				developerProfile.AvatarUrl,
				developerProfile.AvailableHoursPerWeek,
				developerProfile.Timezone
			),
			cancellationToken
		);
	}
}

public sealed record GetDeveloperProfileResponse(
	Guid Id,
	Guid UserId,
	string UserName,
	string DisplayName,
	string? Bio,
	string? AvatarUrl,
	int? AvailableHoursPerWeek,
	string Timezone
);
