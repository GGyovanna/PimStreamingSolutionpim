using PimStreaming.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PimStreaming.Interfaces
{
    public interface IPlaylistRepository
    {
        Task<Playlist> GetByIdAsync(int id);
        Task<IEnumerable<Playlist>> GetByUsuarioIdAsync(int usuarioId);
        Task<Playlist> CreateAsync(Playlist playlist);
        Task<bool> UpdateAsync(int id, Playlist playlist);
        Task<bool> DeleteAsync(int id);
        Task<bool> AddItemAsync(int playlistId, int conteudoId);
        Task<bool> RemoveItemAsync(int playlistId, int conteudoId);
    }
}