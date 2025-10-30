using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VinhManageFiles.Domain.Entities;

namespace VinhManageFiles.Infrastructure.Persistence.Configurations;

public class ChatConfiguration : IEntityTypeConfiguration<VinhChat>
{
    public void Configure(EntityTypeBuilder<VinhChat> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .ValueGeneratedOnAdd();

        builder.Property(c => c.ChatType)
            .IsRequired();

        builder.Property(c => c.Title)
            .HasMaxLength(50)
            .IsRequired();

        // Navigation Properties
        builder
            .HasMany(c => c.Messages)
            .WithOne(m => m.Chat)
            .HasForeignKey(m => m.ChatId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(c => c.UserChats)
            .WithOne(uc => uc.Chat)
            .HasForeignKey(uc => uc.ChatId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}