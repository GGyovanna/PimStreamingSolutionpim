using Microsoft.AspNetCore.Mvc;
using PimStreaming.Interfaces;
using PimStreaming.Models;
using PimStreaming.Dtos;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.Linq;

namespace PimStreaming.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Exige que o usuário esteja autenticado (enviando Token) para acessar qualquer rota
    public class PlaylistsController : ControllerBase
    {
        private readonly IPlaylistRepository _playlistRepo;

        public PlaylistsController(IPlaylistRepository playlistRepository)
        {
            _playlistRepo = playlistRepository;
        }

        // Função helper para pegar o ID do usuário logado (armazenado no Token JWT)
        private int GetUsuarioIdLogado()
        {
            // Busca a Claim "NameIdentifier" (padrão para ID) no token do usuário
            var claim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            
            if (claim != null && int.TryParse(claim.Value, out int usuarioId))
            {
                return usuarioId;
            }
            // Se não encontrar (o que não deve acontecer se [Authorize] estiver ativo),
            // retorna -1 ou lança uma exceção.
            return -1; 
        }

        // GET: api/Playlists/Minhas
        [HttpGet("Minhas")]
        [ProducesResponseType(typeof(IEnumerable<Playlist>), 200)]
        public async Task<IActionResult> GetMinhasPlaylists()
        {
            int usuarioId = GetUsuarioIdLogado();
            if (usuarioId == -1) return Unauthorized();

            var playlists = await _playlistRepo.GetByUsuarioIdAsync(usuarioId);
            return Ok(playlists);
        }

        // GET: api/Playlists/5
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Playlist), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(403)]
        public async Task<IActionResult> GetPlaylist(int id)
        {
            var playlist = await _playlistRepo.GetByIdAsync(id);
            if (playlist == null)
            {
                return NotFound();
            }

            // Segurança: Verifica se a playlist pertence ao usuário logado
            if (playlist.UsuarioId != GetUsuarioIdLogado())
            {
                return Forbid(); // 403 - Proibido (não é o dono)
            }

            return Ok(playlist);
        }

        // POST: api/Playlists
        [HttpPost]
        [ProducesResponseType(typeof(Playlist), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> CreatePlaylist([FromBody] PlaylistCreateDto playlistDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            int usuarioId = GetUsuarioIdLogado();
            if (usuarioId == -1) return Unauthorized();

            var novaPlaylist = new Playlist
            {
                Nome = playlistDto.Nome,
                UsuarioId = usuarioId
            };

            var playlistCriada = await _playlistRepo.CreateAsync(novaPlaylist);

            // Retorna 201 Created e o objeto criado
            return CreatedAtAction(nameof(GetPlaylist), new { id = playlistCriada.Id }, playlistCriada);
        }

        // PUT: api/Playlists/5 (Atualiza o nome)
        [HttpPut("{id}")]
        [ProducesResponseType(204)] // NoContent
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(403)]
        public async Task<IActionResult> UpdatePlaylist(int id, [FromBody] PlaylistCreateDto playlistDto)
        {
            var playlistExistente = await _playlistRepo.GetByIdAsync(id);
            if (playlistExistente == null)
            {
                return NotFound();
            }

            // Segurança: Verifica se a playlist pertence ao usuário logado
            if (playlistExistente.UsuarioId != GetUsuarioIdLogado())
            {
                return Forbid();
            }

            // Atualiza o nome
            playlistExistente.Nome = playlistDto.Nome;

            // (O UpdateAsync do repositório precisa ser ajustado para receber o objeto)
            // Para simplificar, vamos usar o modelo do repositório original:
            var playlistUpdate = new Playlist { Id = id, Nome = playlistDto.Nome, UsuarioId = GetUsuarioIdLogado() };
            var sucesso = await _playlistRepo.UpdateAsync(id, playlistUpdate);

            if (!sucesso)
            {
                return BadRequest("Não foi possível atualizar a playlist.");
            }

            return NoContent(); // 204 - Sucesso, sem conteúdo de retorno
        }

        // DELETE: api/Playlists/5
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(403)]
        public async Task<IActionResult> DeletePlaylist(int id)
        {
            var playlistExistente = await _playlistRepo.GetByIdAsync(id);
            if (playlistExistente == null)
            {
                return NotFound();
            }

            // Segurança: Verifica se a playlist pertence ao usuário logado
            if (playlistExistente.UsuarioId != GetUsuarioIdLogado())
            {
                return Forbid();
            }

            var sucesso = await _playlistRepo.DeleteAsync(id);
            if (!sucesso)
            {
                return BadRequest("Não foi possível deletar a playlist.");
            }

            return NoContent();
        }

        // --- Gerenciamento de Itens da Playlist ---

        // POST: api/Playlists/5/Itens
        [HttpPost("{id}/Itens")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> AdicionarItem(int id, [FromBody] ItemPlaylistDto itemDto)
        {
             // (Verificar se é o dono da playlist, igual métodos acima...)
            
            var sucesso = await _playlistRepo.AddItemAsync(id, itemDto.ConteudoId);
            if (!sucesso)
            {
                return BadRequest("Não foi possível adicionar o item (verifique se o conteúdo existe ou se já foi adicionado).");
            }
            return Ok("Item adicionado com sucesso.");
        }

        // DELETE: api/Playlists/5/Itens/10
        [HttpDelete("{id}/Itens/{conteudoId}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> RemoverItem(int id, int conteudoId)
        {
            // (Verificar se é o dono da playlist, igual métodos acima...)
            
            var sucesso = await _playlistRepo.RemoveItemAsync(id, conteudoId);
            if (!sucesso)
            {
                return BadRequest("Não foi possível remover o item (verifique se ele existe na playlist).");
            }
            return Ok("Item removido com sucesso.");
        }
    }
}