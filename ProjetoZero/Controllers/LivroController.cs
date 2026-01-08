using ProjetoZero.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProjetoZero.Controllers
{
    public class LivroController : Controller
    {
        LivroService service = new LivroService();

        public ActionResult Index()
            {
            if (Session["UsuarioId"] == null)
                {
                    Session.Clear();
                    return RedirectToAction("Index", "Login");
                }
            var listalivros = service.Listar();
            if (listalivros.Any())
            {
                return View(listalivros);
            }
            else
            {
                TempData["Menssage"] = "Nenhum livro encontrado!";
            }
            return View();

        }
        [HttpGet]
        public ActionResult BuscarLivro(string livro)
        {
            var nomeLivro = service.BuscarLivro(livro);
            if (nomeLivro != null)
            {
                return View("Index",nomeLivro);
            }
            ViewBag.Erro = "Livro não encontrado.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult BuscarLivroLista(string livro, int pagina = 1)
        {
            int tamanhoPagina = 5;
            var livros = service.BuscarComPaginacao(livro, pagina, tamanhoPagina);
            ViewBag.PaginaAtual = pagina;
            ViewBag.TotalPaginas = service.TotalPaginas(livro, tamanhoPagina);
            ViewBag.Livro = livro;
            if (livros != null)
            {
                return View("Lista", livros);
            }
            ViewBag.Erro = "Livro não encontrado.";
            return RedirectToAction("Lista");
        }

        public ActionResult Lista( string livro, int pagina = 1)
        {
            if (Session["UsuarioId"] == null)
            {
                Session.Clear();
                return RedirectToAction("Index", "Login");
            }
            int tamanhoPagina = 5;
            var livros = service.BuscarComPaginacao(livro, pagina, tamanhoPagina);
            ViewBag.PaginaAtual = pagina;
            ViewBag.TotalPaginas = service.TotalPaginas(livro, tamanhoPagina);
            ViewBag.Livro = livro;
            return View (livros);
        }

        public ActionResult Create()
        {
            if (Session["UsuarioTipo"] == null || Session["Usuariotipo"].ToString() != "admin")
            {
                Session.Clear();
                return RedirectToAction("Index", "Login");
            }
            return View();
        }

        [HttpPost]
        public ActionResult Create(Livro livro )
        {

            if (!ModelState.IsValid)
                return View(livro);

            service.AdicionarLivro(livro);
            return RedirectToAction("Index");
        }

        public ActionResult Desclivro(int id)
        {
            if (Session["UsuarioId"] == null)
            {
                Session.Clear();
                return RedirectToAction("Index", "Login");
            }
            return View(service.BuscarLivroId(id));
        }
        [HttpPost]
        public ActionResult Desclivro(Livro livro)
        {
            int usuarioId = (int)Session["UsuarioId"];  
            string nomeUser = Session["UsuarioNome"].ToString();
            service.AlugarLivro(livro, usuarioId, nomeUser);
            return RedirectToAction("LivrosAl");
        }

        public ActionResult LivrosAl()
        {
            if (Session["UsuarioId"] == null)
            {
                Session.Clear();
                return RedirectToAction("Index", "Login");
            }
            int usuarioId = (int)Session["UsuarioId"];
            var livros = service.LivroAlugado(usuarioId);
            return View(livros);
        }
        public ActionResult DevolverLivro(int id)
        {
            service.DevolverLivro(id);
            return RedirectToAction("Index", "Cliente");
        }
        
        public ActionResult DeletarLivro(int id)
        {
            service.Deletar(id);
            return RedirectToAction("Lista");
        }

        public ActionResult Ativar(int id)
        {
            service.Ativar(id);
            return RedirectToAction("Lista");
        }

        public ActionResult Edit(int id)
        {
            if (Session["UsuarioTipo"] == null || Session["Usuariotipo"].ToString() != "admin")
            {
                Session.Clear();
                return RedirectToAction("Index", "Login");
            }
            return View(service.BuscarLivroId(id));
        }

        [HttpPost]
        public ActionResult Edit(Livro livro)
        {
            service.Edit(livro);
            return RedirectToAction("Lista");
        }
    }
}