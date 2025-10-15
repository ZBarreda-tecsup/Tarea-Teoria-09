using Lab04_BarredaZoriel.Models;

namespace Lab04_BarredaZoriel.Repositories;

public interface IPagoRepository
{
    Pago GetById(int id);
    IEnumerable<Pago> GetAll();
    void Add(Pago pago);
    void Update(Pago pago);
    void Delete(int id);
}