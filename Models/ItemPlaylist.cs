using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace PimStreaming.Models
{
    // Esta classe representa a tabela de junção N-N entre Playlist e Conteudo
    public class ItemPlaylist
    {
        // Chave primária composta (configurada no DbContext)
        
        [ForeignKey("Playlist")]
        public int PlaylistId { get; set; }
        public virtual Playlist Playlist { get; set; }

        [ForeignKey("Conteudo")]
        public int ConteudoId { get; set; }
        public virtual Conteudo Conteudo { get; set; }

        // Campos adicionais na tabela de junção
        public int Ordem { get; set; } // Ordem da música/vídeo na playlist
        public DateTime DataAdicao { get; set; } = DateTime.UtcNow;
    }
}