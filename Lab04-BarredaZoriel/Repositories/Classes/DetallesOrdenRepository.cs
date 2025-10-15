using Lab04_BarredaZoriel.Models;

namespace Lab04_BarredaZoriel.Repositories;

public class DetallesOrdenRepository : IDetallesOrdenRepository
{
    private readonly dbContextApi _context;

    public DetallesOrdenRepository(dbContextApi context)
    {
        _context = context;
    }

    public Detallesorden GetById(int id)
    {
        return _context.Set<Detallesorden>().Find(id);
    }

    public IEnumerable<Detallesorden> GetAll()
    {
        return _context.Set<Detallesorden>().ToList();
    }

    public void Add(Detallesorden detalle)
    {
        _context.Set<Detallesorden>().Add(detalle);
    }

    public void Update(Detallesorden detalle)
    {
        _context.Set<Detallesorden>().Update(detalle);
    }

    public void Delete(int id)
    {
        var detalle = _context.Set<Detallesorden>().Find(id);
        if (detalle != null)
        {
            _context.Set<Detallesorden>().Remove(detalle);
        }
    }
}