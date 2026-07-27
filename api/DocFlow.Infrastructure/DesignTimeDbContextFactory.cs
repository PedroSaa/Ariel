using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DocFlow.Infrastructure;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<DocFlowDbContext>
{
    public DocFlowDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<DocFlowDbContext>();
        optionsBuilder.UseNpgsql("Host=localhost;Database=DocFlow;Username=postgres;Password=postgres", npgsql => npgsql.MigrationsAssembly("DocFlow.Infrastructure"));
        return new DocFlowDbContext(optionsBuilder.Options);
    }
}
