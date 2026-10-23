CREATE TABLE Usuario (
    IdUsuario INT IDENTITY(1,1) PRIMARY KEY,
    Email VARCHAR(150) NOT NULL UNIQUE,
    Nome VARCHAR(50) NOT NULL,
    Senha VARCHAR(255) NOT NULL,
    DataCadastro DATETIME,
    CaminhoFoto VARCHAR(255),
    Excluido BIT
    
);
 GO

CREATE TABLE Administrador (
    IdAdmin INT IDENTITY(1,1) PRIMARY KEY,
    NivelAcesso INT NOT NULL,
    DataPromocao DATE NOT NULL
);
 
 GO

 CREATE TABLE Pasta(
    IdPasta INT IDENTITY(1,1) PRIMARY KEY,
      IdUsuario INT,
    NomePasta VARCHAR(100),
    DataCriacao DATETIME,
    Excluido BIT

    CONSTRAINT FK_Pasta_Usuario
    FOREIGN KEY (IdUsuario)
    REFERENCES Usuario (IdUsuario)
 );

 GO
 CREATE TABLE Playlist(
    IdPlaylist INT IDENTITY(1,1) PRIMARY KEY,
    IdUsuario INT,
    Nome VARCHAR(100),
    Descricao VARCHAR(255),
    DataCriacao DATETIME,
    CaminhoFoto VARCHAR(255),
    Publico BIT,
    Excluido BIT


    CONSTRAINT FK_Playlist_Usuario
    FOREIGN KEY (IdUsuario)
    REFERENCES Usuario (IdUsuario)
 );


 GO
 CREATE TABLE Artista(
    IdArtista INT IDENTITY(1,1) PRIMARY KEY,
  
    URLSpotify VARCHAR(255),
    Nome VARCHAR(50),
   
 );

 CREATE TABLE Album(
    IdAlbum INT IDENTITY(1,1) PRIMARY KEY,
    IdArtista INT,
  
    URLSpotify VARCHAR(255),
    Nome VARCHAR(50),

    
    CONSTRAINT FK_Album_Artista
    FOREIGN KEY (IdArtista)
    REFERENCES Artista (IdArtista)
   
 );

 GO
 CREATE TABLE Musica(
    IdMusica INT IDENTITY(1,1) PRIMARY KEY,
    IdAlbum INT,
  
    URLSpotify VARCHAR(255),
    Nome VARCHAR(50),

    
    CONSTRAINT FK_Musica_Album
    FOREIGN KEY (IdAlbum)
    REFERENCES Album (IdAlbum)
   
 );

 GO

CREATE TABLE FavoritoAlbum(
    IdUsuario INT,
    IdAlbum INT,
    PRIMARY KEY (IdUsuario, IdAlbum),
    FOREIGN KEY (IdUsuario) REFERENCES Usuario(IdUsuario),
    FOREIGN KEY (IdAlbum) REFERENCES Album(IdAlbum)
)
GO;

CREATE TABLE FavoritoArtista(
    IdUsuario INT,
    IdArtista INT,
    PRIMARY KEY (IdUsuario, IdArtista),
    FOREIGN KEY (IdUsuario) REFERENCES Usuario(IdUsuario),
    FOREIGN KEY (IdArtista) REFERENCES Artista(IdArtista)
)
GO;

CREATE TABLE FavoritoMusica(
    IdUsuario INT,
    IdMusica INT,
    PRIMARY KEY (IdUsuario, IdMusica),
    FOREIGN KEY (IdUsuario) REFERENCES Usuario(IdUsuario),
    FOREIGN KEY (IdMusica) REFERENCES Musica(IdMusica)
)
GO;

CREATE TABLE FavoritoPlaylist(
    IdUsuario INT,
    IdPlaylist INT,
    PRIMARY KEY (IdUsuario, IdPlaylist),
    FOREIGN KEY (IdUsuario) REFERENCES Usuario(IdUsuario),
    FOREIGN KEY (IdPlaylist) REFERENCES Playlist(IdPlaylist)
)
GO;

CREATE TABLE PastaPlaylist(
    IdPasta INT,
    IdPlaylist INT,
    PRIMARY KEY (IdPasta, IdPlaylist),
    FOREIGN KEY (IdPasta) REFERENCES Pasta(IdPasta),
    FOREIGN KEY (IdPlaylist) REFERENCES Playlist(IdPlaylist)
)
GO;

CREATE TABLE PlaylistMusica(
    IdPlaylist INT,
    IdMusica INT,
    PRIMARY KEY (IdMusica, IdPlaylist),
    FOREIGN KEY (IdMusica) REFERENCES Musica(IdMusica),
    FOREIGN KEY (IdPlaylist) REFERENCES Playlist(IdPlaylist)
)
GO;

CREATE TABLE ArtistaMusica(
    IdArtista INT,
    IdMusica INT,
    PRIMARY KEY (IdArtista, IdMusica),
    FOREIGN KEY (IdArtista) REFERENCES Artista(IdArtista),
    FOREIGN KEY (IdMusica) REFERENCES Musica(IdMusica)
)
GO;