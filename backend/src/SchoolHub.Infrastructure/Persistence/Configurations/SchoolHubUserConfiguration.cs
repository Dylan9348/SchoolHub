
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolHub.Domain.Entities;
using SchoolHub.Domain.ValueObjects;

namespace SchoolHub.Infrastructure.Persistence.Configurations;

public sealed class SchoolHubUserConfiguration : IEntityTypeConfiguration<SchoolHubUser>
{
    public void Configure(EntityTypeBuilder<SchoolHubUser> builder)
    {
        builder.ToTable("users", schema: Schemas.Auth);

        builder.Property(u => u.Username)
            .HasConversion(
                u => u.Value,
                u => Username.Create(u)
            )
            .HasMaxLength(Username.MaxLength);
        
        builder.HasIndex(u => u.Username)
            .IsUnique();
        
        builder.Property(u => u.Email)
            .HasConversion(
                e => e.Value,
                e => Email.Create(e)
            )
            .HasMaxLength(Email.MaxLength);
        
        builder.HasIndex(u => u.Email)
            .IsUnique();
        
        builder.Property(u => u.PasswordHash)
            .HasConversion(
                p => p.Value,
                p => PasswordHash.Create(p)
            );
    }
}
