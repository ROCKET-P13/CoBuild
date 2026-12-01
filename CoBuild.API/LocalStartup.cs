using CoBuild.API.Authentication;
using CoBuild.Modules.Users;
using FastEndpoints;

namespace CoBuild.API;

public class LocalStartup(IConfiguration configuration)
{
	public IConfiguration Configuration { get; } = configuration;

	public void ConfigureServices(IServiceCollection services)
	{
		services.AddFastEndpoints();
		services.AddUsersModule(Configuration);
		services.AddAuth0Authentication(Configuration);
	}

	public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
	{
		if (env.IsDevelopment())
		{
			Console.WriteLine("Development");
		}

		app.UseHttpsRedirection();
		app.UseRouting();

		app.UseAuthentication();
		app.UseAuthorization();

		app.UseEndpoints(endpoints =>
		{
			endpoints.MapFastEndpoints();
		});
	}
}
