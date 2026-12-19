using CinemaApp.BLL.Services;
using CinemaApp.DAL.Models;
using CinemaApp.DAL.Repositories;

namespace CinemaApp.BLL;

public static class CinemaAppFactory
{
    public static CinemaAppServices Create(StorageType storageType)
    {
        IRepository<Movie> movieRepository;
        IRepository<Session> sessionRepository;
        IRepository<Ticket> ticketRepository;

        if (storageType == StorageType.InMemory)
        {
            movieRepository = new InMemoryMovieRepository();
            sessionRepository = new InMemorySessionRepository();
            ticketRepository = new InMemoryTicketRepository();
        }
        else if (storageType == StorageType.File)
        {
            movieRepository = new FileMovieRepository();
            sessionRepository = new FileSessionRepository();
            ticketRepository = new FileTicketRepository();
        }
        else
        {
            throw new ArgumentOutOfRangeException(nameof(storageType));
        }

        MovieService movieService =
            new(movieRepository, sessionRepository);

        SessionService sessionService =
            new(sessionRepository, movieRepository, ticketRepository);

        TicketService ticketService =
            new(ticketRepository, sessionRepository, movieRepository);

        ReportService reportService =
            new(movieRepository, sessionRepository, ticketRepository);

        return new CinemaAppServices(
            movieService,
            sessionService,
            ticketService,
            reportService);
    }
}