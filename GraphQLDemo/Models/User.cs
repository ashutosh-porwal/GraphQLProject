namespace GraphQLDemo.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public List<Order> Orders { get; set; } = new();
    }
}
