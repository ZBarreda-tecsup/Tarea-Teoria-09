using Lab04_BarredaZoriel.Models;

namespace Lab04_BarredaZoriel.Repositories;

public interface IDetallesOrdenRepository
{
    Detallesorden GetById(int id);
    IEnumerable<Detallesorden> GetAll();
    void Add(Detallesorden detalle);
    void Update(Detallesorden detalle);
    void Delete(int id);
}