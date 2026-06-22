using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using AbronalPlatform11.Models; // ይህ መኖሩን አረጋግጥ

namespace AbronalPlatform11.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) :
        IdentityDbContext(options)
    {
        // እነዚህ DbSet-ዎች መኖራቸውን እይ
        public DbSet<Project> Projects { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
    }
}
