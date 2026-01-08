
using ProjetoZero.Models;
using System.Web.Mvc;

namespace ProjetoZero.Controllers
{
    public class ClienteController : Controller
    {
        ClienteService service = new ClienteService();

        public ActionResult Index()
        {
            if (Session["UsuarioId"] == null)
            {
                Session.Clear();
                return RedirectToAction("Index", "Login");
            }
            return View();
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(Cliente cliente)
        {
            cliente = service.AdicionarCliente(cliente);
            if(cliente.Ativo == true)
            {
                return RedirectToAction("Index", "Login");
            }else
            {
                TempData["Menssage"] = "Esse e-mail já está sendo utilizado";
            }
            return View();

        }

        public ActionResult Perfil()
        {
            if (Session["UsuarioId"] == null)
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
                Session["UsuarioNome"] = cliente.Name;
                return RedirectToAction("");
            }
            else
            {
                TempData["Menssage"] = "Erro ao fazer alterações";
            }
            return View("Perfil");
        }

        public ActionResult Delete()
        {
            if (Session["UsuarioId"] == null)
            {
                Session.Clear();
                return RedirectToAction("Index", "Login");
            }
            int id = (int)Session["UsuarioId"];
            service.Excluir(id);
            Session.Clear();
            return RedirectToAction("Index", "Login");
        }
    }
}