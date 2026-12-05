# Vídeo pitch do MusicHub (HyperFrames)

Vídeo de cerca de 2:36 em motion graphics, feito com [HyperFrames](https://github.com/heygen-com/hyperframes) a partir das telas reais do site: login, home, artista e minhas playlists. As animações são as mesmas do CSS e do JS de cada tela, com as mesmas durações e curvas:

- bolas de fundo
- `.revelar`
- carrossel
- troca login ↔ cadastro
- ondas
- `entrar` dos cards
- hovers

## Roteiro

| Tempo | Cena |
| --- | --- |
| 0–13 s | Abertura: "Qual música não sai da sua cabeça?" + logo |
| 13–29 s | 01 Entrar: login, troca para o cadastro (mais rápido) |
| 28–101 s | 02 Home: busca, conexões, carrossel, top 10, cards de vibe |
| 101–112 s | 03 Artistas: Tame Impala, seguir, populares |
| 112–145 s | 04 Playlists: filtros, hover, nova playlist |
| 144–156 s | Final: logo + "Músicas que fazem sentido juntas." |

Tempo do filme:
- **Relógio de roteiro:** as cenas (`src/*.html`) e a trilha (`music.py`) são escritas num relógio de 60 s.
- **Velocidade por trecho:** o bloco `WARP` em `proj/assets/lib/mh.js` diz quanto cada trecho dura no filme (`regions`) e em que instantes a tela segura parada (`holds`) para a música da vez tocar sozinha.
- **Mesmos números em todo lugar:** `MH.stretch` toca cada cena nesse relógio. `warp.py` lê o mesmo bloco para `music.py` e para `timing.py`, que escreve o início e a duração de cada cena no `proj/index.html`.

As músicas, os trechos e os efeitos estão em [TRILHA.md](TRILHA.md).

Sem narração: a trilha conduz o vídeo inteiro.

Estilo de apresentação (motion design):
- **Ondas do login:** a pulsação do site (`pulsar`) agora roda na timeline, mais lenta. Assim não treme no render quadro a quadro.
- **Fundo:** um só para o filme inteiro (`src/bg.html`), preto com uma onda de luz roxa embaixo que nunca corta entre as cenas.
- **Rastros de luz:** fazem cada troca de cena (`src/fx.html`).
- **Componentes:** só o da vez fica na tela (`MH.focus`): a busca, um card de conexão, o carrossel, o Top 10, os cards de vibe, o topo do artista, os populares, os filtros. As bordas somem no escuro (`.spot`).
- **Interface:** sem cursor, sem cabeçalho e sem rodapé do site. Os cliques aparecem pelo próprio botão.
- **Profundidade:** cada cena chega de trás, desfocada, e sai passando pela câmera (`MH.enter` / `MH.exit`).
- **Final:** "Music Hub" com uma palavra que troca (Busca, Artistas, Playlists, Vibes), depois "Músicas que fazem sentido juntas."

## Como gerar de novo

```bash
cd pitch
./fetch-site.sh        # copia as telas das branches para pitch/site
./prepare.sh           # instala, copia imagens/fontes e monta as cenas
# coloque as músicas em proj/assets/music/ (nomes em TRILHA.md); elas não vão para o git
python3 timing.py      # tempos das cenas no proj/index.html (a partir do WARP em mh.js)
python3 music.py       # escreve os clipes de música e os efeitos no proj/index.html
cd proj
npx hyperframes preview   # pré-visualização
npx hyperframes render -o ../musichub-pitch.mp4
```

As cenas ficam em `src/`. O `assemble.mjs` injeta nelas o HTML e o CSS reais de cada tela, gerados pelo `build-pages.mjs` com escopo por cena. O resultado vai para `proj/compositions/`.
