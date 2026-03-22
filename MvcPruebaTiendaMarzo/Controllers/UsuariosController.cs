using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MvcPruebaTiendaMarzo.Filters;

namespace MvcPruebaTiendaMarzo.Controllers
{
    public class UsuariosController : Controller
    {
        [AuthorizeUser]
        public ActionResult Perfil()
        {
            return View();
        }



    }
}
