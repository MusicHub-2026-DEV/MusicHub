using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using MusicHub.Models;

namespace MusicHub.Data;

public partial class MusicHubContext : DbContext
{
    public MusicHubContext(DbContextOptions<MusicHubContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Administrador> Administrador { get; set; }

    public virtual DbSet<Album> Album { get; set; }

    public virtual DbSet<Artista> Artista { get; set; }

    public virtual DbSet<Musica> Musica { get; set; }

    public virtual DbSet<Pasta> Pasta { get; set; }

    public virtual DbSet<Playlist> Playlist { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Administrador>(entity =>
        {
            entity.HasKey(e => e.IdAdmin).HasName("PK__Administ__4C3F97F495FE992C");

            entity.HasIndex(e => e.IdUsuario, "UQ__Administ__5B65BF96D204E922").IsUnique();

            entity.HasOne(d => d.IdUsuarioNavigation).WithOne(p => p.Administrador)
                .HasForeignKey<Administrador>(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Administrador_Usuario");
        });

        modelBuilder.Entity<Album>(entity =>
        {
            entity.HasKey(e => e.IdAlbum).HasName("PK__Album__BF9C2A224140DBDB");

            entity.Property(e => e.Nome)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Urlspotify)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("URLSpotify");

            entity.HasOne(d => d.IdArtistaNavigation).WithMany(p => p.Album)
                .HasForeignKey(d => d.IdArtista)
                .HasConstraintName("FK_Album_Artista");
        });

        modelBuilder.Entity<Artista>(entity =>
        {
            entity.HasKey(e => e.IdArtista).HasName("PK__Artista__0A2C1925E9D6F483");

            entity.Property(e => e.Nome)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Urlspotify)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("URLSpotify");

            entity.HasMany(d => d.IdMusica).WithMany(p => p.IdArtista)
                .UsingEntity<Dictionary<string, object>>(
                    "ArtistaMusica",
                    r => r.HasOne<Musica>().WithMany()
                        .HasForeignKey("IdMusica")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__ArtistaMu__IdMus__76969D2E"),
                    l => l.HasOne<Artista>().WithMany()
                        .HasForeignKey("IdArtista")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__ArtistaMu__IdArt__75A278F5"),
                    j =>
                    {
                        j.HasKey("IdArtista", "IdMusica").HasName("PK__ArtistaM__652E73EF55384F9E");
                    });
        });

        modelBuilder.Entity<Musica>(entity =>
        {
            entity.HasKey(e => e.IdMusica).HasName("PK__Musica__F026ACA7A0CE4FDA");

            entity.Property(e => e.Nome)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Urlspotify)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("URLSpotify");

            entity.HasOne(d => d.IdAlbumNavigation).WithMany(p => p.Musica)
                .HasForeignKey(d => d.IdAlbum)
                .HasConstraintName("FK_Musica_Album");
        });

        modelBuilder.Entity<Pasta>(entity =>
        {
            entity.HasKey(e => e.IdPasta).HasName("PK__Pasta__19FAD8C84255A9F7");

            entity.Property(e => e.DataCriacao).HasColumnType("datetime");
            entity.Property(e => e.NomePasta)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Pasta)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("FK_Pasta_Usuario");

            entity.HasMany(d => d.IdPlaylist).WithMany(p => p.IdPasta)
                .UsingEntity<Dictionary<string, object>>(
                    "PastaPlaylist",
                    r => r.HasOne<Playlist>().WithMany()
                        .HasForeignKey("IdPlaylist")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__PastaPlay__IdPla__6EF57B66"),
                    l => l.HasOne<Pasta>().WithMany()
                        .HasForeignKey("IdPasta")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__PastaPlay__IdPas__6E01572D"),
                    j =>
                    {
                        j.HasKey("IdPasta", "IdPlaylist").HasName("PK__PastaPla__BED017EBCE560F89");
                    });
        });

        modelBuilder.Entity<Playlist>(entity =>
        {
            entity.HasKey(e => e.IdPlaylist).HasName("PK__Playlist__72ACF23BD693AD33");

            entity.Property(e => e.CaminhoFoto)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.DataCriacao).HasColumnType("datetime");
            entity.Property(e => e.Descricao)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.IdUsuario1).WithMany(p => p.Playlist)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("FK_Playlist_Usuario");

            entity.HasMany(d => d.IdMusica).WithMany(p => p.IdPlaylist)
                .UsingEntity<Dictionary<string, object>>(
                    "PlaylistMusica",
                    r => r.HasOne<Musica>().WithMany()
                        .HasForeignKey("IdMusica")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__PlaylistM__IdMus__72C60C4A"),
                    l => l.HasOne<Playlist>().WithMany()
                        .HasForeignKey("IdPlaylist")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__PlaylistM__IdPla__71D1E811"),
                    j =>
                    {
                        j.HasKey("IdPlaylist", "IdMusica").HasName("PK__Playlist__1DAE98F16ED8F6FC");
                    });
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__Usuario__5B65BF97214BD679");

            entity.HasIndex(e => e.Email, "UQ__Usuario__A9D1053400A8514F").IsUnique();

            entity.Property(e => e.CaminhoFoto)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.DataCadastro).HasColumnType("datetime");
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
                        .HasConstraintName("FK__FavoritoA__IdAlb__5FB337D6"),
                    l => l.HasOne<Usuario>().WithMany()
                        .HasForeignKey("IdUsuario")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__FavoritoA__IdUsu__5EBF139D"),
                    j =>
                    {
                        j.HasKey("IdUsuario", "IdAlbum").HasName("PK__Favorito__609C7D35F6530C6C");
                    });

            entity.HasMany(d => d.IdArtista).WithMany(p => p.IdUsuario)
                .UsingEntity<Dictionary<string, object>>(
                    "FavoritoArtista",
                    r => r.HasOne<Artista>().WithMany()
                        .HasForeignKey("IdArtista")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__FavoritoA__IdArt__6383C8BA"),
                    l => l.HasOne<Usuario>().WithMany()
                        .HasForeignKey("IdUsuario")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__FavoritoA__IdUsu__628FA481"),
                    j =>
                    {
                        j.HasKey("IdUsuario", "IdArtista").HasName("PK__Favorito__1BC77E059734C7BD");
                    });

            entity.HasMany(d => d.IdMusica).WithMany(p => p.IdUsuario)
                .UsingEntity<Dictionary<string, object>>(
                    "FavoritoMusica",
                    r => r.HasOne<Musica>().WithMany()
                        .HasForeignKey("IdMusica")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__FavoritoM__IdMus__6754599E"),
                    l => l.HasOne<Usuario>().WithMany()
                        .HasForeignKey("IdUsuario")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__FavoritoM__IdUsu__66603565"),
                    j =>
                    {
                        j.HasKey("IdUsuario", "IdMusica").HasName("PK__Favorito__3467D55DEE3AD3D1");
                    });

            entity.HasMany(d => d.IdPlaylist).WithMany(p => p.IdUsuarioNavigation)
                .UsingEntity<Dictionary<string, object>>(
                    "FavoritoPlaylist",
                    r => r.HasOne<Playlist>().WithMany()
                        .HasForeignKey("IdPlaylist")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__FavoritoP__IdPla__6B24EA82"),
                    l => l.HasOne<Usuario>().WithMany()
                        .HasForeignKey("IdUsuario")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__FavoritoP__IdUsu__6A30C649"),
                    j =>
                    {
                        j.HasKey("IdUsuario", "IdPlaylist").HasName("PK__Favorito__FC4F70B46338C6E6");
                    });
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
