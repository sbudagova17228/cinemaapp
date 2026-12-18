using CinemaApp.BLL.DTOs;
using CinemaApp.DAL.Models;
using CinemaApp.DAL.Repositories;
namespace CinemaApp.BLL.Services;

public class MovieServices
{
    private readonly IRepository<Movie> movieRepo;
    public MovieServices(IRepository<Movie> mRepo)
    {
        movieRepo=mRepo;
    }
    private MovieDto ToDto(Movie movie)
    {
        return new MovieDto
        {
            Id = movie.Id,
            Title = movie.Title,
            Genre = movie.Genre.ToString(),
            DurationMinutes = movie.DurationMinutes,
            AgeLimit = (int)movie.AgeLimit
        };
    }
    private void Validate(MovieDto movieDto, int? movieIdToIgnore = null)
    {
        
    }
    private static Genre ParseGenre(string genre)
    {
        if (Enum.TryParse(
                genre,
                ignoreCase: true,
                out Genre parsedGenre) &&
            Enum.IsDefined(typeof(Genre), parsedGenre))
        {
            return parsedGenre; 
        }
        throw new ArgumentException("Invalid movie genre.");
    }
    
    private static Movie ToModel(MovieDto movieDto)
    {
        return new Movie
        {
            Id = movieDto.Id,
            Title = movieDto.Title,
            Genre = ParseGenre(movieDto.Genre),
            DurationMinutes = movieDto.DurationMinutes,
            AgeLimit = (AgeLimit)movieDto.AgeLimit,
        };
    }
    List<MovieDto> GetAll()
    {
        List<MovieDto> result = new();
        foreach(Movie movie in movieRepo.GetAll())
        {
            result.Add(ToDto(movie));
        }
        return result;
    }
    MovieDto? GetById(int id)
    {
        var movie = movieRepo.GetById(id);
        if(movie is null)
        {
            return null;
        }

        return ToDto(movie);
    }
    List<MovieDto> SearchByTitle(string title)
    {
        List<MovieDto> result = new();
        if (string.IsNullOrWhiteSpace(title))
        {
            return result;
        }
        foreach(Movie movie in movieRepo.GetAll())
        {
            if(movie.Title.Contains(title.Trim(),
             StringComparison.OrdinalIgnoreCase))
            {
                result.Add(ToDto(movie));
            }
        }
        return result;
        
    }
    void Add(MovieDto movie)
    {
    }
    void Update(MovieDto movie)
    {
       
    }
    void Delete(int id)
    {
        
    }
    
}