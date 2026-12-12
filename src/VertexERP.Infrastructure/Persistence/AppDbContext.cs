using Microsoft.EntityFrameworkCore;
using VertexERP.Application.Common.Abstractions;
using VertexERP.Domain.Modules.Catalog.Entities;

namespace VertexERP.Infrastructure.Persistence;

public class AppDbContext : DbContext, IAppDbContext
{
    // Catalog
    public DbSet<Product> Products { get; set; }

    public AppDbContext
        (DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
