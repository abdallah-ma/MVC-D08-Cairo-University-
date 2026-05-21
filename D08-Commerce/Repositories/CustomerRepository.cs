using D08_Commerce.Models;
using D08.Repositories.Interfaces;
using D08_ECommerce;
using Microsoft.EntityFrameworkCore;

namespace D08_Commerece.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {

        private readonly AppDbContext _context;
        public CustomerRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Customer> GetAllCustomers()
        {
            return _context.Customers.ToList();
        }
        public Customer? GetCustomerById(int id)
        {
            return _context.Customers.Include(c => c.Products).FirstOrDefault(c => c.Id == id);
        }
        public int Add(Customer track)
        {
            _context.Customers.Add(track);
            return _context.SaveChanges();
        }
        public int Update(Customer track)
        {
            _context.Customers.Update(track);
            return _context.SaveChanges();
        }
        public int Delete(int id)
        {
            var track = GetCustomerById(id);
            if (track != null)
            {
                _context.Customers.Remove(track);
                return _context.SaveChanges();
            }
            return 0;
        }

    }
}
