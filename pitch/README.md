# Vídeo pitch do MusicHub (HyperFrames)

Vídeo de 60 s em motion graphics, feito com [HyperFrames](https://github.com/heygen-com/hyperframes) a partir das telas reais do site: login, home, artista e minhas playlists. As animações são as mesmas do CSS e do JS de cada tela, com as mesmas durações e curvas:

- bolas de fundo
- `.revelar`
- carrossel
- troca login ↔ cadastro
- ondas
- `entrar` dos cards
- hovers

## Roteiro

| Tempo | Cena | Narração |
| --- | --- | --- |
| 0–8 s | Abertura: "Qual música não sai da sua cabeça?" + logo | "Sabe aquela música que não sai da sua cabeça?" |
| 7–20 s | 01 Entrar: login, troca para o cadastro | — |
| 19–37 s | 02 Home: busca, conexões, carrossel, top 10, cards de vibe | "No Music Hub, ela é o começo da sua próxima playlist." |
| 37–45 s | 03 Artistas: Tame Impala, seguir, populares | "Cada artista, com a sua página." |
| 45–54 s | 04 Playlists: filtros, hover, nova playlist | — |
| 54–60 s | Final: logo + "Músicas que fazem sentido juntas." | "Music Hub. Músicas que fazem sentido juntas." |

As músicas, os trechos e os efeitos estão em [TRILHA.md](TRILHA.md).

A voz é gerada localmente com o Kokoro (voz `pm_alex`, pt-BR).

Movimento contínuo:
- Cada tela avança devagar o tempo todo (`MH.drift`).
- O cursor desliza de um alvo para o outro sem sumir.
- As trocas de tela levam o movimento de uma para a outra: logo que viaja, íris a partir do clique, chicote, empurrão lateral e o botão "Nova playlist" que cresce até virar o fundo final.

## Como gerar de novo

```bash
cd pitch
./fetch-site.sh        # copia as telas das branches para pitch/site
./prepare.sh           # instala, copia imagens/fontes e monta as cenas
# coloque as músicas em proj/assets/music/ (nomes em TRILHA.md); elas não vão para o git
python3 music.py       # escreve os clipes de música e os efeitos no proj/index.html
cd proj
npx hyperframes preview   # pré-visualização
npx hyperframes render -o ../musichub-pitch.mp4
```

As cenas ficam em `src/`. O `assemble.mjs` injeta nelas o HTML e o CSS reais de cada tela, gerados pelo `build-pages.mjs` com escopo por cena. O resultado vai para `proj/compositions/`.
