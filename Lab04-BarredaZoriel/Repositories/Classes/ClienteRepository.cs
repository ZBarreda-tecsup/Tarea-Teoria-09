using Lab04_BarredaZoriel.Models;

namespace Lab04_BarredaZoriel.Repositories;

public class ClienteRepository
{
    private readonly dbContextApi _context;

    public ClienteRepository(dbContextApi context)
    {
        _context = context;
    }

    public Cliente GetById(int id)
    {
        return _context.Set<Cliente>().Find(id);
    }
    public IEnumerable<Cliente> GetAll()
    {
        return _context.Set<Cliente>().ToList();
    }
    public void Add(Cliente cliente)
    {
        _context.Set<Cliente>().Add(cliente);
    }
    public void Update(int id, Cliente cliente)
    {
        var clienteExistente = _context.Set<Cliente>().Find(id);
        if (clienteExistente != null)
        {
            clienteExistente.Nombre = cliente.Nombre;
            clienteExistente.Correo = cliente.Correo;
            // ... demás propiedades

            _context.Set<Cliente>().Update(clienteExistente);
        }
    }
    
    public void Delete(int id)
    {
        var cliente = _context.Set<Cliente>().Find(id);
        if (cliente != null)
        {
            _context.Set<Cliente>().Remove(cliente);            
        }

    }
}