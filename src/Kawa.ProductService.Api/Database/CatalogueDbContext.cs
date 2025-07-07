using Kawa.ProductService.ServiceDefaults.Database.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Kawa.ProductService.ServiceDefaults.Database
{
    public class CatalogueDbContext : DbContext
    {
        public CatalogueDbContext(DbContextOptions<CatalogueDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; } = default!;
    }
}
