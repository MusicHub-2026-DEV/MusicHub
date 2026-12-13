<div align="center">

<img src="wwwroot/images/logo.png" width="96" alt="Logo do MusicHub">

# MusicHub

**Explore, monte suas playlists e ouça: uma plataforma web de música.**

<img src="https://img.shields.io/badge/.NET_10-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 10">
<img src="https://img.shields.io/badge/ASP.NET_Core_MVC-5C2D91?style=for-the-badge&logo=dotnet&logoColor=white" alt="ASP.NET Core MVC">
<img src="https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge" alt="SQL Server">
<img src="https://img.shields.io/badge/Spotify-1DB954?style=for-the-badge&logo=spotify&logoColor=white" alt="Spotify">

</div>

---

O MusicHub é uma plataforma web de música: o usuário explora artistas e álbuns, busca músicas, monta playlists e ouve tudo num player que fica na parte de baixo da tela. Há também um painel administrativo onde a equipe cadastra e organiza o catálogo.

Projeto desenvolvido no **SENAI**.

---

## 💡 A ideia principal

O catálogo (artistas, álbuns e músicas) fica salvo **no nosso banco de dados**. As telas do site leem só do banco e nunca pesquisam no Spotify, então a navegação **não gasta a cota da API do Spotify**.

O Spotify entra em dois momentos:

1. **No cadastro (painel admin).** O administrador cola o link de uma música, álbum ou artista do Spotify. O sistema guarda o ID e, se o admin quiser, preenche os dados automaticamente (nome, duração, capa...). Só esse passo usa a API.
2. **Na hora de tocar.** O player usa o ID salvo no banco e toca pelo player oficial do Spotify (embed), que não consome a nossa cota.

As imagens (capas e fotos) são guardadas como links do próprio Spotify. Não precisamos de servidor de arquivos para elas.

---

## ✨ Funcionalidades

### Para o usuário
- **Home**: músicas mais curtidas, álbuns em alta, lançamentos e playlists por humor.
- **Artistas e Álbuns**: listas com filtro por gênero.
- **Página do artista**: foto, seguidores, as 5 músicas mais curtidas e a discografia.
- **Página do álbum**: faixas, botão de salvar na biblioteca, "Mais do artista" e álbuns relacionados.
- **Busca** por música, álbum ou artista.
- **Conta**: cadastro com foto, login e logout.
- **Playlists**: criar com capa, deixar pública ou privada, adicionar e remover músicas.
- **Player global**: fila, próxima/anterior, aleatório, repetir e volume. A música continua tocando ao trocar de página, e há uma tela de reprodução em destaque.

### Para o administrador
- **Dashboard** com os totais da plataforma e a comparação com o mês anterior.
- **Músicas, Álbuns, Artistas e Usuários**: listar, filtrar, cadastrar, editar e excluir. A exclusão é lógica: o registro fica inativo, não é apagado.
- **Cadastro por link do Spotify**, com o botão "Preencher com Spotify".
- **Importar do Spotify**: busca um álbum e importa ele inteiro (artistas, capa e músicas) de uma vez.
- **Upload próprio**: músicas em MP3, capas de álbum e fotos de artista.

---

## 🛠️ Tecnologias

| Camada | Tecnologia |
|---|---|
| Back-end | <img src="https://img.shields.io/badge/ASP.NET_Core_MVC-512BD4?style=flat-square&logo=dotnet&logoColor=white" alt="ASP.NET Core MVC"> <img src="https://img.shields.io/badge/C%23-239120?style=flat-square" alt="C#"> |
| Banco de dados | <img src="https://img.shields.io/badge/SQL_Server-CC2927?style=flat-square" alt="SQL Server"> <img src="https://img.shields.io/badge/Entity_Framework_Core-512BD4?style=flat-square&logo=dotnet&logoColor=white" alt="Entity Framework Core"> |
| Front-end | <img src="https://img.shields.io/badge/Razor-5C2D91?style=flat-square" alt="Razor"> <img src="https://img.shields.io/badge/HTML5-E34F26?style=flat-square&logo=html5&logoColor=white" alt="HTML5"> <img src="https://img.shields.io/badge/CSS-1572B6?style=flat-square&logo=css&logoColor=white" alt="CSS"> <img src="https://img.shields.io/badge/JavaScript-F7DF1E?style=flat-square&logo=javascript&logoColor=black" alt="JavaScript"> |
| Integrações | <img src="https://img.shields.io/badge/Spotify_Web_API-1DB954?style=flat-square&logo=spotify&logoColor=white" alt="Spotify Web API"> <img src="https://img.shields.io/badge/Spotify_Embed-191414?style=flat-square&logo=spotify&logoColor=white" alt="Spotify Embed"> |
| Autenticação | Cookies com perfis (Usuário e Administrador) e senhas com hash |
| Configuração | Arquivo `.env` (<img src="https://img.shields.io/badge/DotNetEnv-004880?style=flat-square&logo=nuget&logoColor=white" alt="DotNetEnv">) |

---

## 📁 Estrutura

```
MusicHub/
├── Controllers/    → regras de cada tela (site e admin)
├── Models/         → tabelas do banco
├── ViewModels/     → dados enviados para as telas
├── Views/          → telas (Razor)
├── Services/       → CatalogoService (lê o banco) e SpotifyService (fala com o Spotify)
├── Data/           → AppDbContext (Entity Framework)
├── wwwroot/        → CSS, JavaScript e imagens
└── SQL/Scripts/    → scripts do banco (criação e dados iniciais)
```

---

## ▶️ Como executar

**Pré-requisitos:** [.NET 10 SDK](https://dotnet.microsoft.com/download) e SQL Server (pode ser o LocalDB do Visual Studio).

**1. Banco de dados.** No SQL Server Management Studio, rode os scripts de `SQL/Scripts` nesta ordem:

| Ordem | Script | O que faz |
|---|---|---|
| 1 | `CriacaoTabelas.sql` | Cria o banco, as tabelas, os gêneros e os usuários de teste |
| 2 | `CargaCatalogo.sql` | Cadastra 26 artistas, 28 álbuns e 400 músicas |
| 3 | `CargaUso.sql` | Cria usuários, curtidas e playlists para o site ter movimento |

**2. Configuração.** Copie o `.env.example` para `.env` e preencha:

```env
ConnectionStrings__ConexaoPadrao="Server=(localdb)\MSSQLLocalDB;Database=MusicHub;Trusted_Connection=True;TrustServerCertificate=True"
SPOTIFY_CLIENT_ID=seu_client_id
SPOTIFY_CLIENT_SECRET=seu_client_secret
```

As chaves do Spotify são criadas em [developer.spotify.com](https://developer.spotify.com/dashboard). Elas são necessárias só para o "Preencher com Spotify" e o "Importar" do admin; o resto do site funciona sem elas.

**3. Rodar.**

```bash
dotnet run
```

Acesse **http://localhost:5291**.

### 🔑 Contas de teste

| Perfil | E-mail | Senha |
|---|---|---|
| Administrador | admin@musichub.com | Admin@123 |
| Usuário | usuario@musichub.com | Usuario@123 |

Os usuários criados pelo `CargaUso.sql` também entram com a senha `Usuario@123`.

### 🎧 Sobre o áudio
Sem login no Spotify, o player oficial toca uma **prévia de 30 segundos**. Para ouvir a música inteira, entre em [open.spotify.com](https://open.spotify.com) no mesmo navegador. Recomendamos o Google Chrome: navegadores que bloqueiam cookies de terceiros, como o Brave, podem manter a prévia. Músicas cadastradas com MP3 próprio tocam completas sempre.

---

## 📊 Atividade do projeto

<div align="center">

<a href="https://github.com/MusicHub-2026-DEV/MusicHub/commits"><img src="https://img.shields.io/github/commit-activity/t/MusicHub-2026-DEV/MusicHub?style=for-the-badge&label=commits&color=6a4ce2&labelColor=2b2b2b&logo=git&logoColor=white" alt="commits"></a>
<a href="https://github.com/MusicHub-2026-DEV/MusicHub/pulls?q=is%3Apr+is%3Aclosed"><img src="https://img.shields.io/github/issues-pr-closed-raw/MusicHub-2026-DEV/MusicHub?style=for-the-badge&label=pull%20requests%20fechados&color=6a4ce2&labelColor=2b2b2b&logo=github&logoColor=white" alt="pull requests fechados"></a>
<a href="https://github.com/MusicHub-2026-DEV/MusicHub/graphs/contributors"><img src="https://img.shields.io/github/contributors/MusicHub-2026-DEV/MusicHub?style=for-the-badge&label=contribuidores&color=6a4ce2&labelColor=2b2b2b&logo=github&logoColor=white" alt="contribuidores"></a>

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/MusicHub-2026-DEV/MusicHub/graficos/commits-escuro.svg">
  <img src="https://raw.githubusercontent.com/MusicHub-2026-DEV/MusicHub/graficos/commits-claro.svg" alt="Gráfico de commits por semana" width="100%">
</picture>

</div>

---

## 👥 Equipe

- [Gabriel](https://github.com/GabrielSelvenca)
- [Diogo](https://github.com/DiogoChelles)
- [Gael](https://github.com/GaReLs)
- [Rufina](https://github.com/tchindjiarufina)
- [William](https://github.com/WillR7s)
