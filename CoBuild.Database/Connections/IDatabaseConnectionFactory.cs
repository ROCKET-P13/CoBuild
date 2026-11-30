using System.Data.Common;

namespace CoBuild.Database.Connections;

public interface IDatabaseConnectionFactory
{
	DbConnection CreateConnection();
}
