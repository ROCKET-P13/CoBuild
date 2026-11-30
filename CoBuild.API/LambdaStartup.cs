using CoBuild.Modules.Users;
using FastEndpoints;

namespace CoBuild.API;

public class LambdaStartup(IConfiguration configuration)
{
	public IConfiguration Configuration { get; } = configuration;

	public void ConfigureServices(IServiceCollection services)
	{
		services.AddFastEndpoints();
		services.AddUsersModule(Configuration);
	}

	public void Configure(IApplicationBuilder app)
	{
		app.UseFastEndpoints();
	}
}
