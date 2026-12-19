using System.Globalization;
using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public class FileSessionRepository : TextFileRepository<Session>
{
    public FileSessionRepository() : base("sessions.txt")
    {
    }

    protected override int GetId(Session session) => session.Id;

    protected override void SetId(Session session, int id)
    {
        session.Id = id;
    }

    protected override string Serialize(Session session)
    {
        return string.Join("|",
            session.Id.ToString(CultureInfo.InvariantCulture),
            session.MovieId.ToString(CultureInfo.InvariantCulture),
            ((int)session.Hall).ToString(CultureInfo.InvariantCulture),
            session.StartTime.ToString(
                "yyyy-MM-dd HH:mm",
                CultureInfo.InvariantCulture),
            session.Price.ToString(
                "0.00",
                CultureInfo.InvariantCulture));
    }

    protected override Session Deserialize(string line)
    {
        string[] fields = line.Split('|');

        if (fields.Length != 5)
            throw new FormatException("Invalid session record in sessions.txt.");

        int id = int.Parse(fields[0], CultureInfo.InvariantCulture);
        int movieId = int.Parse(fields[1], CultureInfo.InvariantCulture);
        int hallNumber = int.Parse(fields[2], CultureInfo.InvariantCulture);

        DateTime startTime = DateTime.ParseExact(
            fields[3],
            "yyyy-MM-dd HH:mm",
            CultureInfo.InvariantCulture);

        decimal price = decimal.Parse(
            fields[4],
            CultureInfo.InvariantCulture);

        if (!Enum.IsDefined(typeof(Hall), hallNumber))
            throw new FormatException("Invalid hall number in sessions.txt.");

        return new Session
        {
            Id = id,
            MovieId = movieId,
            Hall = (Hall)hallNumber,
            StartTime = startTime,
            Price = price
        };
    }
}