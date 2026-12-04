using CoBuild.API.Authentication;
using CoBuild.Modules.DeveloperProfiles;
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
		services.AddDeveloperProfilesModule(Configuration);
		services.AddAuth0Authentication(Configuration);

		services.AddCors(options =>
		{
			options.AddPolicy(
				"Frontend",
				policy =>
				{
					policy.WithOrigins("http://localhost:5175").AllowAnyHeader().AllowAnyMethod();
				}
			);
		});
	}

	public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
	{
		if (env.IsDevelopment())
		{
			Console.WriteLine("Development");
		}

		app.UseHttpsRedirection();
		app.UseRouting();

		app.UseCors("Frontend");

		app.UseAuthentication();
		app.UseAuthorization();

		app.UseEndpoints(endpoints =>
		{
			endpoints.MapFastEndpoints();
		});
	}
}
