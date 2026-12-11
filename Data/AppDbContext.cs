using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using MusicHub.Models;

namespace MusicHub.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Administrador> Administrador { get; set; }

    public virtual DbSet<Album> Album { get; set; }

    public virtual DbSet<Artista> Artista { get; set; }

    public virtual DbSet<Genero> Genero { get; set; }

    public virtual DbSet<Musica> Musica { get; set; }

    public virtual DbSet<Playlist> Playlist { get; set; }

    public virtual DbSet<PlaylistMusica> PlaylistMusica { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Administrador>(entity =>
        {
            entity.HasKey(e => e.IdAdmin);

            entity.HasIndex(e => e.IdUsuario, "UQ_Administrador_IdUsuario").IsUnique();

            entity.Property(e => e.DataPromocao).HasDefaultValueSql("(CONVERT([date],sysdatetime()))", "DF_Administrador_DataPromocao");
            entity.Property(e => e.NivelAcesso).HasDefaultValue(1, "DF_Administrador_NivelAcesso");

            entity.HasOne(d => d.IdUsuarioNavigation).WithOne(p => p.Administrador)
                .HasForeignKey<Administrador>(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Administrador_Usuario");
        });

        modelBuilder.Entity<Album>(entity =>
        {
            entity.HasKey(e => e.IdAlbum);

            entity.HasIndex(e => e.SpotifyId, "UX_Album_SpotifyId")
                .IsUnique()
                .HasFilter("([SpotifyId] IS NOT NULL)");

            entity.Property(e => e.CaminhoCapa)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.DataCadastro)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_Album_DataCadastro");
            entity.Property(e => e.Nome)
                .HasMaxLength(120)
                .IsUnicode(false);
            entity.Property(e => e.SpotifyId)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Tipo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Album", "DF_Album_Tipo");

            entity.HasOne(d => d.IdGeneroNavigation).WithMany(p => p.Album)
                .HasForeignKey(d => d.IdGenero)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Album_Genero");

            entity.HasMany(d => d.IdArtista).WithMany(p => p.IdAlbum)
                .UsingEntity<Dictionary<string, object>>(
                    "AlbumArtista",
                    r => r.HasOne<Artista>().WithMany()
                        .HasForeignKey("IdArtista")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_AlbumArtista_Artista"),
                    l => l.HasOne<Album>().WithMany()
                        .HasForeignKey("IdAlbum")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_AlbumArtista_Album"),
                    j =>
                    {
                        j.HasKey("IdAlbum", "IdArtista");
                    });
        });

        modelBuilder.Entity<Artista>(entity =>
        {
            entity.HasKey(e => e.IdArtista);

            entity.HasIndex(e => e.SpotifyId, "UX_Artista_SpotifyId")
                .IsUnique()
                .HasFilter("([SpotifyId] IS NOT NULL)");

            entity.Property(e => e.Biografia)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.CaminhoFoto)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.DataCadastro)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_Artista_DataCadastro");
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.SpotifyId)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Genero>(entity =>
        {
            entity.HasKey(e => e.IdGenero);

            entity.HasIndex(e => e.Nome, "UQ_Genero_Nome").IsUnique();

            entity.Property(e => e.Nome)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Musica>(entity =>
        {
            entity.HasKey(e => e.IdMusica);

            entity.HasIndex(e => e.SpotifyId, "UX_Musica_SpotifyId")
                .IsUnique()
                .HasFilter("([SpotifyId] IS NOT NULL)");

            entity.Property(e => e.CaminhoAudio)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.DataCadastro)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_Musica_DataCadastro");
            entity.Property(e => e.Nome)
                .HasMaxLength(120)
                .IsUnicode(false);
            entity.Property(e => e.NumeroFaixa).HasDefaultValue(1, "DF_Musica_NumeroFaixa");
            entity.Property(e => e.SpotifyId)
                .HasMaxLength(30)
                .IsUnicode(false);

            entity.HasOne(d => d.IdAlbumNavigation).WithMany(p => p.Musica)
                .HasForeignKey(d => d.IdAlbum)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Musica_Album");
        });

        modelBuilder.Entity<Playlist>(entity =>
        {
            entity.HasKey(e => e.IdPlaylist);

            entity.Property(e => e.CaminhoFoto)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.DataCriacao)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_Playlist_DataCriacao");
            entity.Property(e => e.Descricao)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(60)
                .IsUnicode(false);

            entity.HasOne(d => d.IdUsuario1).WithMany(p => p.Playlist)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Playlist_Usuario");
        });

        modelBuilder.Entity<PlaylistMusica>(entity =>
        {
            entity.HasKey(e => new { e.IdPlaylist, e.IdMusica });

            entity.Property(e => e.DataAdicao)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_PlaylistMusica_DataAdicao");

            entity.HasOne(d => d.IdMusicaNavigation).WithMany(p => p.PlaylistMusica)
                .HasForeignKey(d => d.IdMusica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PlaylistMusica_Musica");

            entity.HasOne(d => d.IdPlaylistNavigation).WithMany(p => p.PlaylistMusica)
                .HasForeignKey(d => d.IdPlaylist)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PlaylistMusica_Playlist");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario);

            entity.HasIndex(e => e.Email, "UQ_Usuario_Email").IsUnique();

            entity.Property(e => e.CaminhoFoto)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.DataCadastro)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_Usuario_DataCadastro");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Senha)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasMany(d => d.IdAlbum).WithMany(p => p.IdUsuario)
                .UsingEntity<Dictionary<string, object>>(
                    "FavoritoAlbum",
                    r => r.HasOne<Album>().WithMany()
                        .HasForeignKey("IdAlbum")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_FavoritoAlbum_Album"),
                    l => l.HasOne<Usuario>().WithMany()
                        .HasForeignKey("IdUsuario")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_FavoritoAlbum_Usuario"),
                    j =>
                    {
                        j.HasKey("IdUsuario", "IdAlbum");
                    });

            entity.HasMany(d => d.IdArtista).WithMany(p => p.IdUsuario)
                .UsingEntity<Dictionary<string, object>>(
                    "FavoritoArtista",
                    r => r.HasOne<Artista>().WithMany()
                        .HasForeignKey("IdArtista")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_FavoritoArtista_Artista"),
                    l => l.HasOne<Usuario>().WithMany()
                        .HasForeignKey("IdUsuario")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_FavoritoArtista_Usuario"),
                    j =>
                    {
                        j.HasKey("IdUsuario", "IdArtista");
                    });

            entity.HasMany(d => d.IdMusica).WithMany(p => p.IdUsuario)
                .UsingEntity<Dictionary<string, object>>(
                    "FavoritoMusica",
                    r => r.HasOne<Musica>().WithMany()
                        .HasForeignKey("IdMusica")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_FavoritoMusica_Musica"),
                    l => l.HasOne<Usuario>().WithMany()
                        .HasForeignKey("IdUsuario")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_FavoritoMusica_Usuario"),
                    j =>
                    {
                        j.HasKey("IdUsuario", "IdMusica");
                    });

            entity.HasMany(d => d.IdPlaylist).WithMany(p => p.IdUsuarioNavigation)
                .UsingEntity<Dictionary<string, object>>(
                    "FavoritoPlaylist",
                    r => r.HasOne<Playlist>().WithMany()
                        .HasForeignKey("IdPlaylist")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_FavoritoPlaylist_Playlist"),
                    l => l.HasOne<Usuario>().WithMany()
                        .HasForeignKey("IdUsuario")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_FavoritoPlaylist_Usuario"),
                    j =>
                    {
                        j.HasKey("IdUsuario", "IdPlaylist");
                    });
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
