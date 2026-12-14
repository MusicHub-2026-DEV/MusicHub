/* =====================================================================
   MusicHub - Carga do catálogo (artistas, álbuns e músicas)
   Rodar DEPOIS do CriacaoTabelas.sql, com o banco MusicHub já criado.

   - Dados reais do Spotify (nome, faixas, duração, explícito, data, IDs).
   - Fotos e capas são links do CDN do Spotify (i.scdn.co): não precisa
     subir imagem nenhuma, só ter internet na hora de abrir o site.
   - Pode rodar mais de uma vez: o que já existe (mesmo SpotifyId) é pulado.
   ===================================================================== */

USE MusicHub;
GO

SET NOCOUNT ON;
GO

/* ------------------------------ ARTISTAS ------------------------------ */

INSERT INTO Artista (Nome, CaminhoFoto, SpotifyId)
SELECT 'Daft Punk', 'https://i.scdn.co/image/ab6761610000e5ebd3aa7cc0e419b6c459b08e8e', '4tZwfgrHOc3mvqYlEYSvVi'
WHERE NOT EXISTS (SELECT 1 FROM Artista WHERE SpotifyId = '4tZwfgrHOc3mvqYlEYSvVi');

INSERT INTO Artista (Nome, CaminhoFoto, SpotifyId)
SELECT 'Avicii', 'https://i.scdn.co/image/ab6761610000e5ebae07171f989fb39736674113', '1vCWHaC5f2uS3yhpwWbIA6'
WHERE NOT EXISTS (SELECT 1 FROM Artista WHERE SpotifyId = '1vCWHaC5f2uS3yhpwWbIA6');

INSERT INTO Artista (Nome, CaminhoFoto, SpotifyId)
SELECT 'The Weeknd', 'https://i.scdn.co/image/ab6761610000e5ebc1719ac9e6a75c1c25835018', '1Xyo4u8uXC1ZmMpatF05PJ'
WHERE NOT EXISTS (SELECT 1 FROM Artista WHERE SpotifyId = '1Xyo4u8uXC1ZmMpatF05PJ');

INSERT INTO Artista (Nome, CaminhoFoto, SpotifyId)
SELECT 'Dua Lipa', 'https://i.scdn.co/image/ab6761610000e5eb0c68f6c95232e716f0abee8d', '6M2wZ9GZgrQXHCFfjv46we'
WHERE NOT EXISTS (SELECT 1 FROM Artista WHERE SpotifyId = '6M2wZ9GZgrQXHCFfjv46we');

INSERT INTO Artista (Nome, CaminhoFoto, SpotifyId)
SELECT 'Billie Eilish', 'https://i.scdn.co/image/ab6761610000e5eb4a21b4760d2ecb7b0dcdc8da', '6qqNVTkY8uBg9cP3Jd7DAH'
WHERE NOT EXISTS (SELECT 1 FROM Artista WHERE SpotifyId = '6qqNVTkY8uBg9cP3Jd7DAH');

INSERT INTO Artista (Nome, CaminhoFoto, SpotifyId)
SELECT 'Harry Styles', 'https://i.scdn.co/image/ab6761610000e5ebe309f8c3056a59f20d0968ca', '6KImCVD70vtIoJWnq6nGn3'
WHERE NOT EXISTS (SELECT 1 FROM Artista WHERE SpotifyId = '6KImCVD70vtIoJWnq6nGn3');

INSERT INTO Artista (Nome, CaminhoFoto, SpotifyId)
SELECT 'Ed Sheeran', 'https://i.scdn.co/image/ab6761610000e5ebd55c95ad400aed87da52daec', '6eUKZXaKkcviH0Ku9w2n3V'
WHERE NOT EXISTS (SELECT 1 FROM Artista WHERE SpotifyId = '6eUKZXaKkcviH0Ku9w2n3V');

INSERT INTO Artista (Nome, CaminhoFoto, SpotifyId)
SELECT 'Michael Jackson', 'https://i.scdn.co/image/ab6761610000e5eb997cc9a4aec335d46c9481fd', '3fMbdgg4jU18AjLCKBhRSm'
WHERE NOT EXISTS (SELECT 1 FROM Artista WHERE SpotifyId = '3fMbdgg4jU18AjLCKBhRSm');

INSERT INTO Artista (Nome, CaminhoFoto, SpotifyId)
SELECT 'Bruno Mars', 'https://i.scdn.co/image/ab6761610000e5ebc7688aad1bf03986934d7e26', '0du5cEVh5yTK9QJze8zA0C'
WHERE NOT EXISTS (SELECT 1 FROM Artista WHERE SpotifyId = '0du5cEVh5yTK9QJze8zA0C');

INSERT INTO Artista (Nome, CaminhoFoto, SpotifyId)
SELECT 'Kendrick Lamar', 'https://i.scdn.co/image/ab6761610000e5eb39ba6dcd4355c03de0b50918', '2YZyLoL8N0Wb9xBt1NhZWg'
WHERE NOT EXISTS (SELECT 1 FROM Artista WHERE SpotifyId = '2YZyLoL8N0Wb9xBt1NhZWg');

INSERT INTO Artista (Nome, CaminhoFoto, SpotifyId)
SELECT 'Drake', 'https://i.scdn.co/image/ab6761610000e5eb4293385d324db8558179afd9', '3TVXtAsR1Inumwj472S9r4'
WHERE NOT EXISTS (SELECT 1 FROM Artista WHERE SpotifyId = '3TVXtAsR1Inumwj472S9r4');

INSERT INTO Artista (Nome, CaminhoFoto, SpotifyId)
SELECT 'Travis Scott', 'https://i.scdn.co/image/ab6761610000e5eb19c2790744c792d05570bb71', '0Y5tJX1MQlPlqiwlOH1tJY'
WHERE NOT EXISTS (SELECT 1 FROM Artista WHERE SpotifyId = '0Y5tJX1MQlPlqiwlOH1tJY');

INSERT INTO Artista (Nome, CaminhoFoto, SpotifyId)
SELECT 'Post Malone', 'https://i.scdn.co/image/ab6761610000e5ebe17c0aa1714a03d62b5ce4e0', '246dkjvS1zLTtiykXe5h60'
WHERE NOT EXISTS (SELECT 1 FROM Artista WHERE SpotifyId = '246dkjvS1zLTtiykXe5h60');

INSERT INTO Artista (Nome, CaminhoFoto, SpotifyId)
SELECT 'Eminem', 'https://i.scdn.co/image/ab6761610000e5eba00b11c129b27a88fc72f36b', '7dGJo4pcD2V6oG8kP0tJRR'
WHERE NOT EXISTS (SELECT 1 FROM Artista WHERE SpotifyId = '7dGJo4pcD2V6oG8kP0tJRR');

INSERT INTO Artista (Nome, CaminhoFoto, SpotifyId)
SELECT 'Queen', 'https://i.scdn.co/image/ab6761610000e5eb73e4d22612ac8d944b5789b4', '1dfeR4HaWDbWqFHLkxsg1d'
WHERE NOT EXISTS (SELECT 1 FROM Artista WHERE SpotifyId = '1dfeR4HaWDbWqFHLkxsg1d');

INSERT INTO Artista (Nome, CaminhoFoto, SpotifyId)
SELECT 'Nirvana', 'https://i.scdn.co/image/e797ad36d56c3fc8fa06c6fe91263a15bf8391b8', '6olE6TJLqED3rqDCT0FyPh'
WHERE NOT EXISTS (SELECT 1 FROM Artista WHERE SpotifyId = '6olE6TJLqED3rqDCT0FyPh');

INSERT INTO Artista (Nome, CaminhoFoto, SpotifyId)
SELECT 'Arctic Monkeys', 'https://i.scdn.co/image/ab6761610000e5eb7da39dea0a72f581535fb11f', '7Ln80lUS6He07XvHI8qqHH'
WHERE NOT EXISTS (SELECT 1 FROM Artista WHERE SpotifyId = '7Ln80lUS6He07XvHI8qqHH');

INSERT INTO Artista (Nome, CaminhoFoto, SpotifyId)
SELECT 'Linkin Park', 'https://i.scdn.co/image/ab6761610000e5eb527d95dabbe8b8b527e8136f', '6XyY86QOPPrYVGvF9ch6wz'
WHERE NOT EXISTS (SELECT 1 FROM Artista WHERE SpotifyId = '6XyY86QOPPrYVGvF9ch6wz');

INSERT INTO Artista (Nome, CaminhoFoto, SpotifyId)
SELECT 'AC/DC', 'https://i.scdn.co/image/ab6761610000e5ebc4c77549095c86acb4e77b37', '711MCceyCBcFnzjGY4Q7Un'
WHERE NOT EXISTS (SELECT 1 FROM Artista WHERE SpotifyId = '711MCceyCBcFnzjGY4Q7Un');

INSERT INTO Artista (Nome, CaminhoFoto, SpotifyId)
SELECT 'Fleetwood Mac', 'https://i.scdn.co/image/ab6761610000e5ebc8752dd511cda8c31e9daee8', '08GQAI4eElDnROBrJRGE0X'
WHERE NOT EXISTS (SELECT 1 FROM Artista WHERE SpotifyId = '08GQAI4eElDnROBrJRGE0X');

INSERT INTO Artista (Nome, CaminhoFoto, SpotifyId)
SELECT 'The Beatles', 'https://i.scdn.co/image/ab6761610000e5eb357fdaf56c64a36a36741538', '3WrFJ7ztbogyGnTHbHJFl2'
WHERE NOT EXISTS (SELECT 1 FROM Artista WHERE SpotifyId = '3WrFJ7ztbogyGnTHbHJFl2');

INSERT INTO Artista (Nome, CaminhoFoto, SpotifyId)
SELECT 'Pink Floyd', 'https://i.scdn.co/image/ab6761610000e5ebc424aa2c2ffe2c2a1b1f4837', '0k17h0D3J5VfsdmQ1iZtE9'
WHERE NOT EXISTS (SELECT 1 FROM Artista WHERE SpotifyId = '0k17h0D3J5VfsdmQ1iZtE9');

INSERT INTO Artista (Nome, CaminhoFoto, SpotifyId)
SELECT 'Coldplay', 'https://i.scdn.co/image/ab6761610000e5eb1ba8fc5f5c73e7e9313cc6eb', '4gzpq5DPGxSnKTe4SA8HAU'
WHERE NOT EXISTS (SELECT 1 FROM Artista WHERE SpotifyId = '4gzpq5DPGxSnKTe4SA8HAU');

INSERT INTO Artista (Nome, CaminhoFoto, SpotifyId)
SELECT 'Bad Bunny', 'https://i.scdn.co/image/ab6761610000e5eb81f47f44084e0a09b5f0fa13', '4q3ewBCX7sLwd24euuV69X'
WHERE NOT EXISTS (SELECT 1 FROM Artista WHERE SpotifyId = '4q3ewBCX7sLwd24euuV69X');

INSERT INTO Artista (Nome, CaminhoFoto, SpotifyId)
SELECT 'Kacey Musgraves', 'https://i.scdn.co/image/ab6761610000e5eb81a4837fda8c9e356bfb6252', '70kkdajctXSbqSMJbQO424'
WHERE NOT EXISTS (SELECT 1 FROM Artista WHERE SpotifyId = '70kkdajctXSbqSMJbQO424');

INSERT INTO Artista (Nome, CaminhoFoto, SpotifyId)
SELECT 'Lady Gaga', 'https://i.scdn.co/image/ab6761610000e5ebaadc18cac8d48124357c38e6', '1HY2Jd0NmPuamShAr6KMms'
WHERE NOT EXISTS (SELECT 1 FROM Artista WHERE SpotifyId = '1HY2Jd0NmPuamShAr6KMms');
GO

/* ------------------------------- ÁLBUNS ------------------------------- */

INSERT INTO Album (IdGenero, Nome, Tipo, DataLancamento, CaminhoCapa, SpotifyId, Lancado)
SELECT g.IdGenero, 'Random Access Memories', 'Album', '2013-05-20', 'https://i.scdn.co/image/ab67616d0000b2739b9b36b0e22870b9f542d937', '4m2880jivSbbyEGAKfITCa', 1
FROM Genero g WHERE g.Nome = 'Eletrônica' AND NOT EXISTS (SELECT 1 FROM Album WHERE SpotifyId = '4m2880jivSbbyEGAKfITCa');

INSERT INTO Album (IdGenero, Nome, Tipo, DataLancamento, CaminhoCapa, SpotifyId, Lancado)
SELECT g.IdGenero, 'True', 'Album', '2013-09-16', 'https://i.scdn.co/image/ab67616d0000b273e14f11f796cef9f9a82691a7', '2H6i2CrWgXE1HookLu8Au0', 1
FROM Genero g WHERE g.Nome = 'Eletrônica' AND NOT EXISTS (SELECT 1 FROM Album WHERE SpotifyId = '2H6i2CrWgXE1HookLu8Au0');

INSERT INTO Album (IdGenero, Nome, Tipo, DataLancamento, CaminhoCapa, SpotifyId, Lancado)
SELECT g.IdGenero, 'After Hours', 'Album', '2020-03-20', 'https://i.scdn.co/image/ab67616d0000b2738863bc11d2aa12b54f5aeb36', '4yP0hdKOZPNshxUOjY0cZj', 1
FROM Genero g WHERE g.Nome = 'Pop' AND NOT EXISTS (SELECT 1 FROM Album WHERE SpotifyId = '4yP0hdKOZPNshxUOjY0cZj');

INSERT INTO Album (IdGenero, Nome, Tipo, DataLancamento, CaminhoCapa, SpotifyId, Lancado)
SELECT g.IdGenero, 'Starboy', 'Album', '2016-11-25', 'https://i.scdn.co/image/ab67616d0000b2734718e2b124f79258be7bc452', '2ODvWsOgouMbaA5xf0RkJe', 1
FROM Genero g WHERE g.Nome = 'Pop' AND NOT EXISTS (SELECT 1 FROM Album WHERE SpotifyId = '2ODvWsOgouMbaA5xf0RkJe');

INSERT INTO Album (IdGenero, Nome, Tipo, DataLancamento, CaminhoCapa, SpotifyId, Lancado)
SELECT g.IdGenero, 'Future Nostalgia', 'Album', '2020-03-27', 'https://i.scdn.co/image/ab67616d0000b273c88bae7846e62a8ba59ee0bd', '7fJJK56U9fHixgO0HQkhtI', 1
FROM Genero g WHERE g.Nome = 'Pop' AND NOT EXISTS (SELECT 1 FROM Album WHERE SpotifyId = '7fJJK56U9fHixgO0HQkhtI');

INSERT INTO Album (IdGenero, Nome, Tipo, DataLancamento, CaminhoCapa, SpotifyId, Lancado)
SELECT g.IdGenero, 'WHEN WE ALL FALL ASLEEP, WHERE DO WE GO?', 'Album', '2019-03-29', 'https://i.scdn.co/image/ab67616d0000b27350a3147b4edd7701a876c6ce', '0S0KGZnfBGSIssfF54WSJh', 1
FROM Genero g WHERE g.Nome = 'Pop' AND NOT EXISTS (SELECT 1 FROM Album WHERE SpotifyId = '0S0KGZnfBGSIssfF54WSJh');

INSERT INTO Album (IdGenero, Nome, Tipo, DataLancamento, CaminhoCapa, SpotifyId, Lancado)
SELECT g.IdGenero, 'Harry''s House', 'Album', '2022-05-20', 'https://i.scdn.co/image/ab67616d0000b27382ce362511fb3d9dda6578ee', '5r36AJ6VOJtp00oxSkBZ5h', 1
FROM Genero g WHERE g.Nome = 'Pop' AND NOT EXISTS (SELECT 1 FROM Album WHERE SpotifyId = '5r36AJ6VOJtp00oxSkBZ5h');

INSERT INTO Album (IdGenero, Nome, Tipo, DataLancamento, CaminhoCapa, SpotifyId, Lancado)
SELECT g.IdGenero, '÷ (Deluxe)', 'Album', '2017-03-03', 'https://i.scdn.co/image/ab67616d0000b273ba5db46f4b838ef6027e6f96', '3T4tUhGYeRNVUGevb0wThu', 1
FROM Genero g WHERE g.Nome = 'Pop' AND NOT EXISTS (SELECT 1 FROM Album WHERE SpotifyId = '3T4tUhGYeRNVUGevb0wThu');

INSERT INTO Album (IdGenero, Nome, Tipo, DataLancamento, CaminhoCapa, SpotifyId, Lancado)
SELECT g.IdGenero, 'Thriller', 'Album', '1982-11-30', 'https://i.scdn.co/image/ab67616d0000b27332a7d87248d1b75463483df5', '2ANVost0y2y52ema1E9xAZ', 1
FROM Genero g WHERE g.Nome = 'Pop' AND NOT EXISTS (SELECT 1 FROM Album WHERE SpotifyId = '2ANVost0y2y52ema1E9xAZ');

INSERT INTO Album (IdGenero, Nome, Tipo, DataLancamento, CaminhoCapa, SpotifyId, Lancado)
SELECT g.IdGenero, '24K Magic', 'Album', '2016-11-18', 'https://i.scdn.co/image/ab67616d0000b273232711f7d66a1e19e89e28c5', '4PgleR09JVnm3zY1fW3XBA', 1
FROM Genero g WHERE g.Nome = 'Pop' AND NOT EXISTS (SELECT 1 FROM Album WHERE SpotifyId = '4PgleR09JVnm3zY1fW3XBA');

INSERT INTO Album (IdGenero, Nome, Tipo, DataLancamento, CaminhoCapa, SpotifyId, Lancado)
SELECT g.IdGenero, 'DAMN.', 'Album', '2017-04-14', 'https://i.scdn.co/image/ab67616d0000b2738b52c6b9bc4e43d873869699', '4eLPsYPBmXABThSJ821sqY', 1
FROM Genero g WHERE g.Nome = 'Hip-hop' AND NOT EXISTS (SELECT 1 FROM Album WHERE SpotifyId = '4eLPsYPBmXABThSJ821sqY');

INSERT INTO Album (IdGenero, Nome, Tipo, DataLancamento, CaminhoCapa, SpotifyId, Lancado)
SELECT g.IdGenero, 'Scorpion', 'Album', '2018-06-29', 'https://i.scdn.co/image/ab67616d0000b273f907de96b9a4fbc04accc0d5', '1ATL5GLyefJaxhQzSPVrLX', 1
FROM Genero g WHERE g.Nome = 'Hip-hop' AND NOT EXISTS (SELECT 1 FROM Album WHERE SpotifyId = '1ATL5GLyefJaxhQzSPVrLX');

INSERT INTO Album (IdGenero, Nome, Tipo, DataLancamento, CaminhoCapa, SpotifyId, Lancado)
SELECT g.IdGenero, 'ASTROWORLD', 'Album', '2018-08-03', 'https://i.scdn.co/image/ab67616d0000b273daec894c14c0ca42d76eeb32', '41GuZcammIkupMPKH2OJ6I', 1
FROM Genero g WHERE g.Nome = 'Hip-hop' AND NOT EXISTS (SELECT 1 FROM Album WHERE SpotifyId = '41GuZcammIkupMPKH2OJ6I');

INSERT INTO Album (IdGenero, Nome, Tipo, DataLancamento, CaminhoCapa, SpotifyId, Lancado)
SELECT g.IdGenero, 'beerbongs & bentleys', 'Album', '2018-04-27', 'https://i.scdn.co/image/ab67616d0000b273b1c4b76e23414c9f20242268', '6trNtQUgC8cgbWcqoMYkOR', 1
FROM Genero g WHERE g.Nome = 'Hip-hop' AND NOT EXISTS (SELECT 1 FROM Album WHERE SpotifyId = '6trNtQUgC8cgbWcqoMYkOR');

INSERT INTO Album (IdGenero, Nome, Tipo, DataLancamento, CaminhoCapa, SpotifyId, Lancado)
SELECT g.IdGenero, 'The Marshall Mathers LP', 'Album', '2000-05-23', 'https://i.scdn.co/image/ab67616d0000b273dbb3dd82da45b7d7f31b1b42', '6t7956yu5zYf5A829XRiHC', 1
FROM Genero g WHERE g.Nome = 'Hip-hop' AND NOT EXISTS (SELECT 1 FROM Album WHERE SpotifyId = '6t7956yu5zYf5A829XRiHC');

INSERT INTO Album (IdGenero, Nome, Tipo, DataLancamento, CaminhoCapa, SpotifyId, Lancado)
SELECT g.IdGenero, 'A Night At The Opera (2011 Remaster)', 'Album', '1975-11-21', 'https://i.scdn.co/image/ab67616d0000b273e319baafd16e84f0408af2a0', '1GbtB4zTqAsyfZEsm1RZfx', 1
FROM Genero g WHERE g.Nome = 'Rock' AND NOT EXISTS (SELECT 1 FROM Album WHERE SpotifyId = '1GbtB4zTqAsyfZEsm1RZfx');

INSERT INTO Album (IdGenero, Nome, Tipo, DataLancamento, CaminhoCapa, SpotifyId, Lancado)
SELECT g.IdGenero, 'Nevermind (Remastered)', 'Album', '1991-09-26', 'https://i.scdn.co/image/ab67616d0000b273fbc71c99f9c1296c56dd51b6', '2UJcKiJxNryhL050F5Z1Fk', 1
FROM Genero g WHERE g.Nome = 'Rock' AND NOT EXISTS (SELECT 1 FROM Album WHERE SpotifyId = '2UJcKiJxNryhL050F5Z1Fk');

INSERT INTO Album (IdGenero, Nome, Tipo, DataLancamento, CaminhoCapa, SpotifyId, Lancado)
SELECT g.IdGenero, 'AM', 'Album', '2013-09-09', 'https://i.scdn.co/image/ab67616d0000b2734ae1c4c5c45aabe565499163', '78bpIziExqiI9qztvNFlQu', 1
FROM Genero g WHERE g.Nome = 'Rock' AND NOT EXISTS (SELECT 1 FROM Album WHERE SpotifyId = '78bpIziExqiI9qztvNFlQu');

INSERT INTO Album (IdGenero, Nome, Tipo, DataLancamento, CaminhoCapa, SpotifyId, Lancado)
SELECT g.IdGenero, 'Hybrid Theory (Bonus Edition)', 'Album', '2000-10-24', 'https://i.scdn.co/image/ab67616d0000b273e2f039481babe23658fc719a', '6hPkbAV3ZXpGZBGUvL6jVM', 1
FROM Genero g WHERE g.Nome = 'Rock' AND NOT EXISTS (SELECT 1 FROM Album WHERE SpotifyId = '6hPkbAV3ZXpGZBGUvL6jVM');

INSERT INTO Album (IdGenero, Nome, Tipo, DataLancamento, CaminhoCapa, SpotifyId, Lancado)
SELECT g.IdGenero, 'Back In Black', 'Album', '1980-07-25', 'https://i.scdn.co/image/ab67616d0000b273ff191d7fbdb5a13eaf84132b', '6mUdeDZCsExyJLMdAfDuwh', 1
FROM Genero g WHERE g.Nome = 'Rock' AND NOT EXISTS (SELECT 1 FROM Album WHERE SpotifyId = '6mUdeDZCsExyJLMdAfDuwh');

INSERT INTO Album (IdGenero, Nome, Tipo, DataLancamento, CaminhoCapa, SpotifyId, Lancado)
SELECT g.IdGenero, 'Rumours', 'Album', '1977-02-04', 'https://i.scdn.co/image/ab67616d0000b27357df7ce0eac715cf70e519a7', '1bt6q2SruMsBtcerNVtpZB', 1
FROM Genero g WHERE g.Nome = 'Rock' AND NOT EXISTS (SELECT 1 FROM Album WHERE SpotifyId = '1bt6q2SruMsBtcerNVtpZB');

INSERT INTO Album (IdGenero, Nome, Tipo, DataLancamento, CaminhoCapa, SpotifyId, Lancado)
SELECT g.IdGenero, 'Abbey Road (Remastered 2009)', 'Album', '1969-09-26', 'https://i.scdn.co/image/ab67616d0000b273dc30583ba717007b00cceb25', '0ETFjACtuP2ADo6LFhL6HN', 1
FROM Genero g WHERE g.Nome = 'Rock' AND NOT EXISTS (SELECT 1 FROM Album WHERE SpotifyId = '0ETFjACtuP2ADo6LFhL6HN');

INSERT INTO Album (IdGenero, Nome, Tipo, DataLancamento, CaminhoCapa, SpotifyId, Lancado)
SELECT g.IdGenero, 'The Dark Side of the Moon', 'Album', '1973-03-01', 'https://i.scdn.co/image/ab67616d0000b273db216ca805faf5fe35df4ee6', '4LH4d3cOWNNsVw41Gqt2kv', 1
FROM Genero g WHERE g.Nome = 'Rock' AND NOT EXISTS (SELECT 1 FROM Album WHERE SpotifyId = '4LH4d3cOWNNsVw41Gqt2kv');

INSERT INTO Album (IdGenero, Nome, Tipo, DataLancamento, CaminhoCapa, SpotifyId, Lancado)
SELECT g.IdGenero, 'Viva La Vida or Death and All His Friends', 'Album', '2008-06-06', 'https://i.scdn.co/image/ab67616d0000b273e21cc1db05580b6f2d2a3b6e', '1CEODgTmTwLyabvwd7HBty', 1
FROM Genero g WHERE g.Nome = 'Rock' AND NOT EXISTS (SELECT 1 FROM Album WHERE SpotifyId = '1CEODgTmTwLyabvwd7HBty');

INSERT INTO Album (IdGenero, Nome, Tipo, DataLancamento, CaminhoCapa, SpotifyId, Lancado)
SELECT g.IdGenero, 'Un Verano Sin Ti', 'Album', '2022-05-06', 'https://i.scdn.co/image/ab67616d0000b27349d694203245f241a1bcaa72', '3RQQmkQEvNCY4prGKE6oc5', 1
FROM Genero g WHERE g.Nome = 'Latina' AND NOT EXISTS (SELECT 1 FROM Album WHERE SpotifyId = '3RQQmkQEvNCY4prGKE6oc5');

INSERT INTO Album (IdGenero, Nome, Tipo, DataLancamento, CaminhoCapa, SpotifyId, Lancado)
SELECT g.IdGenero, 'YHLQMDLG', 'Album', '2020-02-29', 'https://i.scdn.co/image/ab67616d0000b273548f7ec52da7313de0c5e4a0', '5lJqux7orBlA1QzyiBGti1', 1
FROM Genero g WHERE g.Nome = 'Latina' AND NOT EXISTS (SELECT 1 FROM Album WHERE SpotifyId = '5lJqux7orBlA1QzyiBGti1');

INSERT INTO Album (IdGenero, Nome, Tipo, DataLancamento, CaminhoCapa, SpotifyId, Lancado)
SELECT g.IdGenero, 'Golden Hour', 'Album', '2018-03-30', 'https://i.scdn.co/image/ab67616d0000b2732e35d25eb7288830d5540484', '7f6xPqyaolTiziKf5R5Z0c', 1
FROM Genero g WHERE g.Nome = 'Country' AND NOT EXISTS (SELECT 1 FROM Album WHERE SpotifyId = '7f6xPqyaolTiziKf5R5Z0c');

INSERT INTO Album (IdGenero, Nome, Tipo, DataLancamento, CaminhoCapa, SpotifyId, Lancado)
SELECT g.IdGenero, 'The Fame', 'Album', '2008-01-01', 'https://i.scdn.co/image/ab67616d0000b273e691217483df8798445c82e2', '1qwlxZTNLe1jq3b0iidlue', 1
FROM Genero g WHERE g.Nome = 'Pop' AND NOT EXISTS (SELECT 1 FROM Album WHERE SpotifyId = '1qwlxZTNLe1jq3b0iidlue');
GO

/* ------------------------- ÁLBUM x ARTISTA (N:N) ------------------------ */

INSERT INTO AlbumArtista (IdAlbum, IdArtista)
SELECT al.IdAlbum, ar.IdArtista FROM Album al, Artista ar
WHERE al.SpotifyId = '4m2880jivSbbyEGAKfITCa' AND ar.SpotifyId = '4tZwfgrHOc3mvqYlEYSvVi'
  AND NOT EXISTS (SELECT 1 FROM AlbumArtista x WHERE x.IdAlbum = al.IdAlbum AND x.IdArtista = ar.IdArtista);

INSERT INTO AlbumArtista (IdAlbum, IdArtista)
SELECT al.IdAlbum, ar.IdArtista FROM Album al, Artista ar
WHERE al.SpotifyId = '2H6i2CrWgXE1HookLu8Au0' AND ar.SpotifyId = '1vCWHaC5f2uS3yhpwWbIA6'
  AND NOT EXISTS (SELECT 1 FROM AlbumArtista x WHERE x.IdAlbum = al.IdAlbum AND x.IdArtista = ar.IdArtista);

INSERT INTO AlbumArtista (IdAlbum, IdArtista)
SELECT al.IdAlbum, ar.IdArtista FROM Album al, Artista ar
WHERE al.SpotifyId = '4yP0hdKOZPNshxUOjY0cZj' AND ar.SpotifyId = '1Xyo4u8uXC1ZmMpatF05PJ'
  AND NOT EXISTS (SELECT 1 FROM AlbumArtista x WHERE x.IdAlbum = al.IdAlbum AND x.IdArtista = ar.IdArtista);

INSERT INTO AlbumArtista (IdAlbum, IdArtista)
SELECT al.IdAlbum, ar.IdArtista FROM Album al, Artista ar
WHERE al.SpotifyId = '2ODvWsOgouMbaA5xf0RkJe' AND ar.SpotifyId = '1Xyo4u8uXC1ZmMpatF05PJ'
  AND NOT EXISTS (SELECT 1 FROM AlbumArtista x WHERE x.IdAlbum = al.IdAlbum AND x.IdArtista = ar.IdArtista);

INSERT INTO AlbumArtista (IdAlbum, IdArtista)
SELECT al.IdAlbum, ar.IdArtista FROM Album al, Artista ar
WHERE al.SpotifyId = '7fJJK56U9fHixgO0HQkhtI' AND ar.SpotifyId = '6M2wZ9GZgrQXHCFfjv46we'
  AND NOT EXISTS (SELECT 1 FROM AlbumArtista x WHERE x.IdAlbum = al.IdAlbum AND x.IdArtista = ar.IdArtista);

INSERT INTO AlbumArtista (IdAlbum, IdArtista)
SELECT al.IdAlbum, ar.IdArtista FROM Album al, Artista ar
WHERE al.SpotifyId = '0S0KGZnfBGSIssfF54WSJh' AND ar.SpotifyId = '6qqNVTkY8uBg9cP3Jd7DAH'
  AND NOT EXISTS (SELECT 1 FROM AlbumArtista x WHERE x.IdAlbum = al.IdAlbum AND x.IdArtista = ar.IdArtista);

INSERT INTO AlbumArtista (IdAlbum, IdArtista)
SELECT al.IdAlbum, ar.IdArtista FROM Album al, Artista ar
WHERE al.SpotifyId = '5r36AJ6VOJtp00oxSkBZ5h' AND ar.SpotifyId = '6KImCVD70vtIoJWnq6nGn3'
  AND NOT EXISTS (SELECT 1 FROM AlbumArtista x WHERE x.IdAlbum = al.IdAlbum AND x.IdArtista = ar.IdArtista);

INSERT INTO AlbumArtista (IdAlbum, IdArtista)
SELECT al.IdAlbum, ar.IdArtista FROM Album al, Artista ar
WHERE al.SpotifyId = '3T4tUhGYeRNVUGevb0wThu' AND ar.SpotifyId = '6eUKZXaKkcviH0Ku9w2n3V'
  AND NOT EXISTS (SELECT 1 FROM AlbumArtista x WHERE x.IdAlbum = al.IdAlbum AND x.IdArtista = ar.IdArtista);

INSERT INTO AlbumArtista (IdAlbum, IdArtista)
SELECT al.IdAlbum, ar.IdArtista FROM Album al, Artista ar
WHERE al.SpotifyId = '2ANVost0y2y52ema1E9xAZ' AND ar.SpotifyId = '3fMbdgg4jU18AjLCKBhRSm'
  AND NOT EXISTS (SELECT 1 FROM AlbumArtista x WHERE x.IdAlbum = al.IdAlbum AND x.IdArtista = ar.IdArtista);

INSERT INTO AlbumArtista (IdAlbum, IdArtista)
SELECT al.IdAlbum, ar.IdArtista FROM Album al, Artista ar
WHERE al.SpotifyId = '4PgleR09JVnm3zY1fW3XBA' AND ar.SpotifyId = '0du5cEVh5yTK9QJze8zA0C'
  AND NOT EXISTS (SELECT 1 FROM AlbumArtista x WHERE x.IdAlbum = al.IdAlbum AND x.IdArtista = ar.IdArtista);

INSERT INTO AlbumArtista (IdAlbum, IdArtista)
SELECT al.IdAlbum, ar.IdArtista FROM Album al, Artista ar
WHERE al.SpotifyId = '4eLPsYPBmXABThSJ821sqY' AND ar.SpotifyId = '2YZyLoL8N0Wb9xBt1NhZWg'
  AND NOT EXISTS (SELECT 1 FROM AlbumArtista x WHERE x.IdAlbum = al.IdAlbum AND x.IdArtista = ar.IdArtista);

INSERT INTO AlbumArtista (IdAlbum, IdArtista)
SELECT al.IdAlbum, ar.IdArtista FROM Album al, Artista ar
WHERE al.SpotifyId = '1ATL5GLyefJaxhQzSPVrLX' AND ar.SpotifyId = '3TVXtAsR1Inumwj472S9r4'
  AND NOT EXISTS (SELECT 1 FROM AlbumArtista x WHERE x.IdAlbum = al.IdAlbum AND x.IdArtista = ar.IdArtista);

INSERT INTO AlbumArtista (IdAlbum, IdArtista)
SELECT al.IdAlbum, ar.IdArtista FROM Album al, Artista ar
WHERE al.SpotifyId = '41GuZcammIkupMPKH2OJ6I' AND ar.SpotifyId = '0Y5tJX1MQlPlqiwlOH1tJY'
  AND NOT EXISTS (SELECT 1 FROM AlbumArtista x WHERE x.IdAlbum = al.IdAlbum AND x.IdArtista = ar.IdArtista);

INSERT INTO AlbumArtista (IdAlbum, IdArtista)
SELECT al.IdAlbum, ar.IdArtista FROM Album al, Artista ar
WHERE al.SpotifyId = '6trNtQUgC8cgbWcqoMYkOR' AND ar.SpotifyId = '246dkjvS1zLTtiykXe5h60'
  AND NOT EXISTS (SELECT 1 FROM AlbumArtista x WHERE x.IdAlbum = al.IdAlbum AND x.IdArtista = ar.IdArtista);

INSERT INTO AlbumArtista (IdAlbum, IdArtista)
SELECT al.IdAlbum, ar.IdArtista FROM Album al, Artista ar
WHERE al.SpotifyId = '6t7956yu5zYf5A829XRiHC' AND ar.SpotifyId = '7dGJo4pcD2V6oG8kP0tJRR'
  AND NOT EXISTS (SELECT 1 FROM AlbumArtista x WHERE x.IdAlbum = al.IdAlbum AND x.IdArtista = ar.IdArtista);

INSERT INTO AlbumArtista (IdAlbum, IdArtista)
SELECT al.IdAlbum, ar.IdArtista FROM Album al, Artista ar
WHERE al.SpotifyId = '1GbtB4zTqAsyfZEsm1RZfx' AND ar.SpotifyId = '1dfeR4HaWDbWqFHLkxsg1d'
  AND NOT EXISTS (SELECT 1 FROM AlbumArtista x WHERE x.IdAlbum = al.IdAlbum AND x.IdArtista = ar.IdArtista);

INSERT INTO AlbumArtista (IdAlbum, IdArtista)
SELECT al.IdAlbum, ar.IdArtista FROM Album al, Artista ar
WHERE al.SpotifyId = '2UJcKiJxNryhL050F5Z1Fk' AND ar.SpotifyId = '6olE6TJLqED3rqDCT0FyPh'
  AND NOT EXISTS (SELECT 1 FROM AlbumArtista x WHERE x.IdAlbum = al.IdAlbum AND x.IdArtista = ar.IdArtista);

INSERT INTO AlbumArtista (IdAlbum, IdArtista)
SELECT al.IdAlbum, ar.IdArtista FROM Album al, Artista ar
WHERE al.SpotifyId = '78bpIziExqiI9qztvNFlQu' AND ar.SpotifyId = '7Ln80lUS6He07XvHI8qqHH'
  AND NOT EXISTS (SELECT 1 FROM AlbumArtista x WHERE x.IdAlbum = al.IdAlbum AND x.IdArtista = ar.IdArtista);

INSERT INTO AlbumArtista (IdAlbum, IdArtista)
SELECT al.IdAlbum, ar.IdArtista FROM Album al, Artista ar
WHERE al.SpotifyId = '6hPkbAV3ZXpGZBGUvL6jVM' AND ar.SpotifyId = '6XyY86QOPPrYVGvF9ch6wz'
  AND NOT EXISTS (SELECT 1 FROM AlbumArtista x WHERE x.IdAlbum = al.IdAlbum AND x.IdArtista = ar.IdArtista);

INSERT INTO AlbumArtista (IdAlbum, IdArtista)
SELECT al.IdAlbum, ar.IdArtista FROM Album al, Artista ar
WHERE al.SpotifyId = '6mUdeDZCsExyJLMdAfDuwh' AND ar.SpotifyId = '711MCceyCBcFnzjGY4Q7Un'
  AND NOT EXISTS (SELECT 1 FROM AlbumArtista x WHERE x.IdAlbum = al.IdAlbum AND x.IdArtista = ar.IdArtista);

INSERT INTO AlbumArtista (IdAlbum, IdArtista)
SELECT al.IdAlbum, ar.IdArtista FROM Album al, Artista ar
WHERE al.SpotifyId = '1bt6q2SruMsBtcerNVtpZB' AND ar.SpotifyId = '08GQAI4eElDnROBrJRGE0X'
  AND NOT EXISTS (SELECT 1 FROM AlbumArtista x WHERE x.IdAlbum = al.IdAlbum AND x.IdArtista = ar.IdArtista);

INSERT INTO AlbumArtista (IdAlbum, IdArtista)
SELECT al.IdAlbum, ar.IdArtista FROM Album al, Artista ar
WHERE al.SpotifyId = '0ETFjACtuP2ADo6LFhL6HN' AND ar.SpotifyId = '3WrFJ7ztbogyGnTHbHJFl2'
  AND NOT EXISTS (SELECT 1 FROM AlbumArtista x WHERE x.IdAlbum = al.IdAlbum AND x.IdArtista = ar.IdArtista);

INSERT INTO AlbumArtista (IdAlbum, IdArtista)
SELECT al.IdAlbum, ar.IdArtista FROM Album al, Artista ar
WHERE al.SpotifyId = '4LH4d3cOWNNsVw41Gqt2kv' AND ar.SpotifyId = '0k17h0D3J5VfsdmQ1iZtE9'
  AND NOT EXISTS (SELECT 1 FROM AlbumArtista x WHERE x.IdAlbum = al.IdAlbum AND x.IdArtista = ar.IdArtista);

INSERT INTO AlbumArtista (IdAlbum, IdArtista)
SELECT al.IdAlbum, ar.IdArtista FROM Album al, Artista ar
WHERE al.SpotifyId = '1CEODgTmTwLyabvwd7HBty' AND ar.SpotifyId = '4gzpq5DPGxSnKTe4SA8HAU'
  AND NOT EXISTS (SELECT 1 FROM AlbumArtista x WHERE x.IdAlbum = al.IdAlbum AND x.IdArtista = ar.IdArtista);

INSERT INTO AlbumArtista (IdAlbum, IdArtista)
SELECT al.IdAlbum, ar.IdArtista FROM Album al, Artista ar
WHERE al.SpotifyId = '3RQQmkQEvNCY4prGKE6oc5' AND ar.SpotifyId = '4q3ewBCX7sLwd24euuV69X'
  AND NOT EXISTS (SELECT 1 FROM AlbumArtista x WHERE x.IdAlbum = al.IdAlbum AND x.IdArtista = ar.IdArtista);

INSERT INTO AlbumArtista (IdAlbum, IdArtista)
SELECT al.IdAlbum, ar.IdArtista FROM Album al, Artista ar
WHERE al.SpotifyId = '5lJqux7orBlA1QzyiBGti1' AND ar.SpotifyId = '4q3ewBCX7sLwd24euuV69X'
  AND NOT EXISTS (SELECT 1 FROM AlbumArtista x WHERE x.IdAlbum = al.IdAlbum AND x.IdArtista = ar.IdArtista);

INSERT INTO AlbumArtista (IdAlbum, IdArtista)
SELECT al.IdAlbum, ar.IdArtista FROM Album al, Artista ar
WHERE al.SpotifyId = '7f6xPqyaolTiziKf5R5Z0c' AND ar.SpotifyId = '70kkdajctXSbqSMJbQO424'
  AND NOT EXISTS (SELECT 1 FROM AlbumArtista x WHERE x.IdAlbum = al.IdAlbum AND x.IdArtista = ar.IdArtista);

INSERT INTO AlbumArtista (IdAlbum, IdArtista)
SELECT al.IdAlbum, ar.IdArtista FROM Album al, Artista ar
WHERE al.SpotifyId = '1qwlxZTNLe1jq3b0iidlue' AND ar.SpotifyId = '1HY2Jd0NmPuamShAr6KMms'
  AND NOT EXISTS (SELECT 1 FROM AlbumArtista x WHERE x.IdAlbum = al.IdAlbum AND x.IdArtista = ar.IdArtista);
GO

/* ------------------------------- MÚSICAS ------------------------------- */

-- Random Access Memories (Daft Punk)
INSERT INTO Musica (IdAlbum, Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
SELECT al.IdAlbum, v.Nome, v.NumeroFaixa, v.Duracao, v.Explicito, v.SpotifyId
FROM (VALUES
    ('Give Life Back to Music', 1, 275, 0, '0dEIca2nhcxDUV8C5QkPYb'),
    ('The Game of Love', 2, 322, 0, '3ctALmweZBapfBdFiIVpji'),
    ('Giorgio by Moroder', 3, 545, 0, '0oks4FnzhNp5QPTZtoet7c'),
    ('Within', 4, 229, 0, '7Bxv0WL7UC6WwQpk9TzdMJ'),
    ('Instant Crush (feat. Julian Casablancas)', 5, 338, 0, '2cGxRwrMyEAp8dEbuZaVv6'),
    ('Lose Yourself to Dance (feat. Pharrell Williams)', 6, 354, 0, '5CMjjywI0eZMixPeqNd75R'),
    ('Touch (feat. Paul Williams)', 7, 499, 0, '7oaEjLP2dTJLJsITbAxTOz'),
    ('Get Lucky (feat. Pharrell Williams and Nile Rodgers)', 8, 370, 0, '69kOkLUCkxIZYexIgSG8rq'),
    ('Beyond', 9, 290, 0, '0k1xMUwn9sb7bZiqdT9ygx'),
    ('Motherboard', 10, 342, 0, '79koEJRtKOOGJ0VSAF3FMk'),
    ('Fragments of Time (feat. Todd Edwards)', 11, 280, 0, '0IedgQjjJ8Ad4B3UDQ5Lyn'),
    ('Doin'' it Right (feat. Panda Bear)', 12, 251, 0, '36c4JohayB9qd64eidQMBi'),
    ('Contact', 13, 384, 0, '2KHRENHQzTIQ001nlP9Gdc')
) AS v (Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
JOIN Album al ON al.SpotifyId = '4m2880jivSbbyEGAKfITCa'
WHERE NOT EXISTS (SELECT 1 FROM Musica m WHERE m.SpotifyId = v.SpotifyId);

GO

-- True (Avicii)
INSERT INTO Musica (IdAlbum, Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
SELECT al.IdAlbum, v.Nome, v.NumeroFaixa, v.Duracao, v.Explicito, v.SpotifyId
FROM (VALUES
    ('Wake Me Up', 1, 247, 0, '0nrRP2bk19rLc0orkWPQk2'),
    ('You Make Me', 2, 233, 0, '52RK8UVEDgUAgpecOpTQM3'),
    ('Hey Brother', 3, 255, 0, '4lhqb6JvbHId48OUJGwymk'),
    ('Addicted To You', 4, 148, 0, '4eDYMhIin1pSLIG96f1aD0'),
    ('Dear Boy', 5, 479, 0, '4yTeQK2XThWYeEW8D72XmU'),
    ('Liar Liar', 6, 239, 0, '0b4PmGxMzWWx7NMrLJwFRR'),
    ('Shame On Me', 7, 253, 1, '13bHItq1R7F0k0mVZ4PUG8'),
    ('Lay Me Down', 8, 300, 0, '6ekvzkGg31TOQhHIFEd55x'),
    ('Hope There''s Someone', 9, 381, 0, '6x2knRcsrzp9O9bmJjtY7V'),
    ('Heart Upon My Sleeve', 10, 283, 0, '6BO5udfgxk73rgdlbwBQh8')
) AS v (Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
JOIN Album al ON al.SpotifyId = '2H6i2CrWgXE1HookLu8Au0'
WHERE NOT EXISTS (SELECT 1 FROM Musica m WHERE m.SpotifyId = v.SpotifyId);

GO

-- After Hours (The Weeknd)
INSERT INTO Musica (IdAlbum, Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
SELECT al.IdAlbum, v.Nome, v.NumeroFaixa, v.Duracao, v.Explicito, v.SpotifyId
FROM (VALUES
    ('Alone Again', 1, 250, 1, '6b5P51m8xx2XA6U7sdNZ5E'),
    ('Too Late', 2, 240, 1, '2K9Ovn1o2bTGqbsABGC6m3'),
    ('Hardest To Love', 3, 211, 1, '6kWxIqQDsKFYCJGbU4AjCX'),
    ('Scared To Live', 4, 191, 1, '4BGZF4oLbTL0pWm7C18pbv'),
    ('Snowchild', 5, 247, 1, '3WlbeuhfRSqU7ylK2Ui5U7'),
    ('Escape From LA', 6, 356, 1, '1sOW4PuG5X3Ie3EXUhAopJ'),
    ('Heartless', 7, 198, 1, '6bnF93Rx87YqUBLSgjiMU8'),
    ('Faith', 8, 283, 1, '3orEOtd8CPL8GFlpRpKuoE'),
    ('Blinding Lights', 9, 200, 0, '0VjIjW4GlUZAMYd2vXMi3b'),
    ('In Your Eyes', 10, 238, 1, '7szuecWAPwGoV1e5vGu8tl'),
    ('Save Your Tears', 11, 216, 1, '5QO79kh1waicV47BqGRL3g'),
    ('Repeat After Me (Interlude)', 12, 196, 1, '40U8d12pC5UHqmHwXjHjjl'),
    ('After Hours', 13, 361, 0, '2p8IUWQDrpjuFltbdgLOag'),
    ('Until I Bleed Out', 14, 190, 1, '2BcnxwxBuar5wjCaLqm5N3')
) AS v (Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
JOIN Album al ON al.SpotifyId = '4yP0hdKOZPNshxUOjY0cZj'
WHERE NOT EXISTS (SELECT 1 FROM Musica m WHERE m.SpotifyId = v.SpotifyId);

GO

-- Starboy (The Weeknd)
INSERT INTO Musica (IdAlbum, Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
SELECT al.IdAlbum, v.Nome, v.NumeroFaixa, v.Duracao, v.Explicito, v.SpotifyId
FROM (VALUES
    ('Starboy', 1, 230, 1, '7MXVkk9YMctZqd1Srtv4MB'),
    ('Party Monster', 2, 249, 1, '4F7A0DXBrmUAkp32uenhZt'),
    ('False Alarm', 3, 220, 0, '4oeaIftdpT3JuZLcCkKmVE'),
    ('Reminder', 4, 219, 1, '37F0uwRSrdzkBiuj0D5UHI'),
    ('Rockin’', 5, 233, 1, '36YCdzT57us0LhDmCYtrNE'),
    ('Secrets', 6, 266, 0, '00NAQYOP4AmWR549nnYJZu'),
    ('True Colors', 7, 206, 0, '1oGdVdYjeQvojGKDddxLQQ'),
    ('Stargirl Interlude', 8, 112, 0, '4EDijkJdHBZZ0GwJ12iTAj'),
    ('Sidewalks', 9, 231, 1, '4h90qkbnW1Qq6pBhoPvwko'),
    ('Six Feet Under', 10, 238, 1, '4mU5iXHeLgbR94siF7p1sY'),
    ('Love To Lay', 11, 223, 0, '27BgDmciSjoxTG0almHTpZ'),
    ('A Lonely Night', 12, 220, 0, '0ifooM33X1iBxVYyOkSbXW'),
    ('Attention', 13, 198, 1, '6pDVjCUA3B1vg9waKutAsv'),
    ('Ordinary Life', 14, 222, 0, '15k2nBQJ0teDmPZHrOXL2N'),
    ('Nothing Without You', 15, 199, 0, '57qiTKh8bVX0VtfUNTQqhw'),
    ('All I Know', 16, 321, 1, '0NWqNXBJTpXbkI5rPWNy3p'),
    ('Die For You', 17, 260, 0, '2Ch7LmS7r2Gy2kc64wv3Bz'),
    ('I Feel It Coming', 18, 269, 0, '3dhjNA0jGA8vHBQ1VdD6vV')
) AS v (Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
JOIN Album al ON al.SpotifyId = '2ODvWsOgouMbaA5xf0RkJe'
WHERE NOT EXISTS (SELECT 1 FROM Musica m WHERE m.SpotifyId = v.SpotifyId);

GO

-- Future Nostalgia (Dua Lipa)
INSERT INTO Musica (IdAlbum, Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
SELECT al.IdAlbum, v.Nome, v.NumeroFaixa, v.Duracao, v.Explicito, v.SpotifyId
FROM (VALUES
    ('Future Nostalgia', 1, 185, 0, '6zrJLhslleCHby0wbUnvVy'),
    ('Don''t Start Now', 2, 183, 0, '3PfIrDoz19wz7qK7tYeu62'),
    ('Cool', 3, 210, 0, '2nMOodYNHBAQ3Kc1QNimZU'),
    ('Physical', 4, 194, 0, '3AzjcOeAmA57TIOr9zF1ZW'),
    ('Levitating', 5, 204, 0, '39LLxExYz6ewLAcYrzQQyP'),
    ('Pretty Please', 6, 195, 1, '6DXZiYUbrYgrVIhfX3U9Z2'),
    ('Hallucinate', 7, 209, 0, '1nYeVF5vIBxMxfPoL0SIWg'),
    ('Love Again', 8, 258, 0, '4rPkN1FMzQyFNP9cLUGIIB'),
    ('Break My Heart', 9, 222, 0, '017PF4Q3l4DBUiWoXk4OWT'),
    ('Good In Bed', 10, 219, 1, '6uAFJ75WDAoAPyCWJAtvks'),
    ('Boys Will Be Boys', 11, 166, 0, '0vQcyuMEfRBd21ojZ62N2L')
) AS v (Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
JOIN Album al ON al.SpotifyId = '7fJJK56U9fHixgO0HQkhtI'
WHERE NOT EXISTS (SELECT 1 FROM Musica m WHERE m.SpotifyId = v.SpotifyId);

GO

-- WHEN WE ALL FALL ASLEEP, WHERE DO WE GO? (Billie Eilish)
INSERT INTO Musica (IdAlbum, Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
SELECT al.IdAlbum, v.Nome, v.NumeroFaixa, v.Duracao, v.Explicito, v.SpotifyId
FROM (VALUES
    ('!!!!!!!', 1, 14, 0, '0rQtoQXQfwpDW0c7Fw1NeM'),
    ('bad guy', 2, 194, 0, '2Fxmhks0bxGSBdJ92vM42m'),
    ('xanny', 3, 244, 0, '4QIo4oxwzzafcBWkKjDpXY'),
    ('you should see me in a crown', 4, 181, 0, '3XF5xLJHOQQRbWya6hBp7d'),
    ('all the good girls go to hell', 5, 169, 0, '6IRdLKIyS4p7XNiP8r6rsx'),
    ('wish you were gay', 6, 222, 0, '3Fj47GNK2kUF0uaEDgXLaD'),
    ('when the party''s over', 7, 196, 0, '43zdsphuZLzwA9k4DJhU0I'),
    ('8', 8, 173, 0, '6X29iaaazwho3ab7GNue5r'),
    ('my strange addiction', 9, 180, 0, '3Tc57t9l2O8FwQZtQOvPXK'),
    ('bury a friend', 10, 193, 0, '4SSnFejRGlZikf02HLewEF'),
    ('ilomilo', 11, 156, 0, '7qEKqBCD2vE5vIBsrUitpD'),
    ('listen before i go', 12, 243, 0, '0tMSssfxAL2oV8Vri0mFHE'),
    ('i love you', 13, 292, 0, '6CcJMwBtXByIz4zQLzFkKc'),
    ('goodbye', 14, 119, 0, '3LgWsmilsrWXiPYQFRD0T7')
) AS v (Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
JOIN Album al ON al.SpotifyId = '0S0KGZnfBGSIssfF54WSJh'
WHERE NOT EXISTS (SELECT 1 FROM Musica m WHERE m.SpotifyId = v.SpotifyId);

GO

-- Harry's House (Harry Styles)
INSERT INTO Musica (IdAlbum, Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
SELECT al.IdAlbum, v.Nome, v.NumeroFaixa, v.Duracao, v.Explicito, v.SpotifyId
FROM (VALUES
    ('Music For a Sushi Restaurant', 1, 194, 0, '5LYMamLv12UPbemOaTPyeV'),
    ('Late Night Talking', 2, 178, 0, '1qEmFfgcLObUfQm0j1W2CK'),
    ('Grapejuice', 3, 192, 0, '4j6kId9QIqhoXvqHKgSKa0'),
    ('As It Was', 4, 167, 0, '4Dvkj6JhhA12EX05fT7y2e'),
    ('Daylight', 5, 165, 0, '51Zw1cKDgkad0CXv23HCMU'),
    ('Little Freak', 6, 202, 0, '3i058E8uxTsYqJ5NWZzqSj'),
    ('Matilda', 7, 246, 0, '6uvh0In7u1Xn4HgxOfAn8O'),
    ('Cinema', 8, 244, 0, '35TyJIMR3xRouUuo2sjS6v'),
    ('Daydreaming', 9, 187, 0, '69w5X6uTrOaWM32IetSzvO'),
    ('Keep Driving', 10, 140, 0, '2NcQic8JxdjAlAHuNbOIRE'),
    ('Satellite', 11, 219, 0, '0rzaRSujxA0bKyjJl6vHYq'),
    ('Boyfriends', 12, 195, 0, '6qj02zSeEJGWZ4c0dn5QzJ'),
    ('Love Of My Life', 13, 192, 0, '1mw0RgNXIpYRyyCdBQbLgA')
) AS v (Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
JOIN Album al ON al.SpotifyId = '5r36AJ6VOJtp00oxSkBZ5h'
WHERE NOT EXISTS (SELECT 1 FROM Musica m WHERE m.SpotifyId = v.SpotifyId);

GO

-- ÷ (Deluxe) (Ed Sheeran)
INSERT INTO Musica (IdAlbum, Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
SELECT al.IdAlbum, v.Nome, v.NumeroFaixa, v.Duracao, v.Explicito, v.SpotifyId
FROM (VALUES
    ('Eraser', 1, 227, 0, '7oolFzHipTMg2nL7shhdz2'),
    ('Castle on the Hill', 2, 261, 0, '6PCUP3dWmTjcTtXY02oFdT'),
    ('Dive', 3, 238, 0, '51ChrwmUPDJvedPQnIU8Ls'),
    ('Shape of You', 4, 234, 0, '7qiZfU4dY1lWllzX7mPBI3'),
    ('Perfect', 5, 263, 0, '0tgVpDi06FyKpA1z0VMD4v'),
    ('Galway Girl', 6, 171, 0, '0afhq8XCExXpqazXczTSve'),
    ('Happier', 7, 208, 0, '2RttW7RAu5nOAfq6YFvApB'),
    ('New Man', 8, 189, 0, '5HDPtsnyb3maFmPL8LLUTG'),
    ('Hearts Don''t Break Around Here', 9, 248, 0, '2dfHh7ECGxfNqZTQno09Vk'),
    ('What Do I Know?', 10, 237, 0, '2pJZ1v8HezrAoZ0Fhzby92'),
    ('How Would You Feel (Paean)', 11, 281, 0, '6PJ8FF6UR8FZXfEvpHkIVN'),
    ('Supermarket Flowers', 12, 221, 0, '4VuS959DSpr82t3qBqCrWG'),
    ('Barcelona', 13, 191, 0, '3Lfiu5sZ4M4B6JaKMBc0FU'),
    ('Bibia Be Ye Ye', 14, 177, 0, '6SznMYPQJHzr3IwsAHLId2'),
    ('Nancy Mulligan', 15, 180, 0, '35QZaWQRkmnAVqBF1TLCxQ'),
    ('Save Myself', 16, 247, 0, '6TIU9Ehmi6dMzZK73Ym4yj')
) AS v (Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
JOIN Album al ON al.SpotifyId = '3T4tUhGYeRNVUGevb0wThu'
WHERE NOT EXISTS (SELECT 1 FROM Musica m WHERE m.SpotifyId = v.SpotifyId);

GO

-- Thriller (Michael Jackson)
INSERT INTO Musica (IdAlbum, Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
SELECT al.IdAlbum, v.Nome, v.NumeroFaixa, v.Duracao, v.Explicito, v.SpotifyId
FROM (VALUES
    ('Wanna Be Startin'' Somethin''', 1, 363, 0, '1hu2s7qkm5bo03eODpRQO3'),
    ('Baby Be Mine', 2, 260, 0, '6XYbMGvtl6tlPoGWaiH7EY'),
    ('The Girl Is Mine (with Paul McCartney)', 3, 222, 0, '4IT6vDuKprKl6jyVndlY8V'),
    ('Thriller', 4, 359, 0, '2LlQb7Uoj1kKyGhlkBf9aC'),
    ('Beat It', 5, 258, 0, '3BovdzfaX4jb5KFQwoPfAw'),
    ('Billie Jean', 6, 294, 0, '7J1uxwnxfQLu4APicE5Rnj'),
    ('Human Nature', 7, 246, 0, '4cgjA7B4fJBHyB9Ya2bu0t'),
    ('P.Y.T. (Pretty Young Thing)', 8, 238, 0, '1CgmY8fVN7kstVDZmsdM5k'),
    ('The Lady in My Life', 9, 298, 0, '07L1pzoVerhRSSaDGZHrKy')
) AS v (Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
JOIN Album al ON al.SpotifyId = '2ANVost0y2y52ema1E9xAZ'
WHERE NOT EXISTS (SELECT 1 FROM Musica m WHERE m.SpotifyId = v.SpotifyId);

GO

-- 24K Magic (Bruno Mars)
INSERT INTO Musica (IdAlbum, Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
SELECT al.IdAlbum, v.Nome, v.NumeroFaixa, v.Duracao, v.Explicito, v.SpotifyId
FROM (VALUES
    ('24K Magic', 1, 226, 0, '6b8Be6ljOzmkOmFslEb23P'),
    ('Chunky', 2, 187, 0, '0mBKv9DkYfQHjdMcw2jdyI'),
    ('Perm', 3, 210, 0, '1I6pKIyaBp4OebTGLJpCCC'),
    ('That''s What I Like', 4, 207, 0, '0KKkJNfGyhkQ5aFogxQAPU'),
    ('Versace on the Floor', 5, 261, 0, '0kN8xEmgMW9mh7UmDYHlJP'),
    ('Straight up & Down', 6, 198, 0, '2mrZYZGmPFV3QOyYPZ1zsn'),
    ('Calling All My Lovelies', 7, 250, 0, '6ObpR8ek44tvWefQRcSo8K'),
    ('Finesse', 8, 191, 0, '5XMkENs3GfeRza8MfVAhjK'),
    ('Too Good to Say Goodbye', 9, 282, 0, '0B0tYbVp7pDQAqKDhgMeaL')
) AS v (Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
JOIN Album al ON al.SpotifyId = '4PgleR09JVnm3zY1fW3XBA'
WHERE NOT EXISTS (SELECT 1 FROM Musica m WHERE m.SpotifyId = v.SpotifyId);

GO

-- DAMN. (Kendrick Lamar)
INSERT INTO Musica (IdAlbum, Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
SELECT al.IdAlbum, v.Nome, v.NumeroFaixa, v.Duracao, v.Explicito, v.SpotifyId
FROM (VALUES
    ('BLOOD.', 1, 118, 1, '1n4jwRVXdkK2U34nBDUKKT'),
    ('DNA.', 2, 186, 1, '6HZILIRieu8S0iqY8kIKhj'),
    ('YAH.', 3, 160, 1, '4BHSjbYylfOH5WAGusDyni'),
    ('ELEMENT.', 4, 209, 1, '1EaKU4dMbesXXd3BrLCtYG'),
    ('FEEL.', 5, 215, 1, '2LTlO3NuNVN70lp2ZbVswF'),
    ('LOYALTY. FEAT. RIHANNA.', 6, 227, 1, '6SwRhMLwNqEi6alNPVG00n'),
    ('PRIDE.', 7, 275, 1, '6IZvVAP7VPPnsGX6bvgkqg'),
    ('HUMBLE.', 8, 177, 1, '7KXjTSCq5nL1LoYtL7XAwS'),
    ('LUST.', 9, 308, 1, '06FCvd7rrRcF3DdvWH5Isp'),
    ('LOVE. FEAT. ZACARI.', 10, 213, 0, '6PGoSes0D9eUDeeAafB2As'),
    ('XXX. FEAT. U2.', 11, 254, 1, '4iYRa2btalAzPZoSYfROqF'),
    ('FEAR.', 12, 461, 1, '23luOrEVHMfoX0AhfbQuS6'),
    ('GOD.', 13, 249, 1, '5p3NP9mQblDsVJLdfNZJ3I'),
    ('DUCKWORTH.', 14, 249, 1, '0y9uTzK9cNKSAEHnpeRG8C')
) AS v (Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
JOIN Album al ON al.SpotifyId = '4eLPsYPBmXABThSJ821sqY'
WHERE NOT EXISTS (SELECT 1 FROM Musica m WHERE m.SpotifyId = v.SpotifyId);

GO

-- Scorpion (Drake)
INSERT INTO Musica (IdAlbum, Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
SELECT al.IdAlbum, v.Nome, v.NumeroFaixa, v.Duracao, v.Explicito, v.SpotifyId
FROM (VALUES
    ('Survival', 1, 136, 1, '2yg9UN4eo5eMVJ7OB4RWj3'),
    ('Nonstop', 2, 239, 1, '0TlLq3lA83rQOYtrqBqSct'),
    ('Elevate', 3, 185, 1, '3szf2z1Cy1QMrtHrbn8rz9'),
    ('Emotionless', 4, 302, 1, '5Psnhdkyanjpgc2P8A5TSM'),
    ('God''s Plan', 5, 199, 1, '6DCZcSspjsKoFjzjrWoCdn'),
    ('I''m Upset', 6, 214, 1, '3qN5qMTKyEEmiTZD38BNTT'),
    ('8 Out Of 10', 7, 196, 1, '0zqy3ss4CwD6u4QPksS0nI'),
    ('Mob Ties', 8, 205, 1, '7rC5Pl8rQSX4myONQHYPBK'),
    ('Can’t Take A Joke', 9, 164, 1, '1dUHF4RyMmMTveJ0Rby6Xm'),
    ('Sandra’s Rose', 10, 216, 1, '6cblRiEGDRNZgowcm951R3'),
    ('Talk Up (feat. Jay-Z)', 11, 223, 1, '4ksuI04WMvUnJbHQjgs3L5'),
    ('Is There More', 12, 227, 1, '1Tnw0ItH1Macok8gblnPPd'),
    ('Peak', 1, 206, 1, '11L064movtyopGdLiX4sVg'),
    ('Summer Games', 2, 248, 0, '4HG1YiGBseVKzjyKcmAJen'),
    ('Jaded', 3, 262, 1, '4c2xt1trwYZpMqPWY35Xi9'),
    ('Nice For What', 4, 211, 1, '3CA9pLiwRIGtUBiMjbZmRw'),
    ('Finesse', 5, 182, 0, '2WP8G2pdddDmnh1xbfKBOI'),
    ('Ratchet Happy Birthday', 6, 207, 1, '4SUwJA3eUVNHExxMPEUhQe'),
    ('That’s How You Feel', 7, 158, 1, '41a7dZcq30Ss5kPMayWRV0'),
    ('Blue Tint', 8, 163, 1, '4n1bdaKwynQndm47x5HqWX'),
    ('In My Feelings', 9, 218, 1, '2G7V7zsVDxg1yRsu7Ew9RJ'),
    ('Don’t Matter To Me (with Michael Jackson)', 10, 246, 0, '6G8kHiVZ1jW7vHMPVRNZU0'),
    ('After Dark (feat. Static Major & Ty Dolla $ign)', 11, 290, 1, '3mvYQKm8h6M5K5h0nVPY9S'),
    ('Final Fantasy', 12, 220, 1, '44Du2IM1bGY7dicmLfXbUs'),
    ('March 14', 13, 310, 1, '09lmraDvzBT3pUQ2rUtJzK')
) AS v (Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
JOIN Album al ON al.SpotifyId = '1ATL5GLyefJaxhQzSPVrLX'
WHERE NOT EXISTS (SELECT 1 FROM Musica m WHERE m.SpotifyId = v.SpotifyId);

GO

-- ASTROWORLD (Travis Scott)
INSERT INTO Musica (IdAlbum, Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
SELECT al.IdAlbum, v.Nome, v.NumeroFaixa, v.Duracao, v.Explicito, v.SpotifyId
FROM (VALUES
    ('STARGAZING', 1, 271, 1, '7wBJfHzpfI3032CSD7CE2m'),
    ('CAROUSEL', 2, 180, 1, '7KZ5MMVgBVox9ycroB2UrI'),
    ('SICKO MODE', 3, 313, 1, '2xLMifQCjDGFmkHkpNLD9h'),
    ('R.I.P. SCREW', 4, 186, 1, '4SZepBIPDRwPaHIjAKwRDb'),
    ('STOP TRYING TO BE GOD', 5, 338, 1, '1xYpVRspgaLxdJLOTQkTjg'),
    ('NO BYSTANDERS', 6, 218, 1, '6OaVWaGfhXn70ZJfdVcabn'),
    ('SKELETONS', 7, 146, 1, '6NMtzpDQBTOfJwMzgMX0zl'),
    ('WAKE UP', 8, 232, 1, '20MuVazoNMv6xjKPnRFOxG'),
    ('5% TINT', 9, 196, 1, '11kDth1aKUEUMq9r1pqyds'),
    ('NC-17', 10, 157, 1, '6BJbOXDlgVAXSaq6wYFYT2'),
    ('ASTROTHUNDER', 11, 143, 1, '4MXhiYIRDMGAuvZc5IFTwC'),
    ('YOSEMITE', 12, 150, 0, '7lAK3oHbfEnvUQWosrMMpR'),
    ('CAN''T SAY', 13, 198, 1, '27a1mYSG5tYg7dmEjWBcmL'),
    ('WHO? WHAT!', 14, 177, 1, '4KYS9GK68yeuUJ8vJfPxrq'),
    ('BUTTERFLY EFFECT', 15, 191, 0, '2cYqizR4lgvp4Qu6IQ3qGN'),
    ('HOUSTONFORNICATION', 16, 218, 1, '58TaFP5j5i9swOf584yon2'),
    ('COFFEE BEAN', 17, 209, 1, '6vnfObZ4Ys70SBAtti1xZ9')
) AS v (Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
JOIN Album al ON al.SpotifyId = '41GuZcammIkupMPKH2OJ6I'
WHERE NOT EXISTS (SELECT 1 FROM Musica m WHERE m.SpotifyId = v.SpotifyId);

GO

-- beerbongs & bentleys (Post Malone)
INSERT INTO Musica (IdAlbum, Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
SELECT al.IdAlbum, v.Nome, v.NumeroFaixa, v.Duracao, v.Explicito, v.SpotifyId
FROM (VALUES
    ('Paranoid', 1, 222, 0, '3fpVWegR6YOS1Yk5HSMYIq'),
    ('Spoil My Night (feat. Swae Lee)', 2, 195, 1, '5VuxWXbt7XENQCtE9TzpTv'),
    ('Rich & Sad', 3, 206, 1, '2VdT56BGpdqNHUgOe1j5vc'),
    ('Zack And Codeine', 4, 204, 1, '5lZZmityu9TAjNvSY6GLhR'),
    ('Takin'' Shots', 5, 217, 1, '5ffntNJnJOeFv7b7DCd0Bw'),
    ('rockstar (feat. 21 Savage)', 6, 218, 1, '0e7ipj03S05BNilyu5bRzt'),
    ('Over Now', 7, 247, 1, '09IOPhEh1OMe0HD9b36FJk'),
    ('Psycho (feat. Ty Dolla $ign)', 8, 221, 1, '3swc6WTsr7rl9DqQKQA55C'),
    ('Better Now', 9, 231, 1, '7dt6x5M1jzdTEt8oCbisTK'),
    ('Ball For Me (feat. Nicki Minaj)', 10, 206, 1, '6IaieqiCVvsNvEt6Y7yOFa'),
    ('Otherside', 11, 228, 1, '4qWCFTuNnmGNdY4egtb4ZY'),
    ('Stay', 12, 204, 1, '4H7WNRErSbONkM06blBoGc'),
    ('Blame It On Me', 13, 262, 0, '1ZemPoaj7LBj1RAQrb89EC'),
    ('Same Bitches (feat. G-Eazy & YG)', 14, 212, 1, '688QpQAwqsLdBR6lr13wK1'),
    ('Jonestown (Interlude)', 15, 112, 0, '0R6Jlsq25eZB3Wftpxi3oF'),
    ('92 Explorer', 16, 211, 1, '1D2L6MefbXon28PzIk9I3r'),
    ('Candy Paint', 17, 228, 1, '32lItqlMi4LBhb4k0BaSaC'),
    ('Sugar Wraith', 18, 228, 1, '0MrRAUcB8AZiB9ue2VOBYe')
) AS v (Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
JOIN Album al ON al.SpotifyId = '6trNtQUgC8cgbWcqoMYkOR'
WHERE NOT EXISTS (SELECT 1 FROM Musica m WHERE m.SpotifyId = v.SpotifyId);

GO

-- The Marshall Mathers LP (Eminem)
INSERT INTO Musica (IdAlbum, Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
SELECT al.IdAlbum, v.Nome, v.NumeroFaixa, v.Duracao, v.Explicito, v.SpotifyId
FROM (VALUES
    ('Public Service Announcement 2000', 1, 28, 1, '1WopKLOG4Kud0H1r3xrCfT'),
    ('Kill You', 2, 264, 1, '5eGEc27nnhtmcOh6RC890a'),
    ('Stan', 3, 404, 1, '3UmaczJpikHgJFyBTAJVoz'),
    ('Paul - Skit', 4, 11, 1, '2vDNkLviUQSxSxulGBFSqJ'),
    ('Who Knew', 5, 228, 1, '15joiMls8SpP1VtGivYh6i'),
    ('Steve Berman', 6, 54, 1, '0DaZU7iKgXMelfXCkCOgBK'),
    ('The Way I Am', 7, 290, 1, '23wfXwnsPZYe5A1xXRHb3J'),
    ('The Real Slim Shady', 8, 284, 1, '3yfqSUWxFvZELEM4PmlwIR'),
    ('Remember Me?', 9, 219, 1, '7996f9NZeypc4jqfc6hJUa'),
    ('I''m Back', 10, 310, 1, '3xVtc7PB4V3AqAfq4Iahli'),
    ('Marshall Mathers', 11, 321, 1, '3X4Oz9LjhhtgyOhVNlfoYa'),
    ('Ken Kaniff - Skit', 12, 62, 1, '4HsaoezrUA96qMzDK3ZWnq'),
    ('Drug Ballad', 13, 300, 1, '7tEoJKbYdIHBfn7tTIyjHW'),
    ('Amityville', 14, 255, 1, '0erTM8A9ro5kzcNc962jHd'),
    ('Bitch Please II', 15, 288, 1, '7lgvU7WnwcNZ8dbGUz8yhP'),
    ('Kim', 16, 378, 1, '20oenBXlmwIfK0F3fQIjhM'),
    ('Under The Influence', 17, 322, 1, '5H3B1WtZYGmyOYOXgQltKU'),
    ('Criminal', 18, 320, 1, '18ohWhzbMCynq5QJ68ifkW')
) AS v (Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
JOIN Album al ON al.SpotifyId = '6t7956yu5zYf5A829XRiHC'
WHERE NOT EXISTS (SELECT 1 FROM Musica m WHERE m.SpotifyId = v.SpotifyId);

GO

-- A Night At The Opera (2011 Remaster) (Queen)
INSERT INTO Musica (IdAlbum, Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
SELECT al.IdAlbum, v.Nome, v.NumeroFaixa, v.Duracao, v.Explicito, v.SpotifyId
FROM (VALUES
    ('Death On Two Legs (Dedicated To...) - Remastered 2011', 1, 224, 0, '1cN13ivH3D66m9DoW2Z7iU'),
    ('Lazing On A Sunday Afternoon - Remastered 2011', 2, 67, 0, '1DL2gvMBTCFmg2dREI9Lwp'),
    ('I''m In Love With My Car - Remastered 2011', 3, 185, 0, '253ewjP2R1LjKqA70mGdnk'),
    ('You''re My Best Friend - Remastered 2011', 4, 171, 0, '4vhVDkSx9RSb2k6mWFMYNI'),
    ('''39 - Remastered 2011', 5, 211, 0, '6aNP9GlBi3VHPXl7w3Qjr9'),
    ('Sweet Lady - Remastered 2011', 6, 242, 0, '0K4USWqV0DZZ5sffa3wxh0'),
    ('Seaside Rendezvous - Remastered 2011', 7, 134, 0, '0VU7avDE4OZ36oVmLPSEZA'),
    ('The Prophet''s Song - Remastered 2011', 8, 501, 0, '6C3wj5V8mqLYtYqgJCABZW'),
    ('Love Of My Life - Remastered 2011', 9, 217, 0, '2BlNyI35idBaI6BN6WGZeQ'),
    ('Good Company - Remastered 2011', 10, 203, 0, '5ajVHIX0J3vyUmPhqCBx9U'),
    ('Bohemian Rhapsody - Remastered 2011', 11, 354, 0, '4u7EnebtmKWzUH433cf5Qv'),
    ('God Save The Queen - Remastered 2011', 12, 75, 0, '2ISPUUp4pzssWuR2Ic09vR')
) AS v (Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
JOIN Album al ON al.SpotifyId = '1GbtB4zTqAsyfZEsm1RZfx'
WHERE NOT EXISTS (SELECT 1 FROM Musica m WHERE m.SpotifyId = v.SpotifyId);

GO

-- Nevermind (Remastered) (Nirvana)
INSERT INTO Musica (IdAlbum, Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
SELECT al.IdAlbum, v.Nome, v.NumeroFaixa, v.Duracao, v.Explicito, v.SpotifyId
FROM (VALUES
    ('Smells Like Teen Spirit', 1, 302, 0, '4CeeEOM32jQcH3eN9Q2dGj'),
    ('In Bloom', 2, 255, 0, '2mvffzYUJ9Ld9xhsF5DUjU'),
    ('Come As You Are', 3, 219, 0, '2RsAajgo0g7bMCHxwH3Sk0'),
    ('Breed', 4, 184, 0, '3PyPpABRA2bTGhNwPd66H6'),
    ('Lithium', 5, 257, 0, '5vHLwhxxlGzmClMcxRRFPr'),
    ('Polly', 6, 174, 0, '2SJ38LDlkNjwWSUq98r4Q5'),
    ('Territorial Pissings', 7, 143, 0, '6oZYLz0vZy8HhqwioRYtTp'),
    ('Drain You', 8, 224, 0, '0bTLGlCqwZXwJGWGE2Dywg'),
    ('Lounge Act', 9, 156, 1, '1o5jmMhhk2UZ9YP1X5fXfj'),
    ('Stay Away', 10, 211, 0, '0w7k0ZhHzkfEBsDmwp49xA'),
    ('On A Plain', 11, 194, 0, '2xIlEsioAFODKpsVgVNrrQ'),
    ('Something In The Way', 12, 232, 0, '4gHnSNHs8RyVukKoWdS99f'),
    ('Endless, Nameless', 13, 403, 0, '5KV9bNW1Ta4Z4PdHgu84TA')
) AS v (Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
JOIN Album al ON al.SpotifyId = '2UJcKiJxNryhL050F5Z1Fk'
WHERE NOT EXISTS (SELECT 1 FROM Musica m WHERE m.SpotifyId = v.SpotifyId);

GO

-- AM (Arctic Monkeys)
INSERT INTO Musica (IdAlbum, Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
SELECT al.IdAlbum, v.Nome, v.NumeroFaixa, v.Duracao, v.Explicito, v.SpotifyId
FROM (VALUES
    ('Do I Wanna Know?', 1, 272, 0, '5FVd6KXrgO9B3JPmC8OPst'),
    ('R U Mine?', 2, 202, 0, '2AT8iROs4FQueDv2c8q2KE'),
    ('One For The Road', 3, 206, 0, '6wNUBZNWFxdUGof6vkaykE'),
    ('Arabella', 4, 207, 0, '7nzsY8vlnKdvGOEE0rjAXZ'),
    ('I Want It All', 5, 185, 0, '1j9rezdE3YeC7yktZXC1em'),
    ('No. 1 Party Anthem', 6, 243, 0, '5TTGoX70AFrTvuEtqHK37S'),
    ('Mad Sounds', 7, 215, 0, '75n7mraeMycQOl2sDGYaTe'),
    ('Fireside', 8, 181, 0, '4atMrAadB7dS8xn9vfk9PQ'),
    ('Why''d You Only Call Me When You''re High?', 9, 161, 0, '086myS9r57YsLbJpU0TgK9'),
    ('Snap Out Of It', 10, 193, 0, '0NdTUS4UiNYCNn5FgVqKQY'),
    ('Knee Socks', 11, 258, 0, '2LGdO5MtFdyphi2EihANZG'),
    ('I Wanna Be Yours', 12, 184, 0, '5XeFesFbtLpXzIVDNQP22n')
) AS v (Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
JOIN Album al ON al.SpotifyId = '78bpIziExqiI9qztvNFlQu'
WHERE NOT EXISTS (SELECT 1 FROM Musica m WHERE m.SpotifyId = v.SpotifyId);

GO

-- Hybrid Theory (Bonus Edition) (Linkin Park)
INSERT INTO Musica (IdAlbum, Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
SELECT al.IdAlbum, v.Nome, v.NumeroFaixa, v.Duracao, v.Explicito, v.SpotifyId
FROM (VALUES
    ('Papercut', 1, 185, 0, '1Vej0qeQ3ioKwpI6FUbRv1'),
    ('One Step Closer', 2, 157, 0, '3K4HG9evC7dg3N0R9cYqk4'),
    ('With You', 3, 203, 0, '5uuXtfqM7Wp3idCxyHeOll'),
    ('Points of Authority', 4, 200, 0, '5egqKwgK5r5rvGD1LrtR7J'),
    ('Crawling', 5, 209, 0, '57BrRMwf9LrcmuOsyGilwr'),
    ('Runaway', 6, 184, 0, '6xtQ23d8GEXgcxyUKPtwc5'),
    ('By Myself', 7, 190, 0, '6UzeOH4bRPzKTo2wCXMZmC'),
    ('In the End', 8, 217, 0, '60a0Rd6pjrkxjPbaKzXjfq'),
    ('A Place for My Head', 9, 185, 0, '5rAxhWcgFng3s570sGO2F8'),
    ('Forgotten', 10, 194, 0, '7kxM3UJwN6rHAW5kwdlAHK'),
    ('Cure for the Itch', 11, 157, 0, '3rpnfXSECgapxeGeRgUYqy'),
    ('Pushing Me Away', 12, 191, 0, '1gAaRSN57UYVRI4eWRyAvP'),
    ('My December', 13, 261, 0, '0fxGA5lxrdYNYoE7yJxTNZ'),
    ('High Voltage', 14, 225, 0, '7GVqIMb6OdMY5mG7fUrtOq'),
    ('Papercut - Live at BBC1', 15, 190, 0, '5SDOPP5zCdggONUuYWiiTS')
) AS v (Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
JOIN Album al ON al.SpotifyId = '6hPkbAV3ZXpGZBGUvL6jVM'
WHERE NOT EXISTS (SELECT 1 FROM Musica m WHERE m.SpotifyId = v.SpotifyId);

GO

-- Back In Black (AC/DC)
INSERT INTO Musica (IdAlbum, Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
SELECT al.IdAlbum, v.Nome, v.NumeroFaixa, v.Duracao, v.Explicito, v.SpotifyId
FROM (VALUES
    ('Hells Bells', 1, 313, 0, '69QHm3pustz01CJRwdo20z'),
    ('Shoot to Thrill', 2, 318, 0, '0C80GCp0mMuBzLf3EAXqxv'),
    ('What Do You Do for Money Honey', 3, 216, 0, '6Th6ND8RQPywiyelecP5Lf'),
    ('Givin the Dog a Bone', 4, 212, 0, '6rAy2MsMUabbqu2VygrblP'),
    ('Let Me Put My Love Into You', 5, 256, 0, '5XeMsYb1rWxQL1bUUaZajn'),
    ('Back In Black', 6, 256, 0, '08mG3Y1vljYA6bvDt4Wqkj'),
    ('You Shook Me All Night Long', 7, 210, 0, '2SiXAy7TuUkycRVbbWDEpo'),
    ('Have a Drink on Me', 8, 239, 0, '4dDurgTN3eGyU0ghzFJ0T1'),
    ('Shake a Leg', 9, 246, 0, '2MCUmp0I98gsJBmey7DfZS'),
    ('Rock and Roll Ain''t Noise Pollution', 10, 256, 0, '6J17MkMmuzBiIOjRH6MOBZ')
) AS v (Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
JOIN Album al ON al.SpotifyId = '6mUdeDZCsExyJLMdAfDuwh'
WHERE NOT EXISTS (SELECT 1 FROM Musica m WHERE m.SpotifyId = v.SpotifyId);

GO

-- Rumours (Fleetwood Mac)
INSERT INTO Musica (IdAlbum, Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
SELECT al.IdAlbum, v.Nome, v.NumeroFaixa, v.Duracao, v.Explicito, v.SpotifyId
FROM (VALUES
    ('Second Hand News - 2004 Remaster', 1, 176, 0, '0hlniElQOr5tvSKBaSpAQi'),
    ('Dreams - 2004 Remaster', 2, 258, 0, '5TDZyWDfbQFQJabbPwImVY'),
    ('Never Going Back Again - 2004 Remaster', 3, 134, 0, '2TJqhMuTx2eMun7MMQVIFy'),
    ('Don''t Stop - 2004 Remaster', 4, 193, 0, '4bEb3KE4mSKlTFjtWJQBqO'),
    ('Go Your Own Way - 2004 Remaster', 5, 224, 0, '07GvNcU1WdyZJq3XxP0kZa'),
    ('Songbird - 2004 Remaster', 6, 201, 0, '2JoUtztTqCN4ZhmbRDGPIL'),
    ('The Chain - 2004 Remaster', 7, 270, 0, '7Dm3dV3WPNdTgxoNY7YFnc'),
    ('You Make Loving Fun - 2004 Remaster', 8, 214, 0, '28H3wOEKsaEa8NBEYCLl4j'),
    ('I Don''t Want to Know - 2004 Remaster', 9, 197, 0, '6mGTiazKYI1BHT2uc9wTUL'),
    ('Oh Daddy - 2004 Remaster', 10, 236, 0, '3D8bcwMmgPR5ZnpL52rY1q'),
    ('Gold Dust Woman - 2004 Remaster', 11, 296, 0, '2w3ScXudq4aD3K5HFO5xvx')
) AS v (Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
JOIN Album al ON al.SpotifyId = '1bt6q2SruMsBtcerNVtpZB'
WHERE NOT EXISTS (SELECT 1 FROM Musica m WHERE m.SpotifyId = v.SpotifyId);

GO

-- Abbey Road (Remastered 2009) (The Beatles)
INSERT INTO Musica (IdAlbum, Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
SELECT al.IdAlbum, v.Nome, v.NumeroFaixa, v.Duracao, v.Explicito, v.SpotifyId
FROM (VALUES
    ('Come Together - Remastered 2009', 1, 260, 0, '2EqlS6tkEnglzr7tkKAAYD'),
    ('Something - Remastered 2009', 2, 182, 0, '0pNeVovbiZHkulpGeOx1Gj'),
    ('Maxwell''s Silver Hammer - Remastered 2009', 3, 208, 0, '2S8xyNRJX1XQdo3qnTuovI'),
    ('Oh! Darling - Remastered 2009', 4, 207, 0, '2mxByJWOajjiVsLWjNXvDJ'),
    ('Octopus''s Garden - Remastered 2009', 5, 171, 0, '0suLngfo7rJoetk7Ub6N8l'),
    ('I Want You (She''s So Heavy) - Remastered 2009', 6, 467, 0, '3Z25k4ZF6QENy2d9YatsM5'),
    ('Here Comes The Sun - Remastered 2009', 7, 186, 0, '6dGnYIeXmHdcikdzNNDMm2'),
    ('Because - Remastered 2009', 8, 166, 0, '1rxoyGj1QuPoVi8fOft1Kt'),
    ('You Never Give Me Your Money - Remastered 2009', 9, 243, 0, '1jOLTO379yIu9aMnCkpMQl'),
    ('Sun King - Remastered 2009', 10, 146, 0, '4nwKdZID1ht0lDBJ5h2p87'),
    ('Mean Mr Mustard - Remastered 2009', 11, 67, 0, '4JOyMhad5dD81uGYLGgKrS'),
    ('Polythene Pam - Remastered 2009', 12, 73, 0, '1FTCA6wQwulQFokDddKE68'),
    ('She Came In Through The Bathroom Window - Remastered 2009', 13, 119, 0, '2jtUGFsqanQ82zqDlhiKIp'),
    ('Golden Slumbers - Remastered 2009', 14, 92, 0, '01SfTM5nfCou5gQL70r6gs'),
    ('Carry That Weight - Remastered 2009', 15, 96, 0, '5eZrW59C3UgBhkqNlowEID'),
    ('The End - Remastered 2009', 16, 142, 0, '5aHHf6jrqDRb1fcBmue2kn'),
    ('Her Majesty - Remastered 2009', 17, 26, 0, '6UCFZ9ZOFRxK8oak7MdPZu')
) AS v (Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
JOIN Album al ON al.SpotifyId = '0ETFjACtuP2ADo6LFhL6HN'
WHERE NOT EXISTS (SELECT 1 FROM Musica m WHERE m.SpotifyId = v.SpotifyId);

GO

-- The Dark Side of the Moon (Pink Floyd)
INSERT INTO Musica (IdAlbum, Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
SELECT al.IdAlbum, v.Nome, v.NumeroFaixa, v.Duracao, v.Explicito, v.SpotifyId
FROM (VALUES
    ('Speak to Me', 1, 64, 1, '574y1r7o2tRA009FW0LE7v'),
    ('Breathe (In the Air)', 2, 170, 0, '2ctvdKmETyOzPb2GiJJT53'),
    ('On the Run', 3, 216, 0, '73OIUNKRi2y24Cu9cOLrzM'),
    ('Time', 4, 423, 0, '3TO7bbrUKrOSPGRTB5MeCz'),
    ('The Great Gig in the Sky', 5, 284, 0, '2TjdnqlpwOjhijHCwHCP2d'),
    ('Money', 6, 380, 1, '0vFOzaXqZHahrZp6enQwQb'),
    ('Us and Them', 7, 473, 0, '1TKTiKp3zbNgrBH2IwSwIx'),
    ('Any Colour You Like', 8, 206, 0, '6FBPOJLxUZEair6x4kLDhf'),
    ('Brain Damage', 9, 230, 0, '05uGBKRCuePsf43Hfm0JwX'),
    ('Eclipse', 10, 127, 0, '1tDWVeCR9oWGX8d5J9rswk')
) AS v (Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
JOIN Album al ON al.SpotifyId = '4LH4d3cOWNNsVw41Gqt2kv'
WHERE NOT EXISTS (SELECT 1 FROM Musica m WHERE m.SpotifyId = v.SpotifyId);

GO

-- Viva La Vida or Death and All His Friends (Coldplay)
INSERT INTO Musica (IdAlbum, Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
SELECT al.IdAlbum, v.Nome, v.NumeroFaixa, v.Duracao, v.Explicito, v.SpotifyId
FROM (VALUES
    ('Life in Technicolor', 1, 149, 0, '1rkbMXhEjIytsUGbhoR5pn'),
    ('Cemeteries of London', 2, 201, 0, '03uqdEuopXPSCg4MvgA2fI'),
    ('Lost!', 3, 236, 0, '1STAWoWHYJh2UVUx41pYMD'),
    ('42', 4, 237, 0, '2i2Lz3FDIqYdsJZEWkEaTC'),
    ('Lovers in Japan', 5, 411, 0, '5qPGi9p8VqcizfdgWxtmLt'),
    ('Yes', 6, 427, 0, '04zfFfRMXegKi4mMkGMeze'),
    ('Viva La Vida', 7, 242, 0, '1mea3bSkSGXuIRvnydlB5b'),
    ('Violet Hill', 8, 223, 0, '1ZqHjApl3pfzwjweTfMi0g'),
    ('Strawberry Swing', 9, 250, 0, '2dphvmoLEXdk8hOYxmHlI3'),
    ('Death and All His Friends', 10, 379, 0, '0guzngk1qWk5sgdYbThEGI')
) AS v (Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
JOIN Album al ON al.SpotifyId = '1CEODgTmTwLyabvwd7HBty'
WHERE NOT EXISTS (SELECT 1 FROM Musica m WHERE m.SpotifyId = v.SpotifyId);

GO

-- Un Verano Sin Ti (Bad Bunny)
INSERT INTO Musica (IdAlbum, Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
SELECT al.IdAlbum, v.Nome, v.NumeroFaixa, v.Duracao, v.Explicito, v.SpotifyId
FROM (VALUES
    ('Moscow Mule', 1, 246, 1, '6Xom58OOXk2SoU711L2IXO'),
    ('Después de la Playa', 2, 230, 0, '1dm6z1fWB0cErMszU25dy2'),
    ('Me Porto Bonito', 3, 179, 1, '6Sq7ltF9Qa7SNFBsV5Cogx'),
    ('Tití Me Preguntó', 4, 244, 1, '1IHWl5LamUGEuP4ozKQSXZ'),
    ('Un Ratito', 5, 177, 1, '5CzixCxDkRXX9mScCmah8O'),
    ('Yo No Soy Celoso', 6, 231, 1, '5kVZxyMY1gfdCLiChsfjn1'),
    ('Tarot', 7, 238, 1, '41oY4WCTj5kccfesTVFnvN'),
    ('Neverita', 8, 173, 0, '31i56LZnwE6uSu3exoHjtB'),
    ('La Corriente', 9, 198, 1, '1797zYiX4cKosMH836X9Gt'),
    ('Efecto', 10, 213, 1, '5Eax0qFko2dh7Rl2lYs3bx'),
    ('Party', 11, 228, 1, '4tYFy8ALRjIZvnvSLw5lxN'),
    ('Aguacero', 12, 211, 1, '2uflssWlCaJ6CbTMOsUpNI'),
    ('Enséñame a Bailar', 13, 176, 0, '2NMjggapJcXXM7WccGEBUO'),
    ('Ojitos Lindos', 14, 258, 0, '3k3NWokhRRkEPhCzPmV8TW'),
    ('Dos Mil 16', 15, 209, 1, '4d4ZXH4dr5bYfgErHiZCX2'),
    ('El Apagón', 16, 202, 1, '0UvZcEfpzVyx47QsRbjyBz'),
    ('Otro Atardecer', 17, 244, 0, '0E0DRHf5PfMeor0ZCwB3oT'),
    ('Un Coco', 18, 196, 1, '6VrQTLzzuyGIYjUDe4kAZk'),
    ('Andrea', 19, 340, 1, '44XjoNvtwevktFKjvVe1vH'),
    ('Me Fui de Vacaciones', 20, 181, 0, '28GCbKgjlVD9eDmasGbe0T'),
    ('Un Verano Sin Ti', 21, 148, 0, '18HOjcvTVV7W8YzBuOsAPS'),
    ('Agosto', 22, 139, 1, '0wihfILRNOwE2156Shezc8'),
    ('Callaita', 23, 251, 1, '71wFwRo8xGc4lrcyKwsvba')
) AS v (Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
JOIN Album al ON al.SpotifyId = '3RQQmkQEvNCY4prGKE6oc5'
WHERE NOT EXISTS (SELECT 1 FROM Musica m WHERE m.SpotifyId = v.SpotifyId);

GO

-- YHLQMDLG (Bad Bunny)
INSERT INTO Musica (IdAlbum, Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
SELECT al.IdAlbum, v.Nome, v.NumeroFaixa, v.Duracao, v.Explicito, v.SpotifyId
FROM (VALUES
    ('Si Veo a Tu Mamá', 1, 171, 0, '41wtwzCZkXwpnakmwJ239F'),
    ('La Difícil', 2, 163, 1, '6NfrH0ANGmgBXyxgV2PeXt'),
    ('Pero Ya No', 3, 161, 0, '75pQqzwgCjUOSSy5CpmAjy'),
    ('La Santa', 4, 206, 1, '69vlMrzHwATKzupwNcUPyK'),
    ('Yo Perreo Sola', 5, 172, 1, '0SqqAgdovOE24BzxIClpjw'),
    ('Bichiyal', 6, 196, 1, '4j4w4CXm6BSr0s25wAWrrX'),
    ('Soliá', 7, 159, 1, '7sOfmPd18RWp3FoCzpa7Kw'),
    ('La Zona', 8, 137, 1, '5kqNIqFjijuzvVLhuY9B8j'),
    ('Que Malo', 9, 168, 1, '53v2u51nq3CxiKUNphRzP1'),
    ('Vete', 10, 192, 1, '2n7ohqg1s68ToAHh4u9mcW'),
    ('Ignorantes', 11, 211, 1, '38RIEav39FGi86jppxO0du'),
    ('A Tu Merced', 12, 176, 0, '4r9jkMEnArtWGH2rL2FZl0'),
    ('Una Vez', 13, 232, 1, '5J7teKIJGtqVypgYI6sqXj'),
    ('Safaera', 14, 295, 1, '2DEZmgHKAvm41k4J3R2E9Y'),
    ('25/8', 15, 243, 0, '4NqQaovM14WR2hNPMFxgjb'),
    ('Está Cabrón Ser Yo', 16, 228, 1, '4saHEjXw7O1NXJOzBkUKKG'),
    ('Puesto Pa'' Guerrial', 17, 190, 1, '5gCg2qMPzKkW4jS4dBKdDs'),
    ('P FKN R', 18, 258, 1, '0fgsKar6uBO08vzHXkTjWi'),
    ('Hablamos Mañana', 19, 240, 0, '1V8XneTrX6kKeoxYbk4x6h'),
    ('<3', 20, 158, 0, '4MZSqgwlE71CWZ6qQ3gkKm')
) AS v (Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
JOIN Album al ON al.SpotifyId = '5lJqux7orBlA1QzyiBGti1'
WHERE NOT EXISTS (SELECT 1 FROM Musica m WHERE m.SpotifyId = v.SpotifyId);

GO

-- Golden Hour (Kacey Musgraves)
INSERT INTO Musica (IdAlbum, Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
SELECT al.IdAlbum, v.Nome, v.NumeroFaixa, v.Duracao, v.Explicito, v.SpotifyId
FROM (VALUES
    ('Slow Burn', 1, 246, 0, '6ET9kf9riLETWs9lePUEAI'),
    ('Lonely Weekend', 2, 227, 0, '3420nZEhm99I1bLc6Yx4XH'),
    ('Butterflies', 3, 219, 0, '30VHURM5NOfoZmqp2iKawS'),
    ('Oh, What A World', 4, 241, 0, '5ToJzoVfLYyF7ohMOBNObi'),
    ('Mother', 5, 78, 0, '4FjkZp6GD6baaxqUYTqIJo'),
    ('Love Is A Wild Thing', 6, 256, 0, '5F5lmpwXkxAJtvZqEguTRo'),
    ('Space Cowboy', 7, 216, 0, '5bum4HbCDFoB9wpsc0sQky'),
    ('Happy & Sad', 8, 243, 0, '04MoJkJzCoU9ukeewv5Vzu'),
    ('Velvet Elvis', 9, 154, 0, '65krgqLiZqW12PZAUQ9l2x'),
    ('Wonder Woman', 10, 240, 0, '38UCGIpo273uGgdBXbi992'),
    ('High Horse', 11, 214, 0, '2U2Z1IXnmJIvlknWizFykZ'),
    ('Golden Hour', 12, 198, 0, '0pMfPzdRiPAoSM9yWF4OcT'),
    ('Rainbow', 13, 214, 0, '79qxwHypONUt3AFq0WPpT9')
) AS v (Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
JOIN Album al ON al.SpotifyId = '7f6xPqyaolTiziKf5R5Z0c'
WHERE NOT EXISTS (SELECT 1 FROM Musica m WHERE m.SpotifyId = v.SpotifyId);

GO

-- The Fame (Lady Gaga)
INSERT INTO Musica (IdAlbum, Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
SELECT al.IdAlbum, v.Nome, v.NumeroFaixa, v.Duracao, v.Explicito, v.SpotifyId
FROM (VALUES
    ('Just Dance', 1, 242, 0, '1dzQoRqT5ucxXVaAhTcT0J'),
    ('LoveGame', 2, 216, 0, '0eH2eHURaXUP15D8gQlfjx'),
    ('Paparazzi', 3, 208, 1, '02XnQdf7sipaKBBHixz3Zp'),
    ('Poker Face', 4, 237, 1, '1QV6tiMFM6fSOKOGLMHYYg'),
    ('Eh, Eh (Nothing Else I Can Say)', 5, 175, 0, '3WUbVS0J4Ulf0XZR6LNRnh'),
    ('Beautiful, Dirty, Rich', 6, 172, 0, '0Bjr5EAEa5YxfSHHWzZmds'),
    ('The Fame', 7, 222, 0, '3HhAZV8ngUOOt4eUHovhud'),
    ('Money Honey', 8, 170, 0, '6gknJVkbQb8jkAXbXx0SYA'),
    ('Starstruck', 9, 217, 0, '7qPvYVyM7ZU7PHz5LTvRY6'),
    ('Boys Boys Boys', 10, 201, 0, '33CB8obztQNidFDbO6Z1Wl'),
    ('Paper Gangsta', 11, 263, 0, '2iY7jqy8zBlbk5RliSfTH1'),
    ('Brown Eyes', 12, 243, 0, '6a3tkCh4IRkloHPVYxwtZ0'),
    ('I Like It Rough', 13, 202, 0, '2UsdgG4NzhmwObtfyEMBjL'),
    ('Summerboy', 14, 254, 0, '17xFcSuciJ9O10WqDERQep'),
    ('Disco Heaven', 15, 221, 0, '1uvJevFvRwq3AO1qzmXxhJ')
) AS v (Nome, NumeroFaixa, Duracao, Explicito, SpotifyId)
JOIN Album al ON al.SpotifyId = '1qwlxZTNLe1jq3b0iidlue'
WHERE NOT EXISTS (SELECT 1 FROM Musica m WHERE m.SpotifyId = v.SpotifyId);
GO

/* ------------------------------ CONFERÊNCIA ----------------------------- */
SELECT
    (SELECT COUNT(*) FROM Artista) AS Artistas,
    (SELECT COUNT(*) FROM Album)   AS Albuns,
    (SELECT COUNT(*) FROM Musica)  AS Musicas;
GO
