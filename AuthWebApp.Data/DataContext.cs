using AuthWebApp.Domain;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace AuthWebApp.Data;

public class DataContext : DbContext
{
    public DataContext(DbContextOptions<DataContext> options) : base(options)
    {

    }
    public DbSet<UserLogin> UserLogins { get; set; }
}
