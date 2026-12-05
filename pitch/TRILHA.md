# Trilha do pitch: músicas e efeitos

Cada música é de um artista ou álbum que aparece na tela naquele momento. Os efeitos são aplicados pelo HyperFrames (`data-fx-chain` + `data-automation`) e seguem o que acontece no vídeo: um clique, um zoom, uma troca de tela.

| # | Tempo | Música · Artista | Arquivo · trecho | Na tela | Efeito |
|---|---|---|---|---|---|
| 1 | 0 – 29,5 s | Dracula · Tame Impala & JENNIE | `dracula.mp3` a partir de 1:30 (refrão "Run from the sunlight") | Abertura e login | Abafada e distante sob a pergunta. O filtro abre quando o logo entra. Eco e filtro fechando na troca login → cadastro. Reverb no zoom do painel. O filtro fecha no clique em "Criar sua conta". |
| 2 | 29,1 – 37,1 s | Dracula (rádio) | 1:36 | Busca "Dracula" | Som de **alto-falante** (faixa de frequência estreita, sem distorção). |
| 3 | 36,4 – 39,3 s | See You Again · Tyler, The Creator | 0:51 "Can I get a kiss" | Card Flower Boy | Filtro fecha enquanto a câmera corre. |
| 4 | 38,7 – 42,9 s | Flower in a Hurricane · Justice feat. Tame Impala, SZA, King Gizzard | 1:00 refrão | Capa do The Slow Rush | Entra cheia no frame em que a câmera chega. Fica distante rumo ao carrossel. |
| 5 | 41,9 – 46,7 s | 505 · Arctic Monkeys | 2:28 "But I crumble completely" | Carrossel | Entra limpa no clique. |
| 6 | 45,7 – 48,4 s | Choosin' Texas · Ella Langley | 0:42 "She's from Texas" | 1º do Top 10 | Prévia que abre. |
| 7 | 48,4 – 50,5 s | Tá OK · Dennis & MC Kevin o Chris | 0:40, **só o beat** | Card Alegre | **Sintonia** (faixa estreita que abre rápido), como trocar de estação. |
| 8 | 49,9 – 53,3 s | Creep · Radiohead | 0:59,5 "But I'm a creep" | Card Triste | Igual. |
| 9 | 52,7 – 54,7 s | Garota de Ipanema · Tom Jobim | 1:31, instrumental | Card Cansado | Igual. |
| 10 | 54,1 – 56,7 s | SICKO MODE · Travis Scott | 1:00,7, troca de beat sem voz | Card Fit | Igual. |
| 11 | 55,6 – 69 s | The Less I Know the Better · Tame Impala | 0:09,4, intro de baixo (sem voz) | Página do Tame Impala | Varredura de filtro. Grave no "Seguir". Distante na volta ao topo. Eco no clique em "Playlists". |
| 12 | 67,4 – 72,3 s | Do I Wanna Know? · Arctic Monkeys | 0:00,3, riff | Minhas playlists | Do distante para o limpo. |
| 13 | 71,6 – 74,1 s | See You Again | 1:03 | Filtro Privadas | Troca de estação. |
| 14 | 73,5 – 76 s | Do I Wanna Know? | 1:12 "Do I wanna know" | Filtro Públicas | Troca de estação. |
| 15 | 75,4 – 80,6 s | Come Together · The Beatles | 1:09,5 "Come together, right now" | Filtro Todas (Clássicos) e hover | Troca de estação. |
| 16 | 79 – 90 s | This I Love · Guns N' Roses | 2:32,4, **solo** (a 1ª nota cai no clique em "Nova playlist") | Nova playlist → final | Reverb no clique. Some até 90 s. |

Sem narração. O vídeo tem 1:30. Entre uma música e a próxima há sempre uma sobreposição de 0,2 a 0,8 s: a que sai some com o próprio efeito (filtro, eco, reverb) enquanto a próxima entra.

Qualidade do som:
- Nenhum trecho passa de volume 1, então o limitador de cada cadeia quase não age e não distorce. O nível final (−14 LUFS) é acertado depois do render, só no áudio.
- Sem bitcrush, saturação ou mudança de velocidade.
- As músicas que vieram em MP4 usam o áudio original (`.m4a`, copiado sem recodificar).

Trechos conferidos com transcrição (Whisper) para não pegar palavrão:
- **Dracula:** fica longe do 1:06.
- **See You Again:** fica longe do 1:28.
- **Creep:** começa 2,8 s depois do "so f\*\*\*ing special".
- **SICKO MODE:** termina antes da voz voltar (1:04,7).
- **The Less I Know the Better:** de 0:09 a 0:23, só o baixo.
- **Tá OK:** só o beat.
- **This I Love:** só o solo.

## Lista combinada com o grupo (próxima versão do vídeo)

Um estilo por momento, sempre ligado ao que aparece na tela. Os cards Alegre, Triste, Cansado e Fit da Home ("Uma música para cada versão sua") entram com um efeito de "pular faixa" entre eles.

| # | Momento | Estilo | Música |
|---|---|---|---|
| 1 | Abertura + login | Psicodelia / synth-pop | Dracula · Tame Impala & JENNIE |
| 2 | Card Flower Boy (e filtro Privadas) | Hip-hop | See You Again · Tyler, The Creator |
| 3 | Capa do The Slow Rush | Eletrônica | Flower in a Hurricane · Justice feat. Tame Impala, SZA, King Gizzard & the Lizard Wizard |
| 4 | Carrossel (Arctic Monkeys) | Rock alternativo | 505 · Arctic Monkeys |
| 5 | 1º do Top 10 | Country | Choosin' Texas · Ella Langley |
| 6 | Card Alegre | Funk BR | Tá OK · Dennis & MC Kevin o Chris |
| 7 | Card Triste | Rock melancólico | Creep · Radiohead |
| 8 | Card Cansado | MPB / bossa | Garota de Ipanema · Tom Jobim |
| 9 | Card Fit | Trap | SICKO MODE · Travis Scott |
| 10 | Página do Tame Impala | Psicodelia | The Less I Know the Better · Tame Impala |
| 11 | Filtro Públicas | Rock | Do I Wanna Know? · Arctic Monkeys |
| 12 | Filtro Todas (Clássicos) | Rock clássico | Come Together · The Beatles |
| 13 | "Nova playlist" + final (logo e frase) | Hard rock / balada | This I Love · Guns N' Roses (o solo de guitarra) |

Cuidado com a letra, principalmente em português:
- **Tá OK:** só instrumental ou o "tá ok" do refrão.
- **Creep:** o refrão "I'm a creep".
- **SICKO MODE:** a troca de beat instrumental.
- **This I Love:** só o solo, sem voz. A nota mais forte cai quando o logo entra.
- **As outras:** a parte mais marcante ou a que combina com a cena.

Cada trecho é transcrito (whisper) para conferir a letra antes do render final.
