using CinemaApp.BLL.DTOs;
using CinemaApp.DAL.Models;
using CinemaApp.DAL.Repositories;
namespace CinemaApp.BLL.Services;
public class MovieService
{
    private readonly IRepository<Movie> _movieRepository;
    private readonly IRepository<Session> _sessionRepository;

    internal MovieService(
        IRepository<Movie> movieRepository,
        IRepository<Session> sessionRepository)
    {
        _movieRepository = movieRepository;
        _sessionRepository = sessionRepository;
    }

    public List<MovieDto> GetAll()
    {
        List<MovieDto> result = new();

        foreach (Movie movie in _movieRepository.GetAll())
        {
            result.Add(ToDto(movie));
        }

        return result;
    }

    public MovieDto? GetById(int id)
    {
        Movie? movie = _movieRepository.GetById(id);

        if (movie is null)
            return null;

        return ToDto(movie);
    }

    public List<MovieDto> SearchByTitle(string searchText)
    {
        List<MovieDto> result = new();

        if (string.IsNullOrWhiteSpace(searchText))
            return result;

        foreach (Movie movie in _movieRepository.GetAll())
        {
            if (movie.Title.Contains(
                searchText.Trim(),
                StringComparison.OrdinalIgnoreCase))
            {
                result.Add(ToDto(movie));
            }
        }

        return result;
    }

    public void Add(MovieDto movieDto)
    {
        Validate(movieDto);

        Movie movie = ToModel(movieDto);
        _movieRepository.Add(movie);
    }

    public void Update(MovieDto movieDto)
    {
        Movie? existingMovie = _movieRepository.GetById(movieDto.Id);

        if (existingMovie is null)
            throw new ArgumentException("Movie was not found.");

        Validate(movieDto, movieDto.Id);

        Movie updatedMovie = ToModel(movieDto);
        _movieRepository.Update(updatedMovie);
    }

    public void Delete(int id)
    {
        Movie? movie = _movieRepository.GetById(id);

        if (movie is null)
            throw new ArgumentException("Movie was not found.");

        foreach (Session session in _sessionRepository.GetAll())
        {
            if (session.MovieId == id)
                throw new ArgumentException(
                    "This movie has sessions and cannot be deleted.");
        }

        _movieRepository.Delete(id);
    }

    private void Validate(MovieDto movieDto, int? movieIdToIgnore = null)
    {
        string title = movieDto.Title.Trim();

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Movie title cannot be empty.");

        foreach (Movie existingMovie in _movieRepository.GetAll())
        {
            bool isMovieBeingUpdated =
                movieIdToIgnore.HasValue &&
                existingMovie.Id == movieIdToIgnore.Value;

            bool titleAlreadyExists = string.Equals(
                existingMovie.Title,
                title,
                StringComparison.OrdinalIgnoreCase);

            if (!isMovieBeingUpdated && titleAlreadyExists)
                throw new ArgumentException(
                    "A movie with this title already exists.");
        }

        if (movieDto.DurationMinutes < 30 ||
            movieDto.DurationMinutes > 300)
        {
            throw new ArgumentException(
                "Duration must be between 30 and 300 minutes.");
        }

        if (!Enum.IsDefined(typeof(AgeLimit), movieDto.AgeLimit))
            throw new ArgumentException(
                "Age limit must be 0, 6, 12, 16, or 18.");

        // Check that the DTO's genre text is a declared Genre enum member.
        _ = ParseGenre(movieDto.Genre);
    }

    private static MovieDto ToDto(Movie movie)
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

    private static Movie ToModel(MovieDto movieDto)
    {
        return new Movie
        {
            Id = movieDto.Id,
            Title = movieDto.Title.Trim(),
            Genre = ParseGenre(movieDto.Genre),
            DurationMinutes = movieDto.DurationMinutes,
            AgeLimit = (AgeLimit)movieDto.AgeLimit
        };
    }

    private static Genre ParseGenre(string genreName)
    {
        if (!Enum.TryParse(
                genreName,
                ignoreCase: true,
                out Genre parsedGenre) ||
            !Enum.IsDefined(typeof(Genre), parsedGenre))
        {
            throw new ArgumentException("Invalid movie genre.");
        }

        return parsedGenre;
    }
}