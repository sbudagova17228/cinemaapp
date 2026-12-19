using System.Globalization;
using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public class FileMovieRepository : TextFileRepository<Movie>
{
    public FileMovieRepository() : base("movies.txt")
    {
    }

    protected override int GetId(Movie movie) => movie.Id;

    protected override void SetId(Movie movie, int id)
    {
        movie.Id = id;
    }

    protected override string Serialize(Movie movie)
    {
        return string.Join("|",
            movie.Id.ToString(CultureInfo.InvariantCulture),
            movie.Title,
            movie.Genre.ToString(),
            movie.DurationMinutes.ToString(CultureInfo.InvariantCulture),
            ((int)movie.AgeLimit).ToString(CultureInfo.InvariantCulture));
    }

    protected override Movie Deserialize(string line)
    {
        string[] fields = line.Split('|');

        if (fields.Length != 5)
            throw new FormatException("Invalid movie record in movies.txt.");

        int id = int.Parse(fields[0], CultureInfo.InvariantCulture);
        int duration = int.Parse(fields[3], CultureInfo.InvariantCulture);
        int ageNumber = int.Parse(fields[4], CultureInfo.InvariantCulture);

        if (!Enum.TryParse(fields[2], true, out Genre genre) ||
            !Enum.IsDefined(typeof(Genre), genre))
        {
            throw new FormatException("Invalid movie genre in movies.txt.");
        }

        if (!Enum.IsDefined(typeof(AgeLimit), ageNumber))
            throw new FormatException("Invalid age limit in movies.txt.");

        return new Movie
        {
            Id = id,
            Title = fields[1],
            Genre = genre,
            DurationMinutes = duration,
            AgeLimit = (AgeLimit)ageNumber
        };
    }
}