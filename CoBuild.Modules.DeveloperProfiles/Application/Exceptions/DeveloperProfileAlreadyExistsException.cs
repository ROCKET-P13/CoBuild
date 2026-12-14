namespace CoBuild.Modules.DeveloperProfiles.Application.Exceptions;

public sealed class DeveloperProfileAlreadyExistsException()
	: Exception("This username is already taken.");
