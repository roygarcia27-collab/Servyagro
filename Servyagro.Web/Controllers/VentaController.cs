using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Servyagro.Domain.Entities;
using Servyagro.Infrastructure.Data;
using Servyagro.Web.ViewModels;

namespace Servyagro.Web.Controllers
{
    public class VentaController : Controller
    {
        private readonly ServyagroDbContext _context;

        public VentaController(ServyagroDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var ventas = await _context.Ventas
                .Include(v => v.Cliente)
                .OrderByDescending(v => v.FechaVenta)
                .ToListAsync();

            return View(ventas);
        }

        public async Task<IActionResult> Details(int id)
        {
            var venta = await _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Detalles)
                    .ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(v => v.VentaId == id);

            if (venta == null)
            {
                return NotFound();
            }

            return View(venta);
        }

        public async Task<IActionResult> Create()
        {
            var clientesActivos = await _context.Clientes
                .Where(c => c.Estado)
                .OrderBy(c => c.Apellidos)
                .ThenBy(c => c.Nombres)
                .ToListAsync();

            var productosActivos = await _context.Productos
                .Where(p => p.Estado && p.Stock > 0)
                .OrderBy(p => p.Nombre)
                .Select(p => new
                {
                    p.ProductoId,
                    p.Nombre,
                    p.PrecioVenta,
                    p.Stock,
                    p.UnidadMedida
                })
                .ToListAsync();

            ViewData["ClienteId"] = new SelectList(clientesActivos, "ClienteId", "Apellidos");
            ViewData["Productos"] = productosActivos;

            var viewModel = new VentaCreateViewModel();
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VentaCreateViewModel ventaViewModel)
        {
            // Validar cliente
            var cliente = await _context.Clientes.FindAsync(ventaViewModel.ClienteId);
            if (cliente == null)
            {
                ModelState.AddModelError("ClienteId", "El cliente no existe");
            }

            // Validar que haya detalles
            if (ventaViewModel.Detalles == null || ventaViewModel.Detalles.Count == 0)
            {
                ModelState.AddModelError("", "Debe agregar al menos un producto a la venta");
            }

            if (!ModelState.IsValid)
            {
                // Recargar datos para la vista
                var clientesActivos = await _context.Clientes
                    .Where(c => c.Estado)
                    .OrderBy(c => c.Apellidos)
                    .ThenBy(c => c.Nombres)
                    .ToListAsync();

                var productosActivos = await _context.Productos
                    .Where(p => p.Estado && p.Stock > 0)
                    .OrderBy(p => p.Nombre)
                    .Select(p => new
                    {
                        p.ProductoId,
                        p.Nombre,
                        p.PrecioVenta,
                        p.Stock,
                        p.UnidadMedida
                    })
                    .ToListAsync();

                ViewData["ClienteId"] = new SelectList(clientesActivos, "ClienteId", "Apellidos", ventaViewModel.ClienteId);
                ViewData["Productos"] = productosActivos;

                return View(ventaViewModel);
            }

            // Validar y calcular totales
            decimal totalVenta = 0;
            var detallesValidos = new List<DetalleVenta>();

            foreach (var detalle in ventaViewModel.Detalles)
            {
                var producto = await _context.Productos.FindAsync(detalle.ProductoId);

                if (producto == null)
                {
                    ModelState.AddModelError("", $"El producto con ID {detalle.ProductoId} no existe");
                    continue;
                }

                if (producto.Stock < detalle.Cantidad)
                {
                    ModelState.AddModelError("", $"Stock insuficiente para {producto.Nombre}. Disponible: {producto.Stock}");
                    continue;
                }

                var detalleVenta = new DetalleVenta
                {
                    ProductoId = detalle.ProductoId,
                    Cantidad = detalle.Cantidad,
                    PrecioUnitario = detalle.PrecioUnitario,
                    Subtotal = detalle.Cantidad * detalle.PrecioUnitario
                };

                detallesValidos.Add(detalleVenta);
                totalVenta += detalleVenta.Subtotal;
            }

            if (!ModelState.IsValid)
            {
                // Recargar datos para la vista
                var clientesActivos = await _context.Clientes
                    .Where(c => c.Estado)
                    .OrderBy(c => c.Apellidos)
                    .ThenBy(c => c.Nombres)
                    .ToListAsync();

                var productosActivos = await _context.Productos
                    .Where(p => p.Estado && p.Stock > 0)
                    .OrderBy(p => p.Nombre)
                    .Select(p => new
                    {
                        p.ProductoId,
                        p.Nombre,
                        p.PrecioVenta,
                        p.Stock,
                        p.UnidadMedida
                    })
                    .ToListAsync();

                ViewData["ClienteId"] = new SelectList(clientesActivos, "ClienteId", "Apellidos", ventaViewModel.ClienteId);
                ViewData["Productos"] = productosActivos;

                return View(ventaViewModel);
            }

            // Usar transacción para garantizar consistencia
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // Crear venta
                    var venta = new Venta
                    {
                        ClienteId = ventaViewModel.ClienteId,
                        FechaVenta = ventaViewModel.FechaVenta,
                        Total = totalVenta,
                        Estado = "Registrada"
                    };

                    _context.Ventas.Add(venta);
                    await _context.SaveChangesAsync();

                    // Agregar detalles y descontar stock
                    foreach (var detalle in detallesValidos)
                    {
                        detalle.VentaId = venta.VentaId;
                        _context.DetalleVentas.Add(detalle);

                        var producto = await _context.Productos.FindAsync(detalle.ProductoId);
                        if (producto != null)
                        {
                            producto.Stock -= detalle.Cantidad;
                            _context.Productos.Update(producto);
                        }
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    ModelState.AddModelError("", $"Error al registrar la venta: {ex.Message}");

                    // Recargar datos para la vista
                    var clientesActivos = await _context.Clientes
                        .Where(c => c.Estado)
                        .OrderBy(c => c.Apellidos)
                        .ThenBy(c => c.Nombres)
                        .ToListAsync();

                    var productosActivos = await _context.Productos
                        .Where(p => p.Estado && p.Stock > 0)
                        .OrderBy(p => p.Nombre)
                        .Select(p => new
                        {
                            p.ProductoId,
                            p.Nombre,
                            p.PrecioVenta,
                            p.Stock,
                            p.UnidadMedida
                        })
                        .ToListAsync();

                    ViewData["ClienteId"] = new SelectList(clientesActivos, "ClienteId", "Apellidos", ventaViewModel.ClienteId);
                    ViewData["Productos"] = productosActivos;

                    return View(ventaViewModel);
                }
            }
        }
    }
}
