using CoBuild.Modules.DeveloperProfiles.Application.Exceptions;
using CoBuild.Modules.DeveloperProfiles.Application.UseCases.CreateDeveloperProfile;
using CoBuild.Modules.Users.Application.UseCases.GetUserByAuthIdentity;
using FastEndpoints;
using FluentValidation;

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

		CreateDeveloperProfileResult result;

		try
		{
			result = await createDeveloperProfileHandler.HandleAsync(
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
		}
		catch (DeveloperProfileAlreadyExistsException)
		{
			await HttpContext.Response.WriteAsJsonAsync(
				new CreateDeveloperProfileErrorResponse(
					"developer_profile_already_exists",
					"You already have a developer profile."
				),
				cancellationToken
			);
			return;
		}
		catch (DeveloperProfileUserNameAlreadyTakenException)
		{
			await HttpContext.Response.WriteAsJsonAsync(
				new CreateDeveloperProfileErrorResponse(
					"username_already_taken",
					"This username is already taken"
				),
				cancellationToken
			);
			return;
		}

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

public sealed record CreateDeveloperProfileErrorResponse(string Code, string Message);

public sealed class CreateDeveloperProfileRequestValidator
	: Validator<CreateDeveloperProfileRequest>
{
	public CreateDeveloperProfileRequestValidator()
	{
		RuleFor(x => x.UserName)
			.NotEmpty()
			.MinimumLength(3)
			.MaximumLength(50)
			.Matches("^[a-zA-Z0-9_-]+$")
			.WithMessage("Username can only contain letters, numbers, underscores, and hyphens.");

		RuleFor(x => x.DisplayName).NotEmpty().MaximumLength(100);

		RuleFor(x => x.Bio).MaximumLength(2000);

		RuleFor(x => x.AvatarUrl)
			.MaximumLength(2048)
			.Must(BeAValidUrl)
			.When(x => !string.IsNullOrWhiteSpace(x.AvatarUrl))
			.WithMessage("Avatar URL must be a valid absolute URL");

		RuleFor(x => x.AvailableHoursPerWeek)
			.InclusiveBetween(0, 168)
			.When(x => x.AvailableHoursPerWeek.HasValue);

		RuleFor(x => x.Timezone)
			.NotEmpty()
			.MaximumLength(100)
			.Must(BeValidTimezone)
			.WithMessage("Timezone must be a valid timezone identifier");
	}

	private static bool BeAValidUrl(string? value)
	{
		return Uri.TryCreate(value, UriKind.Absolute, out var uri)
			&& (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
	}

	private static bool BeValidTimezone(string value)
	{
		try
		{
			TimeZoneInfo.FindSystemTimeZoneById(value);
			return true;
		}
		catch (TimeZoneNotFoundException)
		{
			return false;
		}
		catch (InvalidTimeZoneException)
		{
			return false;
		}
	}
}
