using D08_Commerce.Models;
using D08.Repositories.Interfaces;
using D08_ECommerce;

namespace D08_Commerce.Repositories
{
    public class ProductRepository : IProductRepository
    {

        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Product> GetAllProducts()
        {
            return _context.Products.ToList();
        }

        public Product GetProductById(int id)
        {
            return _context.Products.Find(id);
        }

        public int Add(Product course)
        {
            _context.Products.Add(course);
            return _context.SaveChanges();

        }


        public int Update(Product course)
        {
            _context.Products.Update(course);
            return (_context.SaveChanges());
        }

        public int Delete(int id)
        {
            _context.Products.Remove(_context.Products.Find(id));
            return _context.SaveChanges();
        }


    }
}
