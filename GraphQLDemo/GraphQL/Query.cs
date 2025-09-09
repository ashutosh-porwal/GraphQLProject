using GraphQLDemo.Data;
using GraphQLDemo.Models;

namespace GraphQLDemo.GraphQL
{
    public class Query
    {
        //Get all users
        [UseProjection]
        [UseFiltering]
        [UseSorting]
        public IQueryable<User> GetUsers(AppDbContext context) => context.Users;

        //Get single user by id
        public User? GetUserById(AppDbContext context, int id) =>
            context.Users.FirstOrDefault(u => u.Id == id);

        //Get all orders
        [UseProjection]
        public IQueryable<Order> GetOrders(AppDbContext context) => context.Orders;
    }
}
