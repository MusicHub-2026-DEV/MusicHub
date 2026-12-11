DROP DATABASE IF EXISTS MusicHub;
GO



CREATE DATABASE MusicHub;
GO

USE MusicHub;
GO

CREATE TABLE Usuario (
    IdUsuario     INT IDENTITY(1,1) NOT NULL,
    Nome          VARCHAR(50)  NOT NULL,
    Email         VARCHAR(150) NOT NULL,
    Senha         VARCHAR(255) NOT NULL,
    CaminhoFoto   VARCHAR(255) NULL,
    DataCadastro  DATETIME2(0) NOT NULL CONSTRAINT DF_Usuario_DataCadastro DEFAULT SYSDATETIME(),
    Excluido      BIT          NOT NULL CONSTRAINT DF_Usuario_Excluido DEFAULT 0,

    CONSTRAINT PK_Usuario PRIMARY KEY (IdUsuario),
    CONSTRAINT UQ_Usuario_Email UNIQUE (Email)
);
GO

CREATE TABLE Administrador (
    IdAdmin       INT IDENTITY(1,1) NOT NULL,
    IdUsuario     INT  NOT NULL,
    NivelAcesso   INT  NOT NULL CONSTRAINT DF_Administrador_NivelAcesso DEFAULT 1,
    DataPromocao  DATE NOT NULL CONSTRAINT DF_Administrador_DataPromocao DEFAULT CAST(SYSDATETIME() AS DATE),

    CONSTRAINT PK_Administrador PRIMARY KEY (IdAdmin),
    CONSTRAINT UQ_Administrador_IdUsuario UNIQUE (IdUsuario),
    CONSTRAINT FK_Administrador_Usuario FOREIGN KEY (IdUsuario) REFERENCES Usuario (IdUsuario)
);
GO

CREATE TABLE Genero (
    IdGenero  INT IDENTITY(1,1) NOT NULL,
    Nome      VARCHAR(50) NOT NULL,

    CONSTRAINT PK_Genero PRIMARY KEY (IdGenero),
    CONSTRAINT UQ_Genero_Nome UNIQUE (Nome)
);
GO

CREATE TABLE Artista (
    IdArtista     INT IDENTITY(1,1) NOT NULL,
    Nome          VARCHAR(100)  NOT NULL,
    Biografia     VARCHAR(1000) NULL,
    CaminhoFoto   VARCHAR(255)  NULL,
    SpotifyId     VARCHAR(30)   NULL,
    DataCadastro  DATETIME2(0)  NOT NULL CONSTRAINT DF_Artista_DataCadastro DEFAULT SYSDATETIME(),
    Excluido      BIT           NOT NULL CONSTRAINT DF_Artista_Excluido DEFAULT 0,

    CONSTRAINT PK_Artista PRIMARY KEY (IdArtista)
);
GO
CREATE UNIQUE INDEX UX_Artista_SpotifyId ON Artista (SpotifyId) WHERE SpotifyId IS NOT NULL;
GO
CREATE TABLE Album (
    IdAlbum         INT IDENTITY(1,1) NOT NULL,
    IdGenero       INT          NOT NULL,
    Nome            VARCHAR(120) NOT NULL,
    Tipo            VARCHAR(20)  NOT NULL CONSTRAINT DF_Album_Tipo DEFAULT 'Album',
    DataLancamento  DATE         NULL,
    CaminhoCapa     VARCHAR(255) NULL,
    SpotifyId       VARCHAR(30)  NULL,
    Lancado         BIT          NOT NULL CONSTRAINT DF_Album_Lancado DEFAULT 0,
    DataCadastro    DATETIME2(0) NOT NULL CONSTRAINT DF_Album_DataCadastro DEFAULT SYSDATETIME(),
    Excluido        BIT          NOT NULL CONSTRAINT DF_Album_Excluido DEFAULT 0,

    CONSTRAINT PK_Album PRIMARY KEY (IdAlbum),
    CONSTRAINT FK_Album_Genero  FOREIGN KEY (IdGenero)  REFERENCES Genero (IdGenero),
    CONSTRAINT CK_Album_Tipo CHECK (Tipo IN ('Album', 'EP', 'Single', 'Coletanea'))
);
GO

CREATE UNIQUE INDEX UX_Album_SpotifyId ON Album (SpotifyId) WHERE SpotifyId IS NOT NULL;
GO

-- Um álbum pode ter vários artistas (feat, dupla, coletânea) e um artista vários álbuns
CREATE TABLE AlbumArtista (
    IdAlbum    INT NOT NULL,
    IdArtista  INT NOT NULL,

    CONSTRAINT PK_AlbumArtista PRIMARY KEY (IdAlbum, IdArtista),
    CONSTRAINT FK_AlbumArtista_Album   FOREIGN KEY (IdAlbum)   REFERENCES Album (IdAlbum),
    CONSTRAINT FK_AlbumArtista_Artista FOREIGN KEY (IdArtista) REFERENCES Artista (IdArtista)
);
GO
CREATE TABLE Musica (
    IdMusica      INT IDENTITY(1,1) NOT NULL,
    IdAlbum       INT          NOT NULL,
    Nome          VARCHAR(120) NOT NULL,
    NumeroFaixa   INT          NOT NULL CONSTRAINT DF_Musica_NumeroFaixa DEFAULT 1,
    Duracao       INT          NOT NULL,
    Explicito     BIT          NOT NULL CONSTRAINT DF_Musica_Explicito DEFAULT 0,
    SpotifyId     VARCHAR(30)  NULL,
    CaminhoAudio  VARCHAR(255) NULL,
    DataCadastro  DATETIME2(0) NOT NULL CONSTRAINT DF_Musica_DataCadastro DEFAULT SYSDATETIME(),
    Excluido      BIT          NOT NULL CONSTRAINT DF_Musica_Excluido DEFAULT 0,

    CONSTRAINT PK_Musica PRIMARY KEY (IdMusica),
    CONSTRAINT FK_Musica_Album FOREIGN KEY (IdAlbum) REFERENCES Album (IdAlbum),
    CONSTRAINT CK_Musica_NumeroFaixa CHECK (NumeroFaixa > 0),
    CONSTRAINT CK_Musica_Duracao CHECK (Duracao > 0),
    CONSTRAINT CK_Musica_Fonte CHECK (
        (SpotifyId IS NOT NULL AND CaminhoAudio IS NULL) OR
        (SpotifyId IS NULL AND CaminhoAudio IS NOT NULL)
    )
);
GO

CREATE UNIQUE INDEX UX_Musica_SpotifyId ON Musica (SpotifyId) WHERE SpotifyId IS NOT NULL;
GO

CREATE TABLE Playlist (
    IdPlaylist   INT IDENTITY(1,1) NOT NULL,
    IdUsuario    INT          NOT NULL,
    Nome         VARCHAR(60)  NOT NULL,
    Descricao    VARCHAR(150) NULL,
    CaminhoFoto  VARCHAR(255) NULL,
    Publico      BIT          NOT NULL CONSTRAINT DF_Playlist_Publico DEFAULT 0,
    DataCriacao  DATETIME2(0) NOT NULL CONSTRAINT DF_Playlist_DataCriacao DEFAULT SYSDATETIME(),
    Excluido     BIT          NOT NULL CONSTRAINT DF_Playlist_Excluido DEFAULT 0,

    CONSTRAINT PK_Playlist PRIMARY KEY (IdPlaylist),
    CONSTRAINT FK_Playlist_Usuario FOREIGN KEY (IdUsuario) REFERENCES Usuario (IdUsuario)
);
GO

CREATE TABLE PlaylistMusica (
    IdPlaylist  INT          NOT NULL,
    IdMusica    INT          NOT NULL,
    DataAdicao  DATETIME2(0) NOT NULL CONSTRAINT DF_PlaylistMusica_DataAdicao DEFAULT SYSDATETIME(),

    CONSTRAINT PK_PlaylistMusica PRIMARY KEY (IdPlaylist, IdMusica),
    CONSTRAINT FK_PlaylistMusica_Playlist FOREIGN KEY (IdPlaylist) REFERENCES Playlist (IdPlaylist),
    CONSTRAINT FK_PlaylistMusica_Musica   FOREIGN KEY (IdMusica)   REFERENCES Musica (IdMusica)
);
GO

CREATE TABLE FavoritoMusica (
    IdUsuario  INT NOT NULL,
    IdMusica   INT NOT NULL,

    CONSTRAINT PK_FavoritoMusica PRIMARY KEY (IdUsuario, IdMusica),
    CONSTRAINT FK_FavoritoMusica_Usuario FOREIGN KEY (IdUsuario) REFERENCES Usuario (IdUsuario),
    CONSTRAINT FK_FavoritoMusica_Musica  FOREIGN KEY (IdMusica)  REFERENCES Musica (IdMusica)
);
GO

CREATE TABLE FavoritoAlbum (
    IdUsuario  INT NOT NULL,
    IdAlbum    INT NOT NULL,

    CONSTRAINT PK_FavoritoAlbum PRIMARY KEY (IdUsuario, IdAlbum),
    CONSTRAINT FK_FavoritoAlbum_Usuario FOREIGN KEY (IdUsuario) REFERENCES Usuario (IdUsuario),
    CONSTRAINT FK_FavoritoAlbum_Album   FOREIGN KEY (IdAlbum)   REFERENCES Album (IdAlbum)
);
GO
CREATE TABLE FavoritoArtista (
    IdUsuario  INT NOT NULL,
    IdArtista  INT NOT NULL,

    CONSTRAINT PK_FavoritoArtista PRIMARY KEY (IdUsuario, IdArtista),
    CONSTRAINT FK_FavoritoArtista_Usuario FOREIGN KEY (IdUsuario) REFERENCES Usuario (IdUsuario),
    CONSTRAINT FK_FavoritoArtista_Artista FOREIGN KEY (IdArtista) REFERENCES Artista (IdArtista)
);
GO

CREATE TABLE FavoritoPlaylist (
    IdUsuario   INT NOT NULL,
    IdPlaylist  INT NOT NULL,

    CONSTRAINT PK_FavoritoPlaylist PRIMARY KEY (IdUsuario, IdPlaylist),
    CONSTRAINT FK_FavoritoPlaylist_Usuario  FOREIGN KEY (IdUsuario)  REFERENCES Usuario (IdUsuario),
    CONSTRAINT FK_FavoritoPlaylist_Playlist FOREIGN KEY (IdPlaylist) REFERENCES Playlist (IdPlaylist)
);
GO

INSERT INTO Genero (Nome) VALUES
    ('Rock'), ('Pop'), ('Hip-hop'), ('Eletrônica'), ('Latina'), ('Country'), ('Outros');
GO

-- Usuários padrão para testes (somente ambiente de desenvolvimento)
--   admin@musichub.com   / Admin@123    -> Administrador
--   usuario@musichub.com / Usuario@123  -> Usuário comum
-- Senhas no formato do PasswordHasher do ASP.NET Core (V3: PBKDF2-HMACSHA512, 100.000 iterações)
INSERT INTO Usuario (Nome, Email, Senha) VALUES
    ('Administrador', 'admin@musichub.com',   'AQAAAAIAAYagAAAAEN3hJ1SSbCSpKG2qCL1MIt4jrSHb8mLWWBr0OQ1Bfw4Q8BqAzvknjx/SBujND3DMJg=='),
    ('Usuário Teste', 'usuario@musichub.com', 'AQAAAAIAAYagAAAAEP40FqgFmwF4cYxzFUPNbg+o5ggZdt6PYc+xH71gS3+0afb+E+QIp3sfN1JsU23rAw==');
GO

-- NivelAcesso e DataPromocao usam o valor padrão da tabela
INSERT INTO Administrador (IdUsuario)
SELECT IdUsuario FROM Usuario WHERE Email = 'admin@musichub.com';
GO
