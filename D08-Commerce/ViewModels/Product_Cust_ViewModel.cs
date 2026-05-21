using D08_Commerce.Models;

namespace D08_Commerce.ViewModels
{
    public class Product_Cust_ViewModel
    {

        public int CustomerId { get; set; }

        public string CustomerName { get; set; }

        public IEnumerable<Product> Products { get; set; }

    }
}
