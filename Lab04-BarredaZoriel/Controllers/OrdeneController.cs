using Lab04_BarredaZoriel.Models;
using Lab04_BarredaZoriel.UnitOfWork;
using Microsoft.AspNetCore.Mvc;

namespace Lab04_BarredaZoriel.Controllers;

    [ApiController]
    [Route("api/[controller]")]
    public class OrdenController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrdenController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpPost]
        public IActionResult CrearOrden([FromBody] Ordene orden)
        {
            _unitOfWork.Ordenes.Add(orden);
            _unitOfWork.SaveChanges();
            return Ok("Orden creada exitosamente");
        }

        [HttpGet]
        public IActionResult ObtenerOrdenes()
        {
            var ordenes = _unitOfWork.Ordenes.GetAll();
            return Ok(ordenes);
        }

        [HttpGet("{id}")]
        public IActionResult ObtenerOrden(int id)
        {
            var orden = _unitOfWork.Ordenes.GetById(id);
            if (orden == null)
                return NotFound($"No se encontró la orden con ID {id}");

            return Ok(orden);
        }

        [HttpPut("{id}")]
        public IActionResult ActualizarOrden(int id, [FromBody] Ordene orden)
        {
            var ordenExistente = _unitOfWork.Ordenes.GetById(id);
            if (ordenExistente == null)
                return NotFound($"No se encontró la orden con ID {id}");

            // 🔹 Actualizar propiedades
            ordenExistente.Clienteid = orden.Clienteid;
            ordenExistente.Fechaorden = orden.Fechaorden;
            ordenExistente.Total = orden.Total;

            _unitOfWork.Ordenes.Update(ordenExistente);
            _unitOfWork.SaveChanges();

            return Ok("Orden actualizada exitosamente");
        }

        [HttpDelete("{id}")]
        public IActionResult EliminarOrden(int id)
        {
            var orden = _unitOfWork.Ordenes.GetById(id);
            if (orden == null)
                return NotFound($"No se encontró la orden con ID {id}");

            _unitOfWork.Ordenes.Delete(id);
            _unitOfWork.SaveChanges();

            return Ok("Orden eliminada exitosamente");
        }
    }