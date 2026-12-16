using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskManager.Domain.Constants;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Constants;

namespace TaskManager.Infrastructure.Persistence.Configurations;

public sealed class UserTaskConfiguration : BaseEntityConfiguration<UserTask>
{
    public override void Configure(EntityTypeBuilder<UserTask> builder)
    {
        base.Configure(builder);

        builder.Property(x => x.UserId)
            .IsRequired();

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(UserTaskConstants.MaxTitleLength);

        builder.Property(x => x.Description)
            .HasMaxLength(UserTaskConstants.MaxDescriptionLength);

        builder.Property(x => x.Period)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(x => x.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(x => x.StartDate)
            .IsRequired();

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.UserId, x.Period, x.Status, x.StartDate })
            // this is so that the index is created only from non deleted things
            .HasFilter(ConfigurationConstants.ActiveRowsFilterSql);
    }
}
