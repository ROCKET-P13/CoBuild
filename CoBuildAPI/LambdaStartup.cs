using CoBuild.Modules.Users;
using FastEndpoints;

namespace CoBuildAPI;

public class LambdaStartup(IConfiguration configuration)
{
	public IConfiguration Configuration { get; } = configuration;

	// This method gets called by the runtime. Use this method to add services to the container
	public void ConfigureServices(IServiceCollection services)
	{
		services.AddUsersModule(Configuration);
		services.AddControllers();
		services.AddDatabase(Configuration);
	}

	// This method gets called by the runtime. Use this method to configure the HTTP request pipeline
	public void Configure(IApplicationBuilder app)
	{
		app.UseFastEndpoints();

		app.UseHttpsRedirection();
		app.UseRouting();

		app.UseAuthorization();

		app.UseEndpoints(endpoints =>
		{
			endpoints.MapControllers();
			endpoints.MapGet(
				"/",
				async context =>
				{
					await context.Response.WriteAsync(
						"Welcome to running ASP.NET Core on AWS Lambda"
					);
				}
			);
		});
	}
}
