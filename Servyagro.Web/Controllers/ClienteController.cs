using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Servyagro.Application.DTOs;
using Servyagro.Domain.Entities;
using Servyagro.Infrastructure.Data;

namespace Servyagro.Web.Controllers
{
    public class ClienteController : Controller
    {
        private readonly ServyagroDbContext _context;
        private readonly IMapper _mapper;

        public ClienteController(ServyagroDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var clientes = await _context.Clientes
                .OrderBy(c => c.Apellidos)
                .ThenBy(c => c.Nombres)
                .ToListAsync();

            var clientesDto = _mapper.Map<List<ClienteDto>>(clientes);

            return View(clientesDto);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClienteDto clienteDto)
        {
            if (!ModelState.IsValid)
            {
                return View(clienteDto);
            }

            var cliente = _mapper.Map<Cliente>(clienteDto);

            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);

            if (cliente == null)
            {
                return NotFound();
            }

            var clienteDto = _mapper.Map<ClienteDto>(cliente);

            return View(clienteDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ClienteDto clienteDto)
        {
            if (id != clienteDto.ClienteId)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(clienteDto);
            }

            var clienteExistente = await _context.Clientes.FindAsync(id);

            if (clienteExistente == null)
            {
                return NotFound();
            }

            clienteExistente.Nombres = clienteDto.Nombres;
            clienteExistente.Apellidos = clienteDto.Apellidos;
            clienteExistente.Documento = clienteDto.Documento;
            clienteExistente.Telefono = clienteDto.Telefono;
            clienteExistente.Direccion = clienteDto.Direccion;
            clienteExistente.Estado = clienteDto.Estado;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);

            if (cliente == null)
            {
                return NotFound();
            }

            var clienteDto = _mapper.Map<ClienteDto>(cliente);

            return View(clienteDto);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);

            if (cliente == null)
            {
                return NotFound();
            }

            _context.Clientes.Remove(cliente);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
