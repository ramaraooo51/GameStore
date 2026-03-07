using Microsoft.EntityFrameworkCore;
using GameStore.API.Entities;

namespace GameStore.API.Data;

public class GameStoreContext(DbContextOptions<GameStoreContext> options) : DbContext(options)
{
    public DbSet<Games> Game => Set<Games>();

    public DbSet<Genre> Genre => Set<Genre>();



    
    override protected void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Genre>()
            .HasData(
                new Genre { Id = 1, Name = "Action & Open world" },
                new Genre { Id = 2, Name = "Adventure" },
                new Genre { Id = 3, Name = "RPG" },
                new Genre { Id = 4, Name = "Strategy" },
                new Genre { Id = 5, Name = "Sports" }
            );
    }


}
