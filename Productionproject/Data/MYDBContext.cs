using Microsoft.EntityFrameworkCore;
using Productionproject.Entities;

namespace Productionproject.Data
{
    public class MYDBContext: DbContext
    {
        public MYDBContext(DbContextOptions<MYDBContext> options) : base(options)
        {
        }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductCategories> ProductCategories { get; set; }
    }
}
