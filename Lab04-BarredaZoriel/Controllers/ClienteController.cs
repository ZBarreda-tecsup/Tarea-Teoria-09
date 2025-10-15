using Lab04_BarredaZoriel.Models;
using Lab04_BarredaZoriel.UnitOfWork;
using Microsoft.AspNetCore.Mvc;

namespace Lab04_BarredaZoriel.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClienteController : Controller
{
    private readonly IUnitOfWork _unitOfWork;

    public ClienteController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpPost]
    public IActionResult CrearCliente(Cliente cliente)
    {
        _unitOfWork.Clientes.Add(cliente);
        _unitOfWork.SaveChanges();
        return Ok("Cliente creado exitosamente");
    }

    [HttpGet]
    public IActionResult ObetenerClientes()
    {
        var clientes = _unitOfWork.Clientes.GetAll();
        return View(clientes);
    }

    [HttpGet("{id}")]
    public IActionResult ObtenerCliente(int id)
    {
        var cliente = _unitOfWork.Clientes.GetById(id);
        return View(cliente);
    }

    [HttpPut("{id}")]
    public IActionResult ActualizarCliente(int id, [FromBody] Cliente cliente)
    {
        _unitOfWork.Clientes.Update(id, cliente);
        _unitOfWork.SaveChanges();
        return Ok("Cliente actualizado exitosamente");
    }

    [HttpDelete("{id}")]
    public IActionResult EliminarCliente(int id)
    {
        _unitOfWork.Clientes.Delete(id);
        _unitOfWork.SaveChanges();
        return Ok("Cliente eliminado exitosamente");
    }

}