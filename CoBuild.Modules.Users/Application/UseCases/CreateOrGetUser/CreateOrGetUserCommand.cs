namespace CoBuild.Modules.Users.Application.UseCases.CreateOrGetUser;

public sealed record CreateOrGetUserCommand(
	string AuthProvider,
	string AuthProviderId,
	string Email,
	string FirstName,
	string LastName
);