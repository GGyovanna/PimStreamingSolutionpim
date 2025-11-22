// Criador.cs
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PimStreaming.Models
{
    public class Criador
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nome { get; set; }

        // Propriedade de navegação: Um criador pode ter vários conteúdos
        public virtual ICollection<Conteudo> Conteudos { get; set; } = new List<Conteudo>();
    }
}