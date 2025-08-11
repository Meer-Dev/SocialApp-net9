using API.Entities;
using Microsoft.EntityFrameworkCore;

namespace API.Data;
// DbSet represents a collection of entities in the database
// Each DbSet corresponds to a table in the database
public class DataContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<AppUser> Users { get; set; }
}


        

