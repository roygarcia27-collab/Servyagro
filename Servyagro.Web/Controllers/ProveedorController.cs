using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Servyagro.Application.DTOs;
using Servyagro.Domain.Entities;
using Servyagro.Infrastructure.Data;

namespace Servyagro.Web.Controllers
{
    public class ProveedorController : Controller
    {
        private readonly ServyagroDbContext _context;
        private readonly IMapper _mapper;

        public ProveedorController(ServyagroDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var proveedores = await _context.Proveedores
                .OrderBy(p => p.RazonSocial)
                .ToListAsync();

            var proveedoresDto = _mapper.Map<List<ProveedorDto>>(proveedores);

            return View(proveedoresDto);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProveedorDto proveedorDto)
        {
            if (!ModelState.IsValid)
            {
                return View(proveedorDto);
            }

            var proveedor = _mapper.Map<Proveedor>(proveedorDto);

            _context.Proveedores.Add(proveedor);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var proveedor = await _context.Proveedores.FindAsync(id);

            if (proveedor == null)
            {
                return NotFound();
            }

            var proveedorDto = _mapper.Map<ProveedorDto>(proveedor);

            return View(proveedorDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProveedorDto proveedorDto)
        {
            if (id != proveedorDto.ProveedorId)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(proveedorDto);
            }

            var proveedorExistente = await _context.Proveedores.FindAsync(id);

            if (proveedorExistente == null)
            {
                return NotFound();
            }

            proveedorExistente.RazonSocial = proveedorDto.RazonSocial;
            proveedorExistente.Ruc = proveedorDto.Ruc;
            proveedorExistente.Telefono = proveedorDto.Telefono;
            proveedorExistente.Direccion = proveedorDto.Direccion;
            proveedorExistente.Estado = proveedorDto.Estado;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var proveedor = await _context.Proveedores.FindAsync(id);

            if (proveedor == null)
            {
                return NotFound();
            }

            var proveedorDto = _mapper.Map<ProveedorDto>(proveedor);

            return View(proveedorDto);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var proveedor = await _context.Proveedores.FindAsync(id);

            if (proveedor == null)
            {
                return NotFound();
            }

            _context.Proveedores.Remove(proveedor);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
