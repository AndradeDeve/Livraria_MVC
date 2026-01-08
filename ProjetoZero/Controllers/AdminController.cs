    
using ProjetoZero.Models;
using System;
using System.Linq;
using System.Web.Management;
using System.Web.Mvc;

namespace ProjetoZero.Controllers
{
    public class AdminController : Controller
    {
        AdminService service = new AdminService();
            
        public ActionResult Index()
        {
            if (Session["UsuarioTipo"] == null || Session["UsuarioTipo"].ToString() != "admin")
            {
                Session.Clear();
                return RedirectToAction("Index", "Login");
            }
            return View();
        }
        public ActionResult Listar(string buscar, int pagina = 1)
        {
            if (Session["UsuarioTipo"] == null || Session["UsuarioTipo"].ToString() != "admin")
            {
                Session.Clear();
                return RedirectToAction("Index", "Login");
            }
            int tamanhopagina = 5;
            var cliente = service.BuscarComPaginacao(buscar, pagina, tamanhopagina);
            ViewBag.PaginaAtual = pagina;
            ViewBag.TotalPaginas = service.TotalPaginas(buscar, tamanhopagina);
            ViewBag.Busca = buscar;
            return View(cliente);

        }

        public ActionResult Create()
        {
            if (Session["UsuarioTipo"] == null || Session["UsuarioTipo"].ToString() != "admin")
            {
                Session.Clear();
                return RedirectToAction("Index", "Login");
            }
            return View();
        }

        [HttpPost]
        public ActionResult Create(Cliente cliente)
            {
            var clienteAtualizado = service.AdicionarCliente(cliente);
            if (clienteAtualizado.Ativo == true)
            {
                return View("Index");
            }
            else
            {
                TempData["Menssage"] = "Erro ao cadastrar usuário!";
            }

            return View();
        }

        public ActionResult Edit(int id)
        {
            if (Session["UsuarioTipo"] == null || Session["UsuarioTipo"].ToString() != "admin")
            {
                Session.Clear();
                return RedirectToAction("Index", "Login");
            }
            return View(service.BuscarPorId(id));
        }

        public ActionResult Perfil()
        {
            if (Session["UsuarioTipo"] == null || Session["UsuarioTipo"].ToString() != "admin")
            {
                Session.Clear();
                return RedirectToAction("Index", "Login");
            }
            int id = (int)Session["UsuarioId"];
            return View(service.BuscarPorId(id));
        }

        [HttpPost]
        public ActionResult Perfil(Cliente cliente)
        {
            int id = (int)Session["UsuarioId"];
            var clienteAtualizado = service.AtualizarPerfil(cliente, id);
            if (clienteAtualizado.Email == cliente.Email)
            {
                Session["UsuarioTipo"] = cliente.Tipo;
                Session["UsuarioNome"] = cliente.Name;
                return RedirectToAction("");
            }
            else
            {
                TempData["Menssage"] = "Erro ao fazer alterações";
            }
            return View("Perfil");
        }

        [HttpPost]
        public ActionResult Edit(Cliente cliente)
        {
            service.Atualizar(cliente);
            return RedirectToAction("Listar");
        }

        public ActionResult Delete(int id)
        {
            service.Excluir(id);
            if (Session["UsuarioTipo"] == null || Session["UsuarioTipo"].ToString() != "admin")
            {
                Session.Clear();
                return RedirectToAction("Index", "Login");
            }
            return RedirectToAction("Listar");
        }

        public ActionResult Ativar(int id)
        {
            service.Ativar(id);
            return RedirectToAction("Listar");
        }

        [HttpGet]
        public ActionResult BuscarUsuario(string buscar, int pagina = 1)
        {
            int tamanhopagina = 5;
            var cliente = service.BuscarComPaginacao(buscar, pagina, tamanhopagina);
            ViewBag.PaginaAtual = pagina;
            ViewBag.TotalPaginas = service.TotalPaginas(buscar, tamanhopagina);
            ViewBag.Busca = buscar;
            return View("Listar", cliente);
        }

    }
}