using ProjetoZero.Context;
using ProjetoZero.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;

public class ClienteService
{
    private ProjetoContext db = new ProjetoContext();

    public Cliente AdicionarCliente(Cliente cliente)
    {
        var verificacao = db.Cliente.Where(c => c.Email.ToLower() == cliente.Email.ToLower());
        if (!verificacao.Any())
        {
            cliente.Ativo = true;
            cliente.Tipo = "comum";
            db.Cliente.Add(cliente);
            db.SaveChanges();
        }
        return cliente;
    }
    public Cliente AtualizarPerfil(Cliente cliente, int id)
    {
        var query = db.Cliente.Where(c => c.Email.ToLower() == cliente.Email.ToLower());
        var clienteDb = db.Cliente.Find(id);
        if (!query.Any() && clienteDb.Email != cliente.Email)
        {
            clienteDb.Name = cliente.Name;
            clienteDb.Email = cliente.Email;
            clienteDb.Senha = cliente.Senha;
            db.SaveChanges();
        }
        return clienteDb;
    }

    public Cliente BuscarPorId(int id)
    {
        return db.Cliente.Find(id);
    }

    public void Excluir(int id)
    {
        var cliente = db.Cliente.Find(id);
        cliente.Ativo = false;  
        db.SaveChanges();
    }
    
}