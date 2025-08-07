using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;
using System.Linq;
using Microsoft.AspNetCore.Authorization;


namespace WebApplication1.Controllers
{
    public class LinksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LinksController (ApplicationDbContext context)
        {

        _context = context; 
        
        }    
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult RecuperarContrasena()
        {
            return View("~/Views/pages/RecuperarContrasena.cshtml");
        }
        public IActionResult Restablecer()
        {
            return View("~/Views/pages/Restablecer.cshtml");
        }
        public IActionResult Alertas()
        {
            return View("~/Views/pages/Alertas.cshtml");
        }

        public IActionResult LoginCliente()
        {
            return View("~/Views/pages/LoginCliente.cshtml");
        }
        [Authorize(Roles = "1")]
        public IActionResult ImagenMenu()
        {
            return View("~/Views/pages/ImagenMenu.cshtml");
        }
       
        public IActionResult CrearCuentaCliente()
        {
            return View("~/Views/pages/CrearCuentaCliente.cshtml");
        }
        public IActionResult LoginGerente() 
        
        {
            return View("~/Views/pages/LoginGerente.cshtml");
        }
        public IActionResult GestionPersonal() 
        {
            return View("~/Views/pages/GestionPersonal.cshtml");
               
        }
        public IActionResult Clientes()
        {
            return View("~/Views/pages/Clientes.cshtml");
        }
        [Authorize(Roles = "4")]
        public IActionResult InicioOperaciones()
        {
            return View("~/Views/pages/InicioOperecion.cshtml");
        }
        [Authorize(Roles = "4")]
        public IActionResult Inventario()
        {
            return View("~/Views/pages/Inventario.cshtml");
        }
        [Authorize(Roles = "4")]
        public IActionResult Personal()
        {
            return View("~/Views/pages/Personal.cshtml");
        }
        [Authorize(Roles = "4")]
        public IActionResult ResumenGeneral()
        {
            return View("~/Views/pages/ResumenGeneral.cshtml");
        }
        [Authorize(Roles = "4")]
        public IActionResult Ventas()
        {
            return View("~/Views/pages/Ventas.cshtml");
        }
        [Authorize(Roles = "1")]
        public IActionResult MenuPedidos()
        {
            return View("~/Views/pages/MenuPedidos.cshtml");
        }
        [Authorize(Roles = "4")]
        public IActionResult Bomberos()
        {
            return View("~/Views/pages/Bomberos.cshtml");
        }
        public IActionResult Pagos()
        {
            return View("~/Views/pages/Pagos.cshtml");
        }
        [Authorize(Roles = "4")]
        public IActionResult ExitoExtintor()
        {
            return View("~/Views/pages/ExitoExtintor.cshtml");
        }
        public IActionResult CargarSaldo() 
        {
            return View("~/Views/pages/CargarSaldo.cshtml");
        }
        public IActionResult AgregarTarjeta()
        {
            return View("~/Views/pages/AgregarTarjeta.cshtml");
        }
        public IActionResult MisTarjetas()
        {
            return View("~/Views/pages/MisTarjetas.cshtml");
        }
        public IActionResult Facturas()
        {
            return View("~/Views/pages/Facturas.cshtml");
        }
        public IActionResult SeleccionarMesa() 
        {
            return View("~/Views/pages/SeleccionarMesa.cshtml");
        }
        [Authorize(Roles = "4")]
        public IActionResult ErrorDeExtintor() 
        {
            return View("~/Views/pages/ErrorDeExtintor.cshtml");
        }
       [Authorize(Roles = "1")]
        public IActionResult MenuClientes()
        {
           
            return View("~/Views/pages/MenuClientes.cshtml");
        }
        public IActionResult ValidarPorCorreo()
        {
            return View("~/Views/pages/ValidarPorCorreo.cshtml");
        }
        public IActionResult CrearCuenta() 
        {
            return View("~/Views/pages/CrearCuenta.cshtml");
        }
    }
}
