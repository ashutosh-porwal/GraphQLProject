using GraphQLDemo.Data;
using GraphQLDemo.Models;

namespace GraphQLDemo.GraphQL
{
    public class Mutation
    {
        public User AddUser(AppDbContext context, string name, string email)
        {
            var user = new User { Name = name, Email = email };
            context.Users.Add(user);
            context.SaveChanges();
            return user;
        }

        public Order AddOrder(AppDbContext context, int userId, double amount)
        {
            var order = new Order { UserId = userId, Amount = amount };
            context.Orders.Add(order);
            context.SaveChanges();
            return order;
        }
    }
}
