using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Compilation;

namespace ProjetoZero.Models
{
    public class Livro
    {
        [Key]
        public int Id { get; set; }
        public int? IdUsuario { get; set; }

        public string NomeUsuario { get; set; }

        [Required]
        [StringLength(200)]
        public string TituloLivro { get; set; }
        [Required]
        [StringLength(10)]
        public String Preco {  get; set; }
        [StringLength(300)]
        [MaxLength(500, ErrorMessage = "A descrição do livro não pode ter mais de 300 caracteres!")]
        public string Descricao{ get; set; }
        [Required]
        [StringLength(500)]
        [MaxLength(500, ErrorMessage = "A url da imagem não pode ter mais de 500 caracteres!")]
        public String UrlImagem { get; set; }
        [Required]        
        
        public DateTime Publicado { get; set; } = DateTime.Now;
        public DateTime? DataAlugado { get; set; }
        [Required]
        public bool Alugado {  get; set; }
        [Required]
        public bool Ativo { get; set; }
    }   
}