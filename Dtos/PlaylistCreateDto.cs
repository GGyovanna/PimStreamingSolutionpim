using System.ComponentModel.DataAnnotations;

namespace PimStreaming.Dtos
{
    // DTO para criar uma nova playlist
    public class PlaylistCreateDto
    {
        [Required(ErrorMessage = "O nome da playlist é obrigatório")]
        [StringLength(100, MinimumLength = 3)]
        public string Nome { get; set; }
    }

    // DTO para adicionar ou remover um item
    public class ItemPlaylistDto
    {
        [Required(ErrorMessage = "O ID do Conteúdo é obrigatório")]
        public int ConteudoId { get; set; }
    }
    
    // DTOs para Login e Registro
    public class LoginDto
    {
        [Required, EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Senha { get; set; }
    }
    
    public class LoginResponseDto
    {
        public string Token { get; set; }
        public string NomeUsuario { get; set; }
    }
}