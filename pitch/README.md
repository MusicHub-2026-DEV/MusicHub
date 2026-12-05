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

| Tempo | Cena | Música | Narração |
| --- | --- | --- | --- |
| 0–8 s | Abertura: "Qual música não sai da sua cabeça?" + logo | Borderline (Tame Impala) | "Sabe aquela música que não sai da sua cabeça?" |
| 7–20 s | 01 Entrar: login, troca para o cadastro | Borderline | — |
| 19–34 s | 02 Home: busca, conexões, carrossel, top 10 | See You Again (Tyler, The Creator) | "No Music Hub, ela é o começo da sua próxima playlist." |
| 34–46 s | 03 Artistas: Tame Impala, seguir, populares, discografia | The Less I Know the Better (Tame Impala) | "Cada artista, com a sua página." |
| 45–54 s | 04 Playlists: filtros, hover, nova playlist | Do I Wanna Know? (Arctic Monkeys) | — |
| 54–60 s | Final: logo + "Músicas que fazem sentido juntas." | Do I Wanna Know? | "Music Hub. Músicas que fazem sentido juntas." |

A voz é gerada localmente com o Kokoro (voz `pm_alex`, pt-BR).

## Como gerar de novo

```bash
cd pitch
./fetch-site.sh        # copia as telas das branches para pitch/site
./prepare.sh           # instala, copia imagens/fontes e monta as cenas
cd proj
npx hyperframes preview   # pré-visualização
npx hyperframes render -o ../musichub-pitch.mp4
```

As cenas ficam em `src/`. O `assemble.mjs` injeta nelas o HTML e o CSS reais de cada tela, gerados pelo `build-pages.mjs` com escopo por cena. O resultado vai para `proj/compositions/`.
