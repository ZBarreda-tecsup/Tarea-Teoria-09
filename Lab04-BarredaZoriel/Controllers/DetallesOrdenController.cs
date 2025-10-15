using Lab04_BarredaZoriel.Models;
using Lab04_BarredaZoriel.UnitOfWork;
using Microsoft.AspNetCore.Mvc;

namespace Lab04_BarredaZoriel.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DetallesOrdenController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public DetallesOrdenController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpPost]
    public IActionResult CrearDetalle([FromBody] Detallesorden detalle)
    {
        _unitOfWork.DetallesOrdenes.Add(detalle);
        _unitOfWork.SaveChanges();
        return Ok("Detalle de orden creado exitosamente");
    }

    [HttpGet]
    public IActionResult ObtenerDetalles()
    {
        var detalles = _unitOfWork.DetallesOrdenes.GetAll();
        return Ok(detalles);
    }

    [HttpGet("{id}")]
    public IActionResult ObtenerDetalle(int id)
    {
        var detalle = _unitOfWork.DetallesOrdenes.GetById(id);
        if (detalle == null) return NotFound("Detalle no encontrado");
        return Ok(detalle);
    }

    [HttpPut("{id}")]
    public IActionResult ActualizarDetalle(int id, [FromBody] Detallesorden detalle)
    {
        if (id != detalle.Detalleid) return BadRequest("El ID no coincide");

        _unitOfWork.DetallesOrdenes.Update(detalle);
        _unitOfWork.SaveChanges();
        return Ok("Detalle actualizado exitosamente");
    }

    [HttpDelete("{id}")]
    public IActionResult EliminarDetalle(int id)
    {
        _unitOfWork.DetallesOrdenes.Delete(id);
        _unitOfWork.SaveChanges();
        return Ok("Detalle eliminado exitosamente");
    }
}