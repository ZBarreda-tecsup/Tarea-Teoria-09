using Lab04_BarredaZoriel.Models;
using Lab04_BarredaZoriel.UnitOfWork;
using Microsoft.AspNetCore.Mvc;

namespace Lab04_BarredaZoriel.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PagoController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public PagoController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpPost]
    public IActionResult CrearPago([FromBody] Pago pago)
    {
        _unitOfWork.Pagos.Add(pago);
        _unitOfWork.SaveChanges();
        return Ok("Pago creado exitosamente");
    }

    [HttpGet]
    public IActionResult ObtenerPagos()
    {
        var pagos = _unitOfWork.Pagos.GetAll();
        return Ok(pagos);
    }

    [HttpGet("{id}")]
    public IActionResult ObtenerPago(int id)
    {
        var pago = _unitOfWork.Pagos.GetById(id);
        if (pago == null) return NotFound("Pago no encontrado");
        return Ok(pago);
    }

    [HttpPut("{id}")]
    public IActionResult ActualizarPago(int id, [FromBody] Pago pago)
    {
        if (id != pago.Pagoid) return BadRequest("El ID no coincide");

        _unitOfWork.Pagos.Update(pago);
        _unitOfWork.SaveChanges();
        return Ok("Pago actualizado exitosamente");
    }

    [HttpDelete("{id}")]
    public IActionResult EliminarPago(int id)
    {
        _unitOfWork.Pagos.Delete(id);
        _unitOfWork.SaveChanges();
        return Ok("Pago eliminado exitosamente");
    }
}