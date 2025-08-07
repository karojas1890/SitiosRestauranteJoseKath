using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using System.Net.Http;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using WebApplication1.Models;
using WebApplication1.Models.ViewModels;
using WebApplication1.Service;

namespace WebApplication1.Controllers
{
    public class PagosController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApplicationDbContext _context;
        private readonly EmailService _emailService;
        public PagosController(EmailService emailService,IHttpClientFactory httpClientFactory, ApplicationDbContext context)
        {
            _context = context; 
            _httpClientFactory = httpClientFactory;
            _emailService = emailService;
        }
        public IActionResult Index()
        {
            return View();
        }
        
        public async Task<IActionResult> TraerTarjetas()
        {
            var idUsuarioClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name);
            if (idUsuarioClaim == null || !int.TryParse(idUsuarioClaim.Value, out int idUsuario))
            {
                TempData["ErrorMessage"] = "Usuario no autenticado.";
                return RedirectToAction("Login", "Auth");
            }

            // Obtener tarjetas del usuario
            var tarjetas = await _context.Tarjeta
                .Where(t => t.IdCliente == idUsuario)
                .ToListAsync();

            var ultimaCuenta = await _context.Cuenta
                 .Include(c => c.IdOrdenNavigation) 
                 .Where(c => c.IdOrdenNavigation.IdUsuario == idUsuario && c.Estado == 2)
                .OrderByDescending(c => c.FechaCreacion)
                 .FirstOrDefaultAsync();


         
            

            var viewModel = new PagoViewModel
            {
                Tarjetas = tarjetas,
                TotalAPagar = ultimaCuenta?.Total
            };

            return View("~/Views/pages/Pagos.cshtml", viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> GestionPagos(TarjetaApi tarjetas)
        {
            var idUsuarioClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name);
            if (idUsuarioClaim == null || !int.TryParse(idUsuarioClaim.Value, out int idUsuario))
            {
                TempData["ErrorMessage"] = "Usuario no autenticado.";
                return RedirectToAction("TraerTarjetas");
            }

            var cuenta = await _context.Cuenta
                .Include(c => c.IdOrdenNavigation)
                .Where(c => c.IdOrdenNavigation.IdUsuario == idUsuario && c.Estado == 2)
                .OrderByDescending(c => c.FechaCreacion)
                .FirstOrDefaultAsync();

            if (cuenta == null)
            {
                TempData["ErrorMessage"] = "No hay cuenta pendiente de pago para este usuario.";
                return RedirectToAction("TraerTarjetas");
            }

            var orden = cuenta.IdOrdenNavigation;

            var tarjetaApi = new TarjetaApi
            {
                NumeroTarjeta = tarjetas.NumeroTarjeta,
                IdCliente = idUsuario,
                MesVencimiento = tarjetas.MesVencimiento,
                AnioVencimiento = tarjetas.AnioVencimiento,
                CodigoSeguridad = tarjetas.CodigoSeguridad,
                Monto = tarjetas.Monto
            };

            var client = _httpClientFactory.CreateClient();
            var json = JsonSerializer.Serialize(tarjetaApi);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("https://tiusr24pl.cuc-carrera-ti.ac.cr/APITransaccional/validar_tarjeta.php", content);

            if (response.IsSuccessStatusCode)
            {
                var ultimaVisita = await _context.Visita
                    .Where(v => v.IdVisita == orden.IdVisita)
                    .OrderByDescending(v => v.FechaHoraIngreso)
                    .FirstOrDefaultAsync();

                if (ultimaVisita != null)
                {
                    ultimaVisita.Estado = 7;
                }

                cuenta.Estado = 1; // Cuenta pagada

                if (orden != null)
                {
                    orden.EstadoOrden = 6; // Orden cerrada
                }

                await _context.SaveChangesAsync();

                // ➕ Envío de factura por correo electrónico
                var usuario = await _context.Usuario.FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);
                if (usuario != null && !string.IsNullOrEmpty(usuario.Email))
                {
                    var detalles = await _context.DetalleOrden
                        .Include(d => d.IdProductoNavigation)
                        .Where(d => d.IdOrden == orden.IdOrden)
                        .ToListAsync();

                    string cuerpoFactura = $@"
                <div style='font-family: Arial, sans-serif; padding: 20px;'>
                    <h2 style='color: #007bff;'>Factura Electrónica - JOKAVE</h2>
                    <p>Gracias por tu compra, <strong>{usuario.Nombre}</strong>.</p>
                    <p><strong>Fecha de pago:</strong> {DateTime.Now:dd/MM/yyyy HH:mm}</p>
                    <p><strong>Monto pagado:</strong> ₡{cuenta.Total:N2}</p>
                    <h3>Detalle de productos:Sin IVA</h3>
                    <ul>";

                    foreach (var item in detalles)
                    {
                        cuerpoFactura += $"<li>{item.IdProductoNavigation.Nombre} - {item.CantidadProducto} x ₡{item.ValorIndividual:N2}</li>";
                    }

                    cuerpoFactura += @"
                    </ul>
                    <p style='margin-top:20px;'>Esperamos verte pronto 😊</p>
                </div>";

                    _emailService.SendFactura(usuario.Email, "Factura electrónica - JOKAVE", cuerpoFactura);
                }

                TempData["SuccessMessage"] = "Pago realizado exitosamente.";
                return RedirectToAction("TraerTarjetas");
            }
            else
            {
                TempData["ErrorMessage"] = "Error al procesar el pago.";
                return RedirectToAction("TraerTarjetas");
            }
        }



    }
}
