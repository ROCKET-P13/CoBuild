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

		builder.Property(user => user.AuthProvider).HasColumnName("auth_provider").IsRequired();
		builder
			.Property(user => user.AuthProviderId)
			.HasColumnName("auth_provider_id")
			.IsRequired();

		builder.Property(user => user.FirstName).HasColumnName("first_name").IsRequired();
		builder.Property(user => user.LastName).HasColumnName("last_name").IsRequired();
		builder.Property(user => user.Email).HasColumnName("email").IsRequired();
		builder.Property(user => user.CreatedAt).HasColumnName("created_at").IsRequired();

		builder.HasIndex(user => new { user.AuthProvider, user.AuthProviderId }).IsUnique();

		builder.HasIndex(user => user.Email).IsUnique();
	}
}