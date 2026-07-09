using Microsoft.EntityFrameworkCore;
using SimpleCrud.Models.Entities;

namespace SimpleCrud.Models.Context
{
    public class StoreContext : DbContext
    {
        public StoreContext(DbContextOptions<StoreContext> options) : base(options){ }

        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }

    }
}
