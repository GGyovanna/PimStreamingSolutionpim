using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PimStreaming.Models
{
    public class Conteudo
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Titulo { get; set; }

        [Required]
        public string Tipo { get; set; } // Ex: "Video", "Musica", "Podcast"
        
        public string UrlCapa { get; set; } // Caminho para a imagem
        public string UrlMidia { get; set; } // Caminho para o arquivo de midia

        // Chave estrangeira para Criador
        [ForeignKey("Criador")]
        public int CriadorId { get; set; }
        
        // Propriedade de navegação: O criador deste conteúdo
        public virtual Criador Criador { get; set; }

        // Propriedade de navegação: Relação N-N com Playlist
        public virtual ICollection<ItemPlaylist> ItensPlaylist { get; set; } = new List<ItemPlaylist>();
    }
}