using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;


public class InMemorySessionRepository : IRepository<Session>
{
    private static readonly List<Session> sessions = new();

    public List<Session> GetAll() => sessions.ToList();

    public Session? GetById(int Id) => sessions.FirstOrDefault(s => s.Id == Id);
    public void Add(Session s)
    {
        s.Id = sessions.Count() == 0 ? 1 : sessions.Max(m => m.Id) + 1;
        sessions.Add(s);
    }

    public void Delete(int Id)
    {
        sessions.RemoveAll(m => m.Id == Id);
    }

    public void Update(Session s)
    {
        int index = sessions.FindIndex(session => session.Id == s.Id);
        if (index >= 0)
            sessions[index] = s;

    }

}