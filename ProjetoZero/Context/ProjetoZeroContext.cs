using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using ProjetoZero.Models;

namespace ProjetoZero.Context
{
    public class ProjetoContext : DbContext
    {
        public ProjetoContext()
            : base("ProjetoContext")
        {

        }
        public DbSet<Cliente> Cliente { get; set; }
        public DbSet<Livro> Livro { get; set; }

    }
}