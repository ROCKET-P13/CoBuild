using Amazon.Lambda.AspNetCoreServer;

namespace CoBuild.API;

public class LambdaEntryPoint : APIGatewayProxyFunction
{
	protected override void Init(IWebHostBuilder builder)
	{
		builder.UseStartup<LambdaStartup>();
	}

	protected override void Init(IHostBuilder builder) { }
}