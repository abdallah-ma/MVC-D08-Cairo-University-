using D08_Commerce.Models;

namespace D08.Repositories.Interfaces
{
    public interface IProductRepository
    {
        Product GetProductById(int id);

        List<Product> GetAllProducts();

        int Add(Product trainee);

        int Update(Product trainee);

        int Delete(int id);

    }
}
