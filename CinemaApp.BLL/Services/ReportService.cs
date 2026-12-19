using CinemaApp.BLL.DTOs.Reports;
using CinemaApp.DAL.Models;
using CinemaApp.DAL.Repositories;

namespace CinemaApp.BLL.Services;

public class ReportService
{
    private readonly IRepository<Movie> _movieRepository;
    private readonly IRepository<Session> _sessionRepository;
    private readonly IRepository<Ticket> _ticketRepository;

    internal ReportService(
        IRepository<Movie> movieRepository,
        IRepository<Session> sessionRepository,
        IRepository<Ticket> ticketRepository)
    {
        _movieRepository = movieRepository;
        _sessionRepository = sessionRepository;
        _ticketRepository = ticketRepository;
    }

    public MovieRevenueReportDto GetMovieRevenue()
    {
        List<Movie> movies = _movieRepository.GetAll();
        List<Session> sessions = _sessionRepository.GetAll();
        List<Ticket> tickets = _ticketRepository.GetAll();

        List<MovieRevenueRowDto> rows = new();

        foreach (Movie movie in movies)
        {
            HashSet<int> movieSessionIds = sessions
                .Where(session => session.MovieId == movie.Id)
                .Select(session => session.Id)
                .ToHashSet();

            List<Ticket> movieTickets = tickets
                .Where(ticket => movieSessionIds.Contains(ticket.SessionId))
                .ToList();

            rows.Add(new MovieRevenueRowDto
            {
                MovieId = movie.Id,
                MovieTitle = movie.Title,
                TicketsSold = movieTickets.Count,
                Revenue = movieTickets.Sum(ticket => ticket.Price)
            });
        }

        List<MovieRevenueRowDto> orderedRows = rows
            .OrderByDescending(row => row.Revenue)
            .ToList();

        return new MovieRevenueReportDto
        {
            Movies = orderedRows,
            TotalRevenue = orderedRows.Sum(row => row.Revenue)
        };
    }

    public List<SessionOccupancyDto> GetSessionOccupancy()
    {
        List<SessionOccupancyDto> result = new();

        foreach (Session session in _sessionRepository.GetAll())
        {
            int soldCount = _ticketRepository.GetAll()
                .Count(ticket => ticket.SessionId == session.Id);

            Movie? movie = _movieRepository.GetById(session.MovieId);

            result.Add(new SessionOccupancyDto
            {
                SessionId = session.Id,
                MovieTitle = movie?.Title ?? "(movie not found)",
                Hall = (int)session.Hall,
                StartTime = session.StartTime,
                SoldCount = soldCount,
                Capacity = 40,
                OccupancyPercent = soldCount / 40m * 100
            });
        }

        return result
            .OrderBy(item => item.StartTime)
            .ToList();
    }
}