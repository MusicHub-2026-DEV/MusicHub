# Trilha do pitch: músicas e efeitos

Cada música é de um artista ou álbum que aparece na tela naquele momento. Os efeitos são aplicados pelo HyperFrames (`data-fx-chain` + `data-automation`) e seguem o que acontece no vídeo: um clique, um zoom, uma troca de tela.

| # | Tempo | Música · Artista | Trecho | Na tela | Efeito |
|---|---|---|---|---|---|
| 1 | 0 – 13 s | Seven Nation Army · The White Stripes | 0:00,5, o riff | Pergunta e logo | A bateria entra junto com o logo. Sai antes da voz. |
| 2 | 13 – 29 s | This I Love · Guns N' Roses | 2:33, **solo** | Login e cadastro | Sozinha até "Criar sua conta". |
| 3 | 28 – 39 s | Dracula · Tame Impala & JENNIE | 1:26, "Run from the sunlight" no clique em Buscar | Busca "Dracula" | Pequena, como alto-falante de celular, enquanto digita. Abre inteira no "Buscar". |
| 4 | 38 – 46 s | See You Again · Tyler, The Creator | 0:51 "Can I get a kiss" | Card Flower Boy | Limpa. |
| 5 | 45 – 54 s | Flower in a Hurricane · Justice feat. Tame Impala, SZA, King Gizzard | 1:00, refrão | Capa do The Slow Rush | Limpa. |
| 6 | 54 – 63 s | 505 · Arctic Monkeys | 2:28 "But I crumble completely" | Carrossel | Limpa. |
| 7 | 63 – 71 s | Choosin' Texas · Ella Langley | 0:41 "I got a spark, she's from Texas" | 1º do Top 10 | Sintonia (faixa estreita que abre). |
| 8 | 71 – 78 s | Tá OK · Dennis & MC Kevin o Chris | 0:36,5 a 0:44,3, **só o beat** | Card Alegre | Sintonia. |
| 9 | 78 – 87 s | Creep · Radiohead | 0:59 "But I'm a creep, I'm a weirdo" | Card Triste | Sintonia. |
| 10 | 86 – 94 s | Garota de Ipanema · Tom Jobim | 1:30, instrumental | Card Cansado | Sintonia. |
| 11 | 94 – 100 s | SICKO MODE · Travis Scott | 0:58, a troca de beat (sai antes da voz em 1:04,7) | Card Fit | Sintonia. |
| 12 | 99 – 111 s | The Less I Know the Better · Tame Impala | 0:09,4, intro de baixo (sem voz) | Página do Tame Impala | Filtro abre. Grave no "Seguir". |
| 13 | 111 – 119 s | Do I Wanna Know? · Arctic Monkeys | 0:00,5, o riff | Minhas playlists | Limpa. |
| 14 | 118 – 127 s | See You Again *(trocar por música nova)* | 1:02 | Filtro Privadas | Sintonia. |
| 15 | 126 – 135 s | Do I Wanna Know? *(trocar por música nova)* | 1:11 | Filtro Públicas | Sintonia. |
| 16 | 134 – 142 s | Come Together · The Beatles | 1:09 "Come together, right now" | Filtro Todas (Clássicos) | Sintonia. |
| 17 | 142 – 156 s | This I Love · Guns N' Roses | 3:36, o alto do **solo** (sai antes da voz em 3:51) | Nova playlist → final | Reverb no clique. Some no fim. |

Sem narração. Uma música por vez: a tela segura parada no elemento da música enquanto ela toca sozinha. Entre uma e a próxima há só 0,25 s de sobreposição.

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
- **Tá OK:** só o beat (a voz entra em 0:44,6).
- **This I Love:** só o solo (2:33 a 3:50; a voz volta em 3:51).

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
