using CoBuild.API.Authentication;
using CoBuild.Modules.DeveloperProfiles;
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
		services.AddDeveloperProfilesModule(Configuration);
		services.AddAuth0Authentication(Configuration);
	}

	public void Configure(IApplicationBuilder app)
	{
		app.UseRouting();

		app.UseAuthentication();
		app.UseAuthorization();

		app.UseEndpoints(endpoints =>
		{
			endpoints.MapFastEndpoints();
		});
	}
}
