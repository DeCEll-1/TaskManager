using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskManager.Domain.Constants;
using TaskManager.Domain.Entities;

namespace TaskManager.Infrastructure.Persistence.Configurations;

public sealed class UserConfiguration : BaseEntityConfiguration<User>
{
    public override void Configure(EntityTypeBuilder<User> builder)
    {
        base.Configure(builder);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(UserConstants.NameMaxLength);

        builder.Property(x => x.Email)
            .IsRequired()
            .HasMaxLength(UserConstants.EmailMaxLength);

        builder.HasIndex(x => x.Email)
            .IsUnique();

        builder.Property(x => x.PasswordHash)
            .IsRequired();

    }
}
