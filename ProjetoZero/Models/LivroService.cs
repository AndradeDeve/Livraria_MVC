using ProjetoZero.Context;
using ProjetoZero.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Web.UI.WebControls;

public class LivroService
{
    private ProjetoContext db = new ProjetoContext();

    public List<Livro> Listar()
    {
        var livros = db.Livro.Where(l => l.Ativo == true).ToList();
        return livros;
    }

    public void AdicionarLivro(Livro livro)
    {
        if (livro.Descricao == null || livro.Descricao.Length > 300)
            livro.Descricao = "O livro não possui uma descrição.";
        if (livro.UrlImagem == null || livro.UrlImagem.Length >500)
            livro.UrlImagem = "https://th.bing.com/th/id/OIP.hcRhDT8KVqzySjYJmBhlzgHaHa?w=172&h=180&c=7&r=0&o=7&cb=ucfimg2&pid=1.7&rm=3&ucfimg=1";
        livro.Alugado = false;
        livro.Ativo = true;
        db.Livro.Add(livro);
        db.SaveChanges();
    }

    public Livro BuscarLivroId(int id)
    {
        return db.Livro.Find(id);
    }

    public void AlugarLivro(Livro livro , int usuarioId, string nomeUser)
    {
        var alugel = db.Livro.Find(livro.Id);
        if (alugel.Alugado == false && alugel.Ativo == true)
        {
            alugel.Alugado = true;
            alugel.DataAlugado = DateTime.Now;
            alugel.IdUsuario = usuarioId;
            alugel.NomeUsuario = nomeUser;
            db.SaveChanges();
        }
        return;
    }

    public void DevolverLivro(int livroId)
    {
        var alugel = db.Livro.Find(livroId);
        alugel.Alugado = false;
        alugel.DataAlugado = null;
        alugel.IdUsuario = null;
        alugel.NomeUsuario = null;
        db.SaveChanges();
    }

    public List<Livro> LivroAlugado(int usuarioId)
    {
        return db.Livro.Where(l => l.IdUsuario == usuarioId).ToList();
    }

    public List<Livro> BuscarLivro(string livro)
    {
        if (livro.Any())
        {
            var livros = db.Livro.Where(l => l.TituloLivro.ToLower().StartsWith(livro.ToLower())).ToList();

            if (livros.Any())
            {
                return livros;
            }
            return null;
        }
        return null;
    }

    public int TotalPaginas(string buscar, int tamanhoPagina)
    {
        var query = db.Livro.AsQueryable();
        if (!String.IsNullOrWhiteSpace(buscar))
        {
            query = query.Where(l => l.TituloLivro.Contains(buscar));
        }
        int totalRegistros = query.Count();

        return (int)Math.Ceiling((double)totalRegistros / tamanhoPagina);
    }

    public List<Livro> BuscarComPaginacao(string buscar, int pagina, int tamanhoPagina)
    {
        var query = db.Livro.AsQueryable();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            query = db.Livro.Where(l => l.TituloLivro.StartsWith(buscar));
        }

        return query.OrderBy(l => l.TituloLivro).Skip((pagina - 1) * tamanhoPagina).Take(tamanhoPagina).ToList();
    }

    public void Edit(Livro livro)
    {
        var livroDb = db.Livro.Find(livro.Id);
        livroDb.TituloLivro = livro.TituloLivro;
        livroDb.Descricao = livro.Descricao;
        livroDb.Preco = livro.Preco;
        livroDb.UrlImagem = livro.UrlImagem;
        db.SaveChanges();
    }

    public void Deletar(int id)
    {
        var livro = db.Livro.Find(id);
        if (livro.Ativo && !livro.Alugado)
        {
            livro.Ativo = false;
            db.SaveChanges();
        }
        return;
    }

    public void Ativar(int id)
    {
        var livro = db.Livro.Find(id);
        if (!livro.Ativo)
        {
            livro.Ativo= true;
            db.SaveChanges();
        }
        return;
    }
}