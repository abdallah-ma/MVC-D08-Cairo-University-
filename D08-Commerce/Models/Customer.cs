namespace D08_Commerce.Models
{

    public enum Gender
    {
        Male,
        Female
    }
    public class Customer
    {

        public int Id { get; set; }

        public string Name { get; set; }

        public Gender Gender { get; set; }

        public string Email { get; set; }

        public string PhoneNum { get; set; }

        public IEnumerable<Product> Products { get; set; }

    }
}
