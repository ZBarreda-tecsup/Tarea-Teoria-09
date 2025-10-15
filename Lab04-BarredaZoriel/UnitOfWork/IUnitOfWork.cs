using Lab04_BarredaZoriel.Repositories;

namespace Lab04_BarredaZoriel.UnitOfWork;

public interface IUnitOfWork
{
    IClienteRepository Clientes { get; }
    ICategoriaRepository Categorias { get; }
    IOrdenRepository Ordenes { get; }
    IProductoRepository Productos { get; }
    IPagoRepository Pagos { get; }
    IDetallesOrdenRepository DetallesOrdenes { get; }
    int SaveChanges();
}