using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public class InMemoryMovieRepository : IRepository<Movie>
{
    private static readonly List<Movie> movies = new();

    public List<Movie> GetAll() => movies.ToList();

    public Movie? GetById(int Id) => movies.FirstOrDefault(m => m.Id == Id);

    public void Add(Movie m)
    {
        m.Id = movies.Count() == 0 ? 1 : movies.Max(m => m.Id) + 1;
        movies.Add(m);
    }

    public void Delete(int Id)
    {
        movies.RemoveAll(m => m.Id == Id);
    }

    public void Update(Movie m)
    {
        int index = movies.FindIndex(movie => movie.Id == m.Id);
        if (index >= 0)
            movies[index] = m;

    }

}