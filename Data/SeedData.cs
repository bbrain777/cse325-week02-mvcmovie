using Microsoft.EntityFrameworkCore;
using MvcMovie.Models;

namespace MvcMovie.Data;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using var context = new MvcMovieContext(
            serviceProvider.GetRequiredService<DbContextOptions<MvcMovieContext>>());

        context.Database.EnsureCreated();

        if (context.Movie.Any())
        {
            return;
        }

        context.Movie.AddRange(
            new Movie
            {
                Title = "Black Panther",
                ReleaseDate = DateTime.Parse("2018-2-16"),
                Genre = "Action",
                Price = 9.99M,
                Rating = "PG-13"
            },
            new Movie
            {
                Title = "Hidden Figures",
                ReleaseDate = DateTime.Parse("2016-12-25"),
                Genre = "Drama",
                Price = 8.99M,
                Rating = "PG"
            },
            new Movie
            {
                Title = "Spider Man",
                ReleaseDate = DateTime.Parse("2002-5-3"),
                Genre = "Action",
                Price = 7.99M,
                Rating = "PG-13"
            },
            new Movie
            {
                Title = "The Princess Bride",
                ReleaseDate = DateTime.Parse("1987-9-25"),
                Genre = "Adventure",
                Price = 6.99M,
                Rating = "PG"
            }
        );

        context.SaveChanges();
    }
}
