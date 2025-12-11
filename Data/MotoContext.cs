using Microsoft.EntityFrameworkCore;
using MotocrossHistory.Data.Models;

namespace MotocrossHistory.Data;

public class MotoContext : DbContext
{
    public MotoContext(DbContextOptions<MotoContext> options) : base(options) { }

    public DbSet<Rider> Riders => Set<Rider>();
    public DbSet<Championship> Championships => Set<Championship>();
}