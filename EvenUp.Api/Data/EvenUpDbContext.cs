using Microsoft.EntityFrameworkCore;
using EvenUp.Api.Models;

namespace EvenUp.Api.Data
{
    public class EvenUpDbContext : DbContext{
        public EvenUpDbContext(DbContextOptions<EvenUpDbContext> options): base(options){

        }

        public DbSet<User> Users {get; set;}
        public DbSet<Split> Split {get; set;}
        public DbSet<Debt> Debt {get; set;}
    }
}