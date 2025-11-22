using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PimStreaming.Models
{
    public class Playlist
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Nome { get; set; }

        // Chave estrangeira para Usuario
        [ForeignKey("Usuario")]
        public int UsuarioId { get; set; }

        // Propriedade de navegação: O dono da playlist
        public virtual Usuario Usuario { get; set; }   

        // Propriedade de navegação: Relação N-N com Conteudo
        public virtual ICollection<ItemPlaylist> ItensPlaylist { get; set; } = new List<ItemPlaylist>();
    }
}