

using CodeKeepShop.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeKeepShop.Data;

public class DB_API:DbContext
{
    public DbSet<Users> Users { get; set; }

   
    public DB_API(DbContextOptions<DB_API> options) : base(options)
    {
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        return;

    }
}
