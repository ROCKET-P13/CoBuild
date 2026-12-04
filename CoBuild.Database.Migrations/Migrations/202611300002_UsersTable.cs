using FluentMigrator;

namespace CoBuild.Database.Migrations.Migrations;

[Migration(202611300002)]
public class UsersTable : Migration
{
	public override void Up()
	{
		Create
			.Table("users")
			.InSchema("users")
			.WithColumn("id")
			.AsGuid()
			.PrimaryKey()
			.WithColumn("auth_provider")
			.AsString(100)
			.NotNullable()
			.WithColumn("auth_provider_id")
			.AsString(255)
			.NotNullable()
			.WithColumn("first_name")
			.AsString(100)
			.NotNullable()
			.WithColumn("last_name")
			.AsString(100)
			.NotNullable()
			.WithColumn("email")
			.AsString(100)
			.NotNullable()
			.WithColumn("created_at")
			.AsDateTimeOffset()
			.NotNullable();

		Create
			.UniqueConstraint("uq_users_auth_provider_identity")
			.OnTable("users")
			.WithSchema("users")
			.Columns("auth_provider", "auth_provider_id");

		Create
			.UniqueConstraint("uq_users_email")
			.OnTable("users")
			.WithSchema("users")
			.Column("email");
	}

	public override void Down()
	{
		Delete.Table("users").InSchema("users");
	}
}

