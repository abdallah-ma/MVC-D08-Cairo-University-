using D08_Commerce.Models;

namespace D08.Repositories.Interfaces
{
    public interface ICustomerRepository
    {

        Customer GetCustomerById(int id);

        List<Customer> GetAllCustomers();

        int Add(Customer trainee);

        int Update(Customer trainee);

        int Delete(int id);

    }
}
