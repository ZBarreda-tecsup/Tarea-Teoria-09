using Lab04_BarredaZoriel.Models;

namespace Lab04_BarredaZoriel.Repositories;

public interface IOrdenRepository
{
    Ordene GetById(int id);
    IEnumerable<Ordene> GetAll();
    void Add(Ordene orden);
    void Update(Ordene orden);
    void Delete(int id);
}