using Lab04_BarredaZoriel.Models;

namespace Lab04_BarredaZoriel.Repositories;

public class OrdenRepository : IOrdenRepository
{
    private readonly dbContextApi _context;

    public OrdenRepository(dbContextApi context)
    {
        _context = context;
    }

    public Ordene GetById(int id)
    {
        return _context.Set<Ordene>().Find(id);
    }

    public IEnumerable<Ordene> GetAll()
    {
        return _context.Set<Ordene>().ToList();
    }

    public void Add(Ordene orden)
    {
        _context.Set<Ordene>().Add(orden);
    }

    public void Update(Ordene orden)
    {
        _context.Set<Ordene>().Update(orden);
    }

    public void Delete(int id)
    {
        var orden = _context.Set<Ordene>().Find(id);
        if (orden != null)
        {
            _context.Set<Ordene>().Remove(orden);
        }
    }
}