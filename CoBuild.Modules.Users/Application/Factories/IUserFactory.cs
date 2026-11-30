using CoBuild.Modules.Users.Entities;

namespace CoBuild.Modules.Users.Application.Factories;

public interface IUserFactory
{
	User Create(UserFactoryDTO dto);
}