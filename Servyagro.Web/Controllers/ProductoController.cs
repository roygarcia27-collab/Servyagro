using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Servyagro.Application.DTOs;
using Servyagro.Domain.Entities;
using Servyagro.Infrastructure.Data;

namespace Servyagro.Web.Controllers
{
    public class ProductoController : Controller
    {
        private readonly ServyagroDbContext _context;
        private readonly IMapper _mapper;

        public ProductoController(ServyagroDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var productos = await _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Proveedor)
                .OrderBy(p => p.Nombre)
                .ToListAsync();

            var productosDto = _mapper.Map<List<ProductoDto>>(productos);

            // Cargar categorías y proveedores para la vista
            var categorias = await _context.Categorias.ToDictionaryAsync(c => c.CategoriaId, c => c.Nombre);
            var proveedores = await _context.Proveedores.ToDictionaryAsync(p => p.ProveedorId, p => p.RazonSocial);

            ViewBag.Categorias = categorias;
            ViewBag.Proveedores = proveedores;

            return View(productosDto);
        }

        public async Task<IActionResult> Create()
        {
            await CargarSelectsAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductoDto productoDto)
        {
            if (!ModelState.IsValid)
            {
                await CargarSelectsAsync();
                return View(productoDto);
            }

            var producto = _mapper.Map<Producto>(productoDto);

            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var producto = await _context.Productos.FindAsync(id);

            if (producto == null)
            {
                return NotFound();
            }

            var productoDto = _mapper.Map<ProductoDto>(producto);

            await CargarSelectsAsync();

            return View(productoDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductoDto productoDto)
        {
            if (id != productoDto.ProductoId)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                await CargarSelectsAsync();
                return View(productoDto);
            }

            var productoExistente = await _context.Productos.FindAsync(id);

            if (productoExistente == null)
            {
                return NotFound();
            }

            productoExistente.Nombre = productoDto.Nombre;
            productoExistente.Descripcion = productoDto.Descripcion;
            productoExistente.PrecioCompra = productoDto.PrecioCompra;
            productoExistente.PrecioVenta = productoDto.PrecioVenta;
            productoExistente.Stock = productoDto.Stock;
            productoExistente.StockMinimo = productoDto.StockMinimo;
            productoExistente.UnidadMedida = productoDto.UnidadMedida;
            productoExistente.Estado = productoDto.Estado;
            productoExistente.CategoriaId = productoDto.CategoriaId;
            productoExistente.ProveedorId = productoDto.ProveedorId;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var producto = await _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Proveedor)
                .FirstOrDefaultAsync(p => p.ProductoId == id);

            if (producto == null)
            {
                return NotFound();
            }

            var productoDto = _mapper.Map<ProductoDto>(producto);

            return View(productoDto);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var producto = await _context.Productos.FindAsync(id);

            if (producto == null)
            {
                return NotFound();
            }

            _context.Productos.Remove(producto);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private async Task CargarSelectsAsync()
        {
            var categorias = await _context.Categorias
                .Where(c => c.Estado)
                .OrderBy(c => c.Nombre)
                .ToListAsync();

            var proveedores = await _context.Proveedores
                .Where(p => p.Estado)
                .OrderBy(p => p.RazonSocial)
                .ToListAsync();

            ViewData["CategoriaId"] = new SelectList(categorias, "CategoriaId", "Nombre");
            ViewData["ProveedorId"] = new SelectList(proveedores, "ProveedorId", "RazonSocial");
        }
    }
}
