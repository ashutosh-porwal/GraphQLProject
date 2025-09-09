
using GraphQLDemo.Data;
using GraphQLDemo.GraphQL;
using HotChocolate.AspNetCore;
using Microsoft.EntityFrameworkCore;

namespace GraphQLDemo
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseInMemoryDatabase("GraphQLDemoDb"));

            //Register GraphQL services
            builder.Services
                .AddGraphQLServer()
                .AddQueryType<Query>()
                .AddMutationType<Mutation>()
                .AddProjections()
                .AddFiltering()
                .AddSorting();

            //builder.Services.AddEndpointsApiExplorer();
            //builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            //if (app.Environment.IsDevelopment())
            //{
            //    app.UseSwagger();
            //    app.UseSwaggerUI();
            //}

            //Enable GraphQL endpoint
            app.MapGraphQL();

            //Enable Playground for tetsing GraphQL queries
            app.UsePlayground();

            app.Run();
        }
    }
}
