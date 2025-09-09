namespace GraphQLDemo.Models
{
    public class Order
    {
        public int Id { get; set; }
        public double Amount { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }
    }
}
