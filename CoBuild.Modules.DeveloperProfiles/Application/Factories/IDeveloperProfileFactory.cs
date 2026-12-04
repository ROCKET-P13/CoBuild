using CoBuild.Modules.DeveloperProfiles.Entities;

namespace CoBuild.Modules.DeveloperProfiles.Application.Factories;

public interface IDeveloperProfileFactory
{
	DeveloperProfile Create(DeveloperProfileFactoryDTO dto);
}