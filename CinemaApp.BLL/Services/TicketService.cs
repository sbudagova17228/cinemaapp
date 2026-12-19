using CinemaApp.BLL.DTOs;
using CinemaApp.DAL.Models;
using CinemaApp.DAL.Repositories;

namespace CinemaApp.BLL.Services;

public class TicketService
{
    private readonly IRepository<Ticket> _ticketRepository;
    private readonly IRepository<Session> _sessionRepository;
    private readonly IRepository<Movie> _movieRepository;

    internal TicketService(
        IRepository<Ticket> ticketRepository,
        IRepository<Session> sessionRepository,
        IRepository<Movie> movieRepository)
    {
        _ticketRepository = ticketRepository;
        _sessionRepository = sessionRepository;
        _movieRepository = movieRepository;
    }

    public List<TicketDto> GetForSession(int sessionId)
    {
        List<TicketDto> result = new();

        foreach (Ticket ticket in _ticketRepository.GetAll())
        {
            if (ticket.SessionId == sessionId)
                result.Add(ToDto(ticket));
        }

        return result;
    }

    public TicketDto Sell(TicketDto ticketDto, int customerAge)
    {
        Session? session =
            _sessionRepository.GetById(ticketDto.SessionId);

        if (session is null)
            throw new ArgumentException("Session was not found.");

        if (session.StartTime <= DateTime.Now)
            throw new ArgumentException(
                "Tickets can only be sold before the session starts.");

        if (ticketDto.Row < 1 || ticketDto.Row > 5 ||
            ticketDto.Seat < 1 || ticketDto.Seat > 8)
        {
            throw new ArgumentException(
                "Row must be 1–5 and seat must be 1–8.");
        }

        foreach (Ticket existingTicket in _ticketRepository.GetAll())
        {
            bool sameSession =
                existingTicket.SessionId == ticketDto.SessionId;
            bool sameSeat =
                existingTicket.Row == ticketDto.Row &&
                existingTicket.Seat == ticketDto.Seat;

            if (sameSession && sameSeat)
                throw new ArgumentException("That seat is already sold.");
        }

        Movie? movie = _movieRepository.GetById(session.MovieId);

        if (movie is null)
            throw new ArgumentException(
                $"Movie {session.MovieId} for this session was not found.");

        if (customerAge < (int)movie.AgeLimit)
            throw new ArgumentException(
                $"This movie requires an age of {(int)movie.AgeLimit}+.");

        if (string.IsNullOrWhiteSpace(ticketDto.CustomerName))
            throw new ArgumentException(
                "Customer name cannot be empty.");

        Ticket ticket = new Ticket
        {
            SessionId = ticketDto.SessionId,
            Row = ticketDto.Row,
            Seat = ticketDto.Seat,
            CustomerName = ticketDto.CustomerName.Trim(),
            Price = session.Price,
            SoldAt = DateTime.Now
        };

        _ticketRepository.Add(ticket);

        return ToDto(ticket);
    }

    public void Return(int ticketId)
    {
        Ticket? ticket = _ticketRepository.GetById(ticketId);

        if (ticket is null)
            throw new ArgumentException("Ticket was not found.");

        Session? session =
            _sessionRepository.GetById(ticket.SessionId);

        if (session is null)
            throw new ArgumentException(
                $"Session {ticket.SessionId} for this ticket was not found.");

        TimeSpan timeUntilSession = session.StartTime - DateTime.Now;

        if (timeUntilSession < TimeSpan.FromMinutes(60))
        {
            throw new ArgumentException(
                "A ticket can only be returned at least 60 minutes before the session.");
        }

        _ticketRepository.Delete(ticketId);
    }

    private static TicketDto ToDto(Ticket ticket)
    {
        return new TicketDto
        {
            Id = ticket.Id,
            SessionId = ticket.SessionId,
            Row = ticket.Row,
            Seat = ticket.Seat,
            CustomerName = ticket.CustomerName,
            Price = ticket.Price,
            SoldAt = ticket.SoldAt
        };
    }
}