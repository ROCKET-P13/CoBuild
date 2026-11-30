namespace CoBuild.Modules.Users.Entities;

public class User
{
	public Guid Id { get; private set; }

	public string AuthProvider { get; private set; } = string.Empty;
	public string AuthProviderId { get; private set; } = string.Empty;

	public string FirstName { get; private set; } = string.Empty;
	public string LastName { get; private set; } = string.Empty;

	public string Email { get; private set; } = string.Empty;

	public DateTimeOffset CreatedAt { get; private set; }

	private User() { }

	public User(
		Guid id,
		string authProvider,
		string authProviderId,
		string firstName,
		string lastName,
		string email,
		DateTimeOffset createdAt
	)
	{
		Id = id;
		AuthProvider = authProvider;
		AuthProviderId = authProviderId;
		FirstName = firstName;
		LastName = lastName;
		Email = email;
		CreatedAt = createdAt;
	}
}
