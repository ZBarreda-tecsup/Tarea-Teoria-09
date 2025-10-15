using Lab04_BarredaZoriel.Models;
using Lab04_BarredaZoriel.UnitOfWork;
using Microsoft.AspNetCore.Mvc;

namespace Lab04_BarredaZoriel.Controllers;

[ApiController]
    [Route("api/[controller]")]
    public class ProductoController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductoController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpPost]
        public IActionResult CrearProducto([FromBody] Producto producto)
        {
            _unitOfWork.Productos.Add(producto);
            _unitOfWork.SaveChanges();
            return Ok("Producto creado exitosamente");
        }

        [HttpGet]
        public IActionResult ObtenerProductos()
        {
            var productos = _unitOfWork.Productos.GetAll();
            return Ok(productos);
        }

        [HttpGet("{id}")]
        public IActionResult ObtenerProducto(int id)
        {
            var producto = _unitOfWork.Productos.GetById(id);
            if (producto == null)
                return NotFound($"No se encontró el producto con ID {id}");

            return Ok(producto);
        }

        [HttpPut("{id}")]
        public IActionResult ActualizarProducto(int id, [FromBody] Producto producto)
        {
            var productoExistente = _unitOfWork.Productos.GetById(id);
            if (productoExistente == null)
                return NotFound($"No se encontró el producto con ID {id}");

            // 🔹 Actualizar propiedades
            productoExistente.Nombre = producto.Nombre;
            productoExistente.Descripcion = producto.Descripcion;
            productoExistente.Precio = producto.Precio;
            productoExistente.Stock = producto.Stock;
            productoExistente.Categoriaid = producto.Categoriaid;

            _unitOfWork.Productos.Update(productoExistente);
            _unitOfWork.SaveChanges();

            return Ok("Producto actualizado exitosamente");
        }

        [HttpDelete("{id}")]
        public IActionResult EliminarProducto(int id)
        {
            var producto = _unitOfWork.Productos.GetById(id);
            if (producto == null)
                return NotFound($"No se encontró el producto con ID {id}");

            _unitOfWork.Productos.Delete(id);
            _unitOfWork.SaveChanges();

            return Ok("Producto eliminado exitosamente");
        }
    }