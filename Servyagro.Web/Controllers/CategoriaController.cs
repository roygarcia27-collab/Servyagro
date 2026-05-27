using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Servyagro.Application.DTOs;
using Servyagro.Domain.Entities;
using Servyagro.Infrastructure.Data;

namespace Servyagro.Web.Controllers
{
    public class CategoriaController : Controller
    {
        private readonly ServyagroDbContext _context;
        private readonly IMapper _mapper;

        public CategoriaController(ServyagroDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var categorias = await _context.Categorias
                .OrderBy(c => c.Nombre)
                .ToListAsync();

            var categoriasDto = _mapper.Map<List<CategoriaDto>>(categorias);

            return View(categoriasDto);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoriaDto categoriaDto)
        {
            if (!ModelState.IsValid)
            {
                return View(categoriaDto);
            }

            var categoria = _mapper.Map<Categoria>(categoriaDto);

            _context.Categorias.Add(categoria);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var categoria = await _context.Categorias.FindAsync(id);

            if (categoria == null)
            {
                return NotFound();
            }

            var categoriaDto = _mapper.Map<CategoriaDto>(categoria);

            return View(categoriaDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CategoriaDto categoriaDto)
        {
            if (id != categoriaDto.CategoriaId)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(categoriaDto);
            }

            var categoriaExistente = await _context.Categorias.FindAsync(id);

            if (categoriaExistente == null)
            {
                return NotFound();
            }

            categoriaExistente.Nombre = categoriaDto.Nombre;
            categoriaExistente.Descripcion = categoriaDto.Descripcion;
            categoriaExistente.Estado = categoriaDto.Estado;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Delete(int id)
        {
            var categoria = await _context.Categorias.FindAsync(id);

            if (categoria == null)
            {
                return NotFound();
            }

            var categoriaDto = _mapper.Map<CategoriaDto>(categoria);

            return View(categoriaDto);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var categoria = await _context.Categorias.FindAsync(id);

            if (categoria == null)
            {
                return NotFound();
            }

            _context.Categorias.Remove(categoria);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}