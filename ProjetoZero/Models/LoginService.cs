using ProjetoZero.Context;
using ProjetoZero.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Web.Helpers;
using System.Web.Mvc;

public class LoginService
{
    private ProjetoContext db = new ProjetoContext();
 
    public Cliente Login(string email, string senha)
    {
        var usuario = db.Cliente.FirstOrDefault(c => c.Email == email && c.Senha == senha && c.Ativo == true);
        if (usuario != null)
        {
            usuario.UltimoAcesso = DateTime.Now;
            db.SaveChanges();
            return db.Cliente.FirstOrDefault(c => c.Email == email && c.Senha == senha);
        }
        return null;
    }
}