using System.Globalization;
using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public class FileTicketRepository : TextFileRepository<Ticket>
{
    public FileTicketRepository() : base("tickets.txt")
    {
    }

    protected override int GetId(Ticket ticket) => ticket.Id;

    protected override void SetId(Ticket ticket, int id)
    {
        ticket.Id = id;
    }

    protected override string Serialize(Ticket ticket)
    {
        return string.Join("|",
            ticket.Id.ToString(CultureInfo.InvariantCulture),
            ticket.SessionId.ToString(CultureInfo.InvariantCulture),
            ticket.Row.ToString(CultureInfo.InvariantCulture),
            ticket.Seat.ToString(CultureInfo.InvariantCulture),
            ticket.CustomerName,
            ticket.Price.ToString("0.00", CultureInfo.InvariantCulture),
            ticket.SoldAt.ToString(
                "yyyy-MM-dd HH:mm",
                CultureInfo.InvariantCulture));
    }

    protected override Ticket Deserialize(string line)
    {
        string[] fields = line.Split('|');

        if (fields.Length != 7)
            throw new FormatException("Invalid ticket record in tickets.txt.");

        return new Ticket
        {
            Id = int.Parse(fields[0], CultureInfo.InvariantCulture),
            SessionId = int.Parse(fields[1], CultureInfo.InvariantCulture),
            Row = int.Parse(fields[2], CultureInfo.InvariantCulture),
            Seat = int.Parse(fields[3], CultureInfo.InvariantCulture),
            CustomerName = fields[4],
            Price = decimal.Parse(fields[5], CultureInfo.InvariantCulture),
            SoldAt = DateTime.ParseExact(
                fields[6],
                "yyyy-MM-dd HH:mm",
                CultureInfo.InvariantCulture)
        };
    }
}