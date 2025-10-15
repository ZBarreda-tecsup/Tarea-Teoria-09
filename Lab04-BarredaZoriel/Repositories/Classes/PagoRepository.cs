using Lab04_BarredaZoriel.Models;

namespace Lab04_BarredaZoriel.Repositories;


public class PagoRepository : IPagoRepository
{
    private readonly dbContextApi _context;

    public PagoRepository(dbContextApi context)
    {
        _context = context;
    }

    public Pago GetById(int id)
    {
        return _context.Set<Pago>().Find(id);
    }

    public IEnumerable<Pago> GetAll()
    {
        return _context.Set<Pago>().ToList();
    }

    public void Add(Pago pago)
    {
        _context.Set<Pago>().Add(pago);
    }

    public void Update(Pago pago)
    {
        _context.Set<Pago>().Update(pago);
    }

    public void Delete(int id)
    {
        var pago = _context.Set<Pago>().Find(id);
        if (pago != null)
        {
            _context.Set<Pago>().Remove(pago);
        }
    }
}
