using System;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<TeamMember> TeamMembers => Set<TeamMember>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Song> Songs => Set<Song>();
    public DbSet<FavoriteBreakfast> FavoriteBreakfasts => Set<FavoriteBreakfast>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TeamMember>().HasData(
            new TeamMember
            {
                Id = 16166,
                FullName = "Mary Metzger",
                BirthDate = new DateTime(2006, 5, 16),
                CollegeProgram = "Software Application Development & Cybersecurity",
                YearInProgram = "Junior"
            },
            new TeamMember
            {
                Id = 16167,
                FullName = "Fatima Kasim",
                BirthDate = new DateTime(2003, 5, 11),
                CollegeProgram = "Software Application Development & Game Development",
                YearInProgram = "Junior"
            },
            new TeamMember
            {
                Id = 16168,
                FullName = "Ava Beatty",
                BirthDate = new DateTime(2005, 6, 6),
                CollegeProgram = "Software Application Development",
                YearInProgram = "Junior"
            }
        );

        modelBuilder.Entity<Book>().HasData(
            new Book
            {
                Id = 1,
                Title = "Jitterbug Perfume",
                Author = "Tom Robbins",
                Genre = "Literary-Fiction",
                PublishedYear = "1984"
            },
            new Book
            {
                Id = 2,
                Title = "The Nightingale",
                Author = "Kristin Hannah",
                Genre = "Historical-Fiction",
                PublishedYear = "2015"
            },
            new Book
            {
                Id = 3,
                Title = "Animal Farm",
                Author = "George Orwell",
                Genre = "Dystopian-Fiction",
                PublishedYear = "1945"
            }
        );

        modelBuilder.Entity<Song>().HasData(
            new Song
            {
                Id = 1,
                Title = "KANTE",
                Artist = "Davido",
                Genre = "Afropop",
                Album = "Timeless"
            },
            new Song
            {
                Id = 2,
                Title = "Sure Of",
                Artist = "Caamp",
                Genre = "Alternative",
                Album = "Lavender Days"
            },
            new Song
            {
                Id = 3,
                Title = "Drops of Jupiter",
                Artist = "Train",
                Genre = "Pop Rock",
                Album = "Drops of Jupiter"
            }
        );

        modelBuilder.Entity<FavoriteBreakfast>().HasData(
            new FavoriteBreakfast
            {
                Id = 1,
                Name = "Fatima Kasim",
                Description = "A classic sweet and savory breakfast combination.",
                MainIngredient = "Chicken and Waffles",
                Rating = "5"
            },
            new FavoriteBreakfast
            {
                Id = 2,
                Name = "Mary Metzger",
                Description = "A warm and customizable breakfast favorite.",
                MainIngredient = "Pancakes",
                Rating = "5"
            },
            new FavoriteBreakfast
            {
                Id = 3,
                Name = "Ava Beatty",
                Description = "A light breakfast that can be served with sweet toppings.",
                MainIngredient = "Crepes",
                Rating = "5"
            }
        );
    }
}
