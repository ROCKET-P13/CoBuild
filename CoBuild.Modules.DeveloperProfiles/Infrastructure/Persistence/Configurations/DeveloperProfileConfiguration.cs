using CoBuild.Modules.DeveloperProfiles.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CoBuild.Modules.DeveloperProfiles.Infrastructure.Persistence.Configurations;

public sealed class DeveloperProfileConfiguration : IEntityTypeConfiguration<DeveloperProfile>
{
	public void Configure(EntityTypeBuilder<DeveloperProfile> builder)
	{
		builder.ToTable("developer_profiles", "developer_profiles");

		builder.HasKey(profile => profile.Id);

		builder.Property(profile => profile.Id).HasColumnName("id");
		builder.Property(profile => profile.UserId).HasColumnName("user_id").IsRequired();

		builder
			.Property(profile => profile.UserName)
			.HasColumnName("user_name")
			.HasMaxLength(50)
			.IsRequired();

		builder
			.Property(profile => profile.DisplayName)
			.HasColumnName("display_name")
			.HasMaxLength(100)
			.IsRequired();

		builder.Property(profile => profile.Bio).HasColumnName("bio").HasMaxLength(2000);

		builder
			.Property(profile => profile.AvatarUrl)
			.HasColumnName("avatar_url")
			.HasMaxLength(2048);

		builder
			.Property(profile => profile.AvailableHoursPerWeek)
			.HasColumnName("available_hours_per_week");

		builder
			.Property(profile => profile.Timezone)
			.HasColumnName("timezone")
			.HasMaxLength(100)
			.IsRequired();

		builder
			.HasIndex(profile => profile.UserId)
			.IsUnique()
			.HasDatabaseName("uq_developer_profiles_user_id");

		builder
			.HasIndex(profile => profile.UserName)
			.IsUnique()
			.HasDatabaseName("uq_developer_profiles_user_name");
	}
}
