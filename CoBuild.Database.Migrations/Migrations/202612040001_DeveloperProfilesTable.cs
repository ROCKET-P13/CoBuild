using FluentMigrator;

namespace CoBuild.Database.Migrations.Migrations;

[Migration(202612040001)]
public class DeveloperProfilesTable : Migration
{
	public override void Up()
	{
		Create
			.Table("developer_profiles")
			.InSchema("developer_profiles")
			.WithColumn("id")
			.AsGuid()
			.PrimaryKey()
			.WithColumn("user_id")
			.AsGuid()
			.NotNullable()
			.WithColumn("user_name")
			.AsString(50)
			.NotNullable()
			.WithColumn("display_name")
			.AsString(100)
			.NotNullable()
			.WithColumn("bio")
			.AsString(2000)
			.Nullable()
			.WithColumn("avatar_url")
			.AsString(2048)
			.Nullable()
			.WithColumn("available_hours_per_week")
			.AsInt32()
			.Nullable()
			.WithColumn("timezone")
			.AsString(100)
			.NotNullable();

		Create
			.UniqueConstraint("uq_developer_profiles_user_id")
			.OnTable("developer_profiles")
			.WithSchema("developer_profiles")
			.Column("user_id");

		Create
			.UniqueConstraint("uq_developer_profiles_user_name")
			.OnTable("developer_profiles")
			.WithSchema("developer_profiles")
			.Column("user_name");
	}

	public override void Down()
	{
		Delete.Table("developer_profiles").InSchema("developer_profiles");
	}
}
