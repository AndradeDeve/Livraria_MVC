using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjetoZero.Models
{
    public class Cliente
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Preencha o campo 'Nome'.")]
        public string Name { get; set; }

        [Index(nameof(Email), IsUnique = true)]
        [Required(ErrorMessage = "Preencha o campo 'E-mail'.")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Preencah o campo 'Senha'.")]
        public string Senha { get; set; }
        
        public bool Ativo {  get; set; }
        [Required(ErrorMessage = "Preencha o campo Tipo.")]
        public String Tipo {  get; set; }

        
        public DateTime DataCadastro { get; set; } = DateTime.Now;
        
        public DateTime UltimoAcesso { get; set; } = DateTime.Now;
        public virtual ICollection<Livro> Livros { get; set; }
        
    }   
}