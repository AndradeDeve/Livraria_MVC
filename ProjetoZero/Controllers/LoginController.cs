using ProjetoZero.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProjetoZero.Controllers
{
    public class LoginController : Controller
    {
        LoginService loginService = new LoginService();
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Index(string email, string senha)
        {
            var usuario = loginService.Login(email, senha);

            if(usuario != null && usuario.Tipo == "admin")
            {
                Session["UsuarioTipo"] = usuario.Tipo;
                Session["UsuarioNome"] = usuario.Name;
                Session["UsuarioId"] = usuario.Id;
                return RedirectToAction("Index", "Admin");
            }
            if (usuario != null && usuario.Tipo == "comum")
            {
                Session["UsuarioTipo"] = usuario.Tipo;
                Session["UsuarioNome"] = usuario.Name;
                Session["UsuarioId"] = usuario.Id;
                return RedirectToAction("Index", "Cliente");
            }
            else
            {
                TempData["Menssage"] = "E-mail ou senha inválido";
            }
            return View();

        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Index");
        }
    }
}