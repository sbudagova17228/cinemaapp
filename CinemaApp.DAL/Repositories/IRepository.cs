using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories;


public interface IRepository<T>
{
    List<T> GetAll();
    T? GetById(int Id);
    void Add(T item);
    void Delete(int Id);
    void Update(T item);

}