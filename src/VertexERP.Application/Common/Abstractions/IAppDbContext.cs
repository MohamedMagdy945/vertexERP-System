
using Microsoft.EntityFrameworkCore;
using VertexERP.Domain.Modules.Catalog.Entities;

namespace VertexERP.Application.Common.Abstractions;

public interface IAppDbContext
{
    // Catalog
    DbSet<Product> Products { get; }
}
