using CoBuild.Modules.Users.Application.UseCases.CreateOrGetUser;
using FastEndpoints;

namespace CoBuild.API.Endpoints.Users;

public sealed class GetCurrentUserEndpoint(CreateOrGetUserHandler createOrGetUserHandler)
	: EndpointWithoutRequest<GetCurrentUserResponse>
{
	public override void Configure()
	{
		Get("/api/users/me");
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

		var email = principal.FindFirst("email")?.Value;
		var firstName = principal.FindFirst("given_name")?.Value;
		var lastName = principal.FindFirst("family_name")?.Value;

		if (
			string.IsNullOrWhiteSpace(email)
			|| string.IsNullOrWhiteSpace(firstName)
			|| string.IsNullOrWhiteSpace(lastName)
		)
		{
			await HttpContext.Response.WriteAsJsonAsync(
				new
				{
					Message = "The acccess token is missing required profile claims.",
					RequiredClaims = new[] { "email", "given_name", "family_name" },
				},
				cancellationToken
			);

			return;
		}

		var command = new CreateOrGetUserCommand(
			AuthProvider: issuer,
			AuthProviderId: subject,
			Email: email,
			FirstName: firstName,
			LastName: lastName
		);

		var user = await createOrGetUserHandler.HandleAsync(command, cancellationToken);

		await Send.OkAsync(
			new GetCurrentUserResponse(
				user.Id,
				user.Email,
				user.FirstName,
				user.LastName,
				user.CreatedAt
			),
			cancellationToken
		);
	}
}

public sealed record GetCurrentUserResponse(
	Guid Id,
	string Email,
	string FirstName,
	string LastName,
	DateTimeOffset CreatedAt
);
