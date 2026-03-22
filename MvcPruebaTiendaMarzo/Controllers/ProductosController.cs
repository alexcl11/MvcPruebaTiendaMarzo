using Microsoft.AspNetCore.Mvc;
using MvcPruebaTiendaMarzo.Extensions;
using MvcPruebaTiendaMarzo.Filters;
using MvcPruebaTiendaMarzo.Models;
using MvcPruebaTiendaMarzo.Repositories;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using System.Security.Claims;


namespace MvcPruebaTiendaMarzo.Controllers
{
    public class ProductosController : Controller
    {
        private RepositoryTienda repo;
        public ProductosController(RepositoryTienda repo)
        {
            this.repo = repo;
        }

        public async Task<IActionResult> Index()
        {
            List<Producto> productos = await this.repo.GetProductosAsync();
            ViewData["CARRITO"] = HttpContext.Session.GetObject<List<Producto>>("CARRITO");
            return View(productos);
        }

        public async Task<IActionResult> Detalles(int id)
        {
            Producto producto = await this.repo.FindProductoAsync(id);
            return View(producto);
        }

        [AuthorizeUser]
        public async Task<IActionResult> Carrito(int? id, string? compraHecha)
        {
            List<Producto> productos = HttpContext.Session.GetObject<List<Producto>>("CARRITO");
            if(compraHecha != null)
            {
                ViewData["MENSAJECOMPRA"] = "COMPRA REALIZADA CON EXITO";
            }
            
            if (id != null)
            {
                Producto producto = await this.repo.FindProductoAsync(id.Value);
                if (productos != null)
                {
                    if (!productos.Contains(producto))
                    {
                        productos.Add(producto);
                    }
                    HttpContext.Session.SetObject("CARRITO", productos);
                }
                else
                {
                    productos = new List<Producto>();
                    productos.Add(producto);
                    HttpContext.Session.SetObject("CARRITO", productos);
                }
            }
            return View(productos);
        }

        public async Task<IActionResult> QuitarDelCarro(int id)
        {
            Producto producto = await this.repo.FindProductoAsync(id);
            List<Producto> productos = 
                HttpContext.Session.GetObject<List<Producto>>("CARRITO");
            productos.RemoveAll(p => p.IdProducto == producto.IdProducto);
            if(productos.Count() == 0)
            {
                HttpContext.Session.SetObject("CARRITO", null);

            }
            else
            {
                HttpContext.Session.SetObject("CARRITO", productos);

            }
            return RedirectToAction("Carrito", "Productos");
        }
        public async Task<IActionResult> ComprarCarrito()
        {
            List<Producto> carrito = HttpContext.Session.GetObject<List<Producto>>("CARRITO");
            int idUsuario = int.Parse(HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value);
            await this.repo.ComprarCarritoAsync(carrito, idUsuario);
            HttpContext.Session.Clear();
            return RedirectToAction("Perfil", "Usuarios");
        }
    }
}
