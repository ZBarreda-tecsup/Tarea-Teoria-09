using Lab04_BarredaZoriel.Models;
using Lab04_BarredaZoriel.Repositories;

namespace Lab04_BarredaZoriel.UnitOfWork;

public class UnitOfWork : IUnitOfWork, IDisposable
{
    private readonly dbContextApi _context;

    public IClienteRepository Clientes { get; }
    public ICategoriaRepository Categorias { get; }
    public IOrdenRepository Ordenes { get; }
    public IProductoRepository Productos { get; }
    public IPagoRepository Pagos { get; }
    public IDetallesOrdenRepository DetallesOrdenes { get; }

    public UnitOfWork(
        dbContextApi context, 
        IClienteRepository clienteRepository, 
        ICategoriaRepository categoriaRepository,
        IOrdenRepository ordenRepository,
        IProductoRepository productoRepository,
        IPagoRepository pagoRepository,
        IDetallesOrdenRepository  detallesOrdenRepository
            )
    {
        _context = context;
        Clientes = clienteRepository;
        Categorias = categoriaRepository;
        Ordenes = ordenRepository;
        Productos = productoRepository;
        Pagos = pagoRepository;
        DetallesOrdenes = detallesOrdenRepository;
    }

    public int SaveChanges()
    {
        return _context.SaveChanges();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}