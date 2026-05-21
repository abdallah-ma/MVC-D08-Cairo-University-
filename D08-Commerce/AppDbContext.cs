using D08_Commerce.Models;
using Microsoft.EntityFrameworkCore;

namespace D08_ECommerce
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions options) : base(options)
        {


        }


        public DbSet<Customer> Customers { get; set; }

        public DbSet<Product> Products { get; set; }

   

    }
}
