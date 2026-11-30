using CoBuild.Database.Migrations.Configuration;
using FluentMigrator.Runner;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddMigrationRunner(builder.Configuration);

using var host = builder.Build();

using var scope = host.Services.CreateScope();

var runner = scope.ServiceProvider.GetRequiredService<IMigrationRunner>();

runner.MigrateUp();
runner.ListMigrations();
