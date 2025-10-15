using Lab04_BarredaZoriel.Models;

namespace Lab04_BarredaZoriel.Repositories;

public interface ICategoriaRepository
{
    Categoria GetById(int id);
    IEnumerable<Categoria> GetAll();
    void Add(Categoria categoria);
    void Update(Categoria categoria);
    void Delete(int id);
}