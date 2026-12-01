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
	}

	public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
	{
		if (env.IsDevelopment())
		{
			Console.WriteLine("Development");
		}

		app.UseHttpsRedirection();
		app.UseRouting();

		app.UseEndpoints(endpoints =>
		{
			endpoints.MapFastEndpoints();
		});
	}
}
