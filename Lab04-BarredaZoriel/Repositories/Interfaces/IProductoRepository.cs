using Lab04_BarredaZoriel.Models;

namespace Lab04_BarredaZoriel.Repositories;

public interface IProductoRepository
{
    Producto GetById(int id);
    IEnumerable<Producto> GetAll();
    void Add(Producto producto);
    void Update(Producto producto);
    void Delete(int id);
}