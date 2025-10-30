using Microsoft.EntityFrameworkCore;
using VinhManageFiles.Domain.Entities;
using VinhManageFiles.Infrastructure.Persistence.Configurations;

namespace VinhManageFiles.Infrastructure.Persistence;

public class VinhManageAppDbContext(DbContextOptions<VinhManageAppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<VinhMessage> Messages { get; set; }
    public DbSet<VinhChat> Chats { get; set; }
    public DbSet<UserChat> UserChats { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new MessageConfiguration());
        modelBuilder.ApplyConfiguration(new ChatConfiguration());
        modelBuilder.ApplyConfiguration(new UserChatConfiguration());
    }
}
