using Lab04_BarredaZoriel.Models;
using Lab04_BarredaZoriel.UnitOfWork;
using Microsoft.AspNetCore.Mvc;

namespace Lab04_BarredaZoriel.Controllers;

    [ApiController]
    [Route("api/[controller]")]
    public class CategoriaController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoriaController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpPost]
        public IActionResult CrearCategoria([FromBody] Categoria categoria)
        {
            _unitOfWork.Categorias.Add(categoria);
            _unitOfWork.SaveChanges();
            return Ok("Categoría creada exitosamente");
        }

        [HttpGet]
        public IActionResult ObtenerCategorias()
        {
            var categorias = _unitOfWork.Categorias.GetAll();
            return Ok(categorias);
        }

        [HttpGet("{id}")]
        public IActionResult ObtenerCategoria(int id)
        {
            var categoria = _unitOfWork.Categorias.GetById(id);
            if (categoria == null)
                return NotFound($"No se encontró la categoría con ID {id}");

            return Ok(categoria);
        }

        [HttpPut("{id}")]
        public IActionResult ActualizarCategoria(int id, [FromBody] Categoria categoria)
        {
            var categoriaExistente = _unitOfWork.Categorias.GetById(id);
            if (categoriaExistente == null)
                return NotFound($"No se encontró la categoría con ID {id}");

            categoriaExistente.Nombre = categoria.Nombre;

            _unitOfWork.Categorias.Update(categoriaExistente);
            _unitOfWork.SaveChanges();

            return Ok("Categoría actualizada exitosamente");
        }

        [HttpDelete("{id}")]
        public IActionResult EliminarCategoria(int id)
        {
            var categoria = _unitOfWork.Categorias.GetById(id);
            if (categoria == null)
                return NotFound($"No se encontró la categoría con ID {id}");

            _unitOfWork.Categorias.Delete(id);
            _unitOfWork.SaveChanges();

            return Ok("Categoría eliminada exitosamente");
        }
    }