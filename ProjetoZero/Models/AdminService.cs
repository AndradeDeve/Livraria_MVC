using ProjetoZero.Context;
using ProjetoZero.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Web.Mvc;
using System.Web.UI.WebControls;

public class AdminService
{
    private ProjetoContext db = new ProjetoContext();
    public List<Cliente> Listar()
    {
        return db.Cliente.ToList();
    }
    public Cliente BuscarPorId(int id)
    {
        return db.Cliente.Find(id);
    }
    public Cliente AdicionarCliente(Cliente cliente)
    {
        var query = db.Cliente.Where(c => c.Email.ToLower().StartsWith(cliente.Email.ToLower()));
        if (!query.Any())
        {
            cliente.Ativo = true;
            db.Cliente.Add(cliente);
            db.SaveChanges();
        }   
            return cliente;
    }

    public Cliente AtualizarPerfil(Cliente cliente, int id)
    {
        var query = db.Cliente.Where(c => c.Email.ToLower() == cliente.Email.ToLower());
        var clienteDb = db.Cliente.Find(id);
        if (!query.Any() || clienteDb.Email == cliente.Email)
        {
            clienteDb.Name = cliente.Name;
            clienteDb.Email = cliente.Email;
            clienteDb.Senha = cliente.Senha;
            clienteDb.Tipo = cliente.Tipo;
            db.SaveChanges();
        }
        return clienteDb;
    }

    public void Atualizar(Cliente cliente)
    {
        var clienteDb = db.Cliente.Find(cliente.Id);
        clienteDb.Name = cliente.Name;
        clienteDb.Email = cliente.Email;
        clienteDb.Senha = cliente.Senha;
        clienteDb.Tipo = cliente.Tipo;
        db.SaveChanges();
    }

    public void Ativar(int id)
    {
        var cliente = db.Cliente.Find(id);
        cliente.Ativo = true;
        db.SaveChanges();
    }
    public void Excluir(int id)
    {
        var cliente = db.Cliente.Find(id);
        cliente.Ativo = false;
        db.SaveChanges();
    }

    public List<Cliente> BuscarCliente(String nome)
    {
        if (nome.Any())
        {
            var cliente = db.Cliente.Where(c => c.Name.ToLower().StartsWith(nome.ToLower())).ToList();
            if (cliente.Any())
            {
                return cliente;
            }
            return null;
        }
        return null;
    }

    public int TotalPaginas(string buscar, int tamanhoPagina)
    {
        var query = db.Cliente.AsQueryable();
        if (!String.IsNullOrWhiteSpace(buscar))
        {
            query = query.Where(c => c.Name.Contains(buscar));
        }
        int totalRegistros = query.Count();

        return (int)Math.Ceiling((double)totalRegistros / tamanhoPagina);
    }

    public List<Cliente> BuscarComPaginacao(string buscar, int pagina, int tamanhoPagina)
    {
        var query = db.Cliente.AsQueryable();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            query = query.Where(c => c.Name.Contains(buscar));
        }
        return query.OrderBy(c => c.Name).Skip((pagina - 1) * tamanhoPagina).Take(tamanhoPagina).ToList();
    }
}