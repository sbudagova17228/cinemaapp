using CinemaApp.BLL.DTOs;
using CinemaApp.DAL.Models;
using CinemaApp.DAL.Repositories;

namespace CinemaApp.BLL.Services;

public class SessionService
{
    private readonly IRepository<Session> _sessionRepository;
    private readonly IRepository<Movie> _movieRepository;
    private readonly IRepository<Ticket> _ticketRepository;

    internal SessionService(
        IRepository<Session> sessionRepository,
        IRepository<Movie> movieRepository,
        IRepository<Ticket> ticketRepository)
    {
        _sessionRepository = sessionRepository;
        _movieRepository = movieRepository;
        _ticketRepository = ticketRepository;
    }

    public List<SessionDto> GetAll()
    {
        List<SessionDto> result = new();

        foreach (Session session in _sessionRepository.GetAll())
        {
            result.Add(ToDto(session));
        }

        return result.OrderBy(session => session.StartTime).ToList();
    }

    public List<SessionDto> GetTodaySessions()
    {
        List<SessionDto> result = new();

        foreach (Session session in _sessionRepository.GetAll())
        {
            if (session.StartTime.Date == DateTime.Today)
                result.Add(ToDto(session));
        }

        return result
            .OrderBy(session => session.StartTime)
            .ToList();
    }

    public SessionDto? GetById(int id)
    {
        Session? session = _sessionRepository.GetById(id);

        if (session is null)
            return null;

        return ToDto(session);
    }

    public void Add(SessionDto sessionDto)
    {
        Validate(sessionDto);

        Session session = ToModel(sessionDto);
        _sessionRepository.Add(session);
    }

    public void Update(SessionDto sessionDto)
    {
        Session? existingSession =
            _sessionRepository.GetById(sessionDto.Id);

        if (existingSession is null)
            throw new ArgumentException("Session was not found.");

        bool hasTickets = _ticketRepository.GetAll()
            .Any(ticket => ticket.SessionId == sessionDto.Id);

        bool movieChanged = existingSession.MovieId != sessionDto.MovieId;
        bool hallChanged = (int)existingSession.Hall != sessionDto.Hall;

        if (hasTickets && (movieChanged || hallChanged))
        {
            throw new ArgumentException(
                "A session with sold tickets cannot change its movie or hall.");
        }

        Validate(sessionDto, sessionDto.Id);

        Session updatedSession = ToModel(sessionDto);
        _sessionRepository.Update(updatedSession);
    }

    public void Delete(int id)
    {
        Session? session = _sessionRepository.GetById(id);

        if (session is null)
            throw new ArgumentException("Session was not found.");

        bool hasTickets = _ticketRepository.GetAll()
            .Any(ticket => ticket.SessionId == id);

        if (hasTickets)
            throw new ArgumentException(
                "A session with sold tickets cannot be deleted.");

        _sessionRepository.Delete(id);
    }

    private void Validate(SessionDto sessionDto, int? sessionIdToIgnore = null)
    {
        Movie? movie = _movieRepository.GetById(sessionDto.MovieId);

        if (movie is null)
            throw new ArgumentException(
                $"{sessionDto.MovieId} numbered movie was not found.");

        if (!Enum.IsDefined(typeof(Hall), sessionDto.Hall))
            throw new ArgumentException("Hall must be 1, 2, or 3.");

        if (sessionDto.Price <= 0)
            throw new ArgumentException("Price must be greater than zero.");

        if (sessionDto.StartTime <= DateTime.Now)
            throw new ArgumentException(
                "A session cannot be scheduled in the past.");

        DateTime newSessionEnd =
            CalculateEndTime(sessionDto.StartTime, movie);

        foreach (Session existingSession in _sessionRepository.GetAll())
        {
            if (sessionIdToIgnore.HasValue &&
                existingSession.Id == sessionIdToIgnore.Value)
            {
                continue;
            }

            if ((int)existingSession.Hall != sessionDto.Hall)
                continue;

            Movie? existingMovie =
                _movieRepository.GetById(existingSession.MovieId);

            if (existingMovie is null)
                throw new ArgumentException(
                    "A movie for an existing session was not found.");

            DateTime existingSessionEnd = CalculateEndTime(
                existingSession.StartTime,
                existingMovie);

            bool sessionsOverlap =
                sessionDto.StartTime < existingSessionEnd &&
                existingSession.StartTime < newSessionEnd;

            if (sessionsOverlap)
                throw new ArgumentException(
                    $"Hall {sessionDto.Hall} is occupied at that time.");
        }
    }

    private SessionDto ToDto(Session session)
    {
        Movie? movie = _movieRepository.GetById(session.MovieId);

        if (movie is null)
            throw new ArgumentException(
                $"Movie {session.MovieId} for this session was not found.");

        return new SessionDto
        {
            Id = session.Id,
            MovieId = session.MovieId,
            MovieTitle = movie.Title,
            Hall = (int)session.Hall,
            StartTime = session.StartTime,
            EndTime = CalculateEndTime(session.StartTime, movie),
            Price = session.Price,
            SoldCount = _ticketRepository.GetAll()
            .Count(ticket => ticket.SessionId == session.Id)
        };
    }

    private static Session ToModel(SessionDto sessionDto)
    {
        return new Session
        {
            Id = sessionDto.Id,
            MovieId = sessionDto.MovieId,
            Hall = (Hall)sessionDto.Hall,
            StartTime = sessionDto.StartTime,
            Price = sessionDto.Price
        };
    }

    private static DateTime CalculateEndTime(
        DateTime startTime,
        Movie movie)
    {
        return startTime.AddMinutes(movie.DurationMinutes + 15);
    }
}