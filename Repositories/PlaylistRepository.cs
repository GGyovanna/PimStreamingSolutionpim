using Microsoft.EntityFrameworkCore;
using PimStreaming.Data;
using PimStreaming.Interfaces;
using PimStreaming.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PimStreaming.Repositories
{
    public class PlaylistRepository : IPlaylistRepository
    {
        private readonly StreamingDbContext _context;

        // O DbContext é injetado via construtor
        public PlaylistRepository(StreamingDbContext context)
        {
            _context = context;
        }

        // (Create)
        public async Task<Playlist> CreateAsync(Playlist playlist)
        {
            await _context.Playlists.AddAsync(playlist);
            await _context.SaveChangesAsync();
            return playlist;
        }

        // (Read)
        public async Task<Playlist> GetByIdAsync(int id)
        {
            // Carrega a playlist, seus itens, os detalhes do conteúdo e o criador
            return await _context.Playlists
                .Include(p => p.ItensPlaylist)
                    .ThenInclude(ip => ip.Conteudo)
                        .ThenInclude(c => c.Criador)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        // (Read)
        public async Task<IEnumerable<Playlist>> GetByUsuarioIdAsync(int usuarioId)
        {
            return await _context.Playlists
                .Where(p => p.UsuarioId == usuarioId)
                .Include(p => p.ItensPlaylist) // Apenas para contagem ou preview
                .ToListAsync();
        }

        // (Update)
        public async Task<bool> UpdateAsync(int id, Playlist playlist)
        {
            if (id != playlist.Id)
            {
                return false; // ID incompatível
            }

            var playlistExistente = await _context.Playlists.FindAsync(id);
            if (playlistExistente == null)
            {
                return false; // Não encontrado
            }

            // Atualiza apenas os campos permitidos (ex: Nome)
            playlistExistente.Nome = playlist.Nome;
            
            _context.Entry(playlistExistente).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
        }
        
        // (Delete)
        public async Task<bool> DeleteAsync(int id)
        {
            var playlist = await _context.Playlists.FindAsync(id);
            if (playlist == null)
            {
                return false;
            }

            _context.Playlists.Remove(playlist); // A configuração OnDelete(Cascade) no DbContext cuidará de remover os ItensPlaylist
            await _context.SaveChangesAsync();
            return true;
        }

        // Método específico: Adicionar item à playlist
        public async Task<bool> AddItemAsync(int playlistId, int conteudoId)
        {
            var playlist = await _context.Playlists
                                         .Include(p => p.ItensPlaylist)
                                         .FirstOrDefaultAsync(p => p.Id == playlistId);
                                         
            var conteudo = await _context.Conteudos.FindAsync(conteudoId);

            if (playlist == null || conteudo == null)
            {
                return false; // Playlist ou conteúdo não existem
            }

            // Verifica se o item já existe
            bool jaExiste = playlist.ItensPlaylist.Any(ip => ip.ConteudoId == conteudoId);
            if (jaExiste)
            {
                return false; // Item já está na playlist
            }

            // Determina a próxima ordem
            int proximaOrdem = (playlist.ItensPlaylist.Any()) ? playlist.ItensPlaylist.Max(ip => ip.Ordem) + 1 : 1;

            var novoItem = new ItemPlaylist
            {
                PlaylistId = playlistId,
                ConteudoId = conteudoId,
                Ordem = proximaOrdem,
                DataAdicao = DateTime.UtcNow
            };

            await _context.ItensPlaylist.AddAsync(novoItem);
            await _context.SaveChangesAsync();
            return true;
        }

        // Método específico: Remover item da playlist
        public async Task<bool> RemoveItemAsync(int playlistId, int conteudoId)
        {
            var item = await _context.ItensPlaylist
                .FirstOrDefaultAsync(ip => ip.PlaylistId == playlistId && ip.ConteudoId == conteudoId);

            if (item == null)
            {
                return false; // Item não encontrado
            }

            _context.ItensPlaylist.Remove(item);
            await _context.SaveChangesAsync();
            
            // (Opcional: Reordenar os itens restantes, mas não é escopo do CRUD básico)
            
            return true;
        }
    }
}