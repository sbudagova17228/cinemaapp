using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;

public class InMemoryTicketRepository : IRepository<Ticket>
{
    private static readonly List<Ticket> tickets = new();

    public List<Ticket> GetAll() => tickets.ToList();

    public Ticket? GetById(int Id) => tickets.FirstOrDefault(m => m.Id == Id);

    public void Add(Ticket t)
    {
        t.Id = tickets.Count() == 0 ? 1 : tickets.Max(t => t.Id) + 1;
        tickets.Add(t);
    }

    public void Delete(int Id)
    {
        tickets.RemoveAll(t => t.Id == Id);
    }

    public void Update(Ticket t)
    {
        int index = tickets.FindIndex(ticket => ticket.Id == t.Id);
        if (index >= 0)
            tickets[index] = t;

    }

}