using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace VinhManageFiles.Infrastructure.Persistence;

public static class AppDbContextFactory
{
    public static void AddInMemoryDatabase(this IServiceCollection services)
    {
        //I want to make DB as in memory so you don't need to setup real database
        services.AddDbContext<VinhManageAppDbContext>(options => options.UseInMemoryDatabase("ManageFileDb"));
    }
}
