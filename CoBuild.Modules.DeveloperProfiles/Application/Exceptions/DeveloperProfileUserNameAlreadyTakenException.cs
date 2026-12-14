namespace CoBuild.Modules.DeveloperProfiles.Application.Exceptions;

public sealed class DeveloperProfileUserNameAlreadyTakenException()
	: Exception("This username is already taken.");