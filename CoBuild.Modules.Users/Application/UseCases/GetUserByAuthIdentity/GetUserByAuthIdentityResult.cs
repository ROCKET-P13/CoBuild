namespace CoBuild.Modules.Users.Application.UseCases.GetUserByAuthIdentity;

public sealed record GetUserByAuthIdentityResult(
	Guid Id,
	string Email,
	string FirstName,
	string LastName,
	DateTimeOffset CreatedAt
);