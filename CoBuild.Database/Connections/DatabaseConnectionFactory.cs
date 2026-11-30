using System.Data.Common;
using CoBuild.Database.Configuration;
using Microsoft.Extensions.Options;
using Npgsql;

namespace CoBuild.Database.Connections;

internal sealed class DatabaseConnectionFactory(IOptions<DatabaseOptions> options)
	: IDatabaseConnectionFactory
{
	private readonly string _connectionString = options.Value.ConnectionString;

	public DbConnection CreateConnection()
	{
		return new NpgsqlConnection(_connectionString);
	}
}
