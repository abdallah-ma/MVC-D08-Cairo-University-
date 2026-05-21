using System.ComponentModel.DataAnnotations.Schema;

namespace D08_Commerce.Models
{
    public class Product
    {

        public int Id { get; set; }

        public string Name { get; set; }

        public string Image { get; set; }

        public decimal Price { get; set; }

        public string Description { get; set; }

        [ForeignKey("Customer")]
        public int CustId { get; set; }

        public Customer Customer { get; set; }

    }
}
