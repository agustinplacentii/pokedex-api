using Microsoft.EntityFrameworkCore;
using PokedexApi.Models;

public class AppDbContext : DbContext
{
    public DbSet<Pokemon> Pokemons { get; set; } // plural

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pokemon>(entity =>
        {
            entity.ToTable("pokemon");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.Type_Id).HasColumnName("type_id");
            entity.Property(e => e.Height).HasColumnName("height");
            entity.Property(e => e.Weight).HasColumnName("weight");
            entity.Property(e => e.Weakness).HasColumnName("weakness");
        });
    }
}