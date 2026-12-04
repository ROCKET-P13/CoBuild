using FluentMigrator;

namespace CoBuild.Database.Migrations.Migrations;

[Migration(202611300001)]
public class InitialCreate : Migration
{
	public override void Up()
	{
		Create.Schema("users");
		Create.Schema("developer_profiles");
		Create.Schema("projects");
		Create.Schema("applications");
		Create.Schema("memberships");
		Create.Schema("technologies");
	}

	public override void Down()
	{
		Delete.Schema("technologies");
		Delete.Schema("memberships");
		Delete.Schema("applications");
		Delete.Schema("projects");
		Delete.Schema("developer_profiles");
		Delete.Schema("users");
	}
}