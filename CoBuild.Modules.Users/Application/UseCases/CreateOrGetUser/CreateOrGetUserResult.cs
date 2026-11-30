namespace CoBuild.Modules.Users.Application.UseCases.CreateOrGetUser;

public sealed record CreateOrGetUserResult(
	Guid Id,
	string Email,
	string FirstName,
	string LastName,
	DateTimeOffset CreatedAt
);