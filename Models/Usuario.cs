// Usuario.cs
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PimStreaming.Models
{
    public class Usuario
    {
        [Key] // Define como chave primária
        public int Id { get; set; }

        [Required] // Validação
        [StringLength(100)]
        public string Nome { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string SenhaHash { get; set; } // Essencial para segurança

        // Propriedade de navegação: Um usuário pode ter várias playlists
        public virtual ICollection<Playlist> Playlists { get; set; } = new List<Playlist>();
    }
}