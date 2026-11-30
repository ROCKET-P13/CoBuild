using CoBuild.Modules.Users.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CoBuild.Modules.Users.Infrastructure.Persistence.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
	public void Configure(EntityTypeBuilder<User> builder)
	{
		builder.ToTable("users", "users");

		builder.HasKey(user => user.Id);

		builder.Property(user => user.Id).HasColumnName("id");

		builder
			.Property(user => user.AuthProvider)
			.HasColumnName("auth_provider")
			.HasMaxLength(100)
			.IsRequired();
		builder
			.Property(user => user.AuthProviderId)
			.HasColumnName("auth_provider_id")
			.HasMaxLength(255)
			.IsRequired();

		builder
			.Property(user => user.FirstName)
			.HasColumnName("first_name")
			.HasMaxLength(100)
			.IsRequired();
		builder
			.Property(user => user.LastName)
			.HasColumnName("last_name")
			.HasMaxLength(100)
			.IsRequired();
		builder.Property(user => user.Email).HasColumnName("email").HasMaxLength(255).IsRequired();
		builder.Property(user => user.CreatedAt).HasColumnName("created_at").IsRequired();

		builder
			.HasIndex(user => new { user.AuthProvider, user.AuthProviderId })
			.IsUnique()
			.HasDatabaseName("uq_users_auth_provider_identity");

		builder.HasIndex(user => user.Email).IsUnique().HasDatabaseName("uq_users_email");
	}
}
