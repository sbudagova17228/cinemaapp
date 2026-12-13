namespace CinemaApp.DAL.Models;

public class Movie
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public Genre Genre { get; set; }
    public int DurationMinutes { get; set; }
    public AgeLimit AgeLimit { get; set; }


}