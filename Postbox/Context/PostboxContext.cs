using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Postbox.Entities;

namespace Postbox.Context
{
    public class PostboxContext : IdentityDbContext<AppUser>
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost;initial catalog=PostboxDb;integrated security=true;trust server certificate=true");
        }

        public DbSet<Message> Messages { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<UserMessage> UserMessages { get; set; }
        public DbSet<Draft> Drafts { get; set; }
    }
}
