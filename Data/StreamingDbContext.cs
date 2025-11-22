using Microsoft.EntityFrameworkCore;
using PimStreaming.Models;

namespace PimStreaming.Data
{
    public class StreamingDbContext : DbContext
    {
        public StreamingDbContext(DbContextOptions<StreamingDbContext> options) : base(options)
        {
        }

        // Mapeamento das Entidades para DbSets (Tabelas)
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Criador> Criadores { get; set; }
        public DbSet<Conteudo> Conteudos { get; set; }
        public DbSet<Playlist> Playlists { get; set; }
        public DbSet<ItemPlaylist> ItensPlaylist { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurar a chave primária composta para a tabela ItemPlaylist
            modelBuilder.Entity<ItemPlaylist>()
                .HasKey(ip => new { ip.PlaylistId, ip.ConteudoId });

            // Configurar a relação N-N (Playlist <-> Conteudo) usando ItemPlaylist
            modelBuilder.Entity<ItemPlaylist>()
                .HasOne(ip => ip.Playlist)
                .WithMany(p => p.ItensPlaylist)
                .HasForeignKey(ip => ip.PlaylistId)
                .OnDelete(DeleteBehavior.Cascade); // Se deletar a playlist, remove os itens

            modelBuilder.Entity<ItemPlaylist>()
                .HasOne(ip => ip.Conteudo)
                .WithMany(c => c.ItensPlaylist)
                .HasForeignKey(ip => ip.ConteudoId)
                .OnDelete(DeleteBehavior.Cascade); // Se deletar o conteúdo, remove dos itens
                
            // Configurar a relação 1-N (Usuario -> Playlist)
            modelBuilder.Entity<Playlist>()
                .HasOne(p => p.Usuario)
                .WithMany(u => u.Playlists)
                .HasForeignKey(p => p.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade); // Se deletar o usuário, deleta suas playlists

            // Configurar a relação 1-N (Criador -> Conteudo)
            modelBuilder.Entity<Conteudo>()
                .HasOne(c => c.Criador)
                .WithMany(cr => cr.Conteudos)
                .HasForeignKey(c => c.CriadorId)
                .OnDelete(DeleteBehavior.Restrict); // Não deixa deletar o criador se ele tiver conteúdos
        }
    }
}