/* =====================================================
   PLAYER GLOBAL (vem de pages/reproducao)
   A barra fixa no rodapé é criada no primeiro play, em qualquer tela,
   a partir do <template id="tpl-player"> do _Layout.

   COMO USAR NUMA VIEW
   Qualquer botão com data-tocar (Spotify) ou data-audio (MP3 próprio) vira play/pause:
     <button type="button"
         data-tocar="spotify:track:ID"         URI do Spotify (track, album, artist ou playlist)
         data-audio="/audio/musica.mp3"        opcional: arquivo próprio (Musica.CaminhoAudio); tem prioridade
         data-nome="Nome" data-artista="Artista" data-capa="/capa.jpg">
         <i class="fa-solid fa-play"></i> <span>Ouvir</span>
     </button>

   OPCIONAIS no botão: data-id-musica (id no banco, habilita o "+" de curtir), data-url-album e data-url-artista
   (links na tela de reprodução). Num elemento com data-fila: data-playlist-nome / data-playlist-url / data-playlist-propria
   fazem a tela mostrar "Tocando de sua playlist: nome".

   LINHAS DE MÚSICA (filhas diretas de um data-fila): um clique destaca, duplo clique ou o ▶ da linha toca.

   FILA: os botões dentro de um elemento com data-fila formam a fila (próxima/anterior/aleatório),
   na ordem da página. Um botão com data-fila-de="#id" toca a fila desse elemento desde o começo
   (é o play grande do álbum e da playlist).

   O mesmo player funciona com duas fontes, cada uma é um "motor" com os mesmos métodos:
   - "mp3":     HTMLAudioElement
   - "spotify": iFrame API do Embed, invisível em #player-spotify (sem login no Spotify toca só a prévia de 30 s)
   ===================================================== */

(() => {
    const SELETOR_BOTAO = "[data-tocar], [data-audio], [data-fila-de]";
    const CHAVE_SESSAO = "musichub-player";
    const CAPA_PADRAO = "/images/user.svg";
    // sem login no MusicHub toca só a prévia: os primeiros 30 s de cada faixa (mesmo logado no Spotify).
    // ponytail: o limite é só no navegador, quem mexer no JS passa dele; para travar de verdade, só servindo o áudio pelo servidor
    const PREVIA = 30;
    const logado = () => !!document.body.dataset.usuario;
    let avisouPrevia = false;

    // ---------- AUXILIARES ----------
    const $ = (seletor, raiz = document) => raiz.querySelector(seletor);
    const formatar = (s) => `${Math.floor(s / 60)}:${String(Math.floor(s % 60)).padStart(2, "0")}`;

    // a parte roxa da barra vem da variável --progresso (0% a 100%)
    function pintarBarra(input, valor, maximo) {
        input.style.setProperty("--progresso", `${maximo ? (valor / maximo) * 100 : 0}%`);
    }

    const avisar = (msg, duracao) => window.mostrarToast?.(msg, duracao);

    // lê a faixa direto dos data-* do botão
    function faixaDoBotao(botao) {
        const d = botao.dataset;
        return {
            spotify: d.tocar || null,
            mp3: d.audio || null,
            nome: d.nome || "Música",
            artista: d.artista || "",
            capa: d.capa || CAPA_PADRAO,
            idMusica: d.idMusica ? Number(d.idMusica) : null, // id no banco: sem ele não dá para curtir (o "+" some)
            urlAlbum: d.urlAlbum || null,     // a tela de reprodução leva o título ao álbum
            urlArtista: d.urlArtista || null, // e o nome do artista à página do artista
        };
    }

    // de onde a fila veio: se o container é uma playlist, a tela de reprodução avisa e linka para ela
    function contextoDe(container) {
        const d = container?.dataset;
        if (!d?.playlistNome) return null;
        return { nome: d.playlistNome, url: d.playlistUrl || null, propria: d.playlistPropria === "true" };
    }

    // escreve o texto no elemento; com endereço, vira link
    function escreverLink(elemento, texto, url) {
        elemento.textContent = "";
        if (!url) {
            elemento.textContent = texto;
            return;
        }
        const link = document.createElement("a");
        link.href = url;
        link.textContent = texto;
        elemento.appendChild(link);
    }

    const fonteDe = (f) => (f.mp3 ? "mp3" : "spotify");
    const chaveDe = (f) => f.mp3 || f.spotify; // identifica a faixa para marcar o botão certo
    const botoesDaFila = (container) => [...container.querySelectorAll("[data-tocar], [data-audio]")];

    // =====================================================
    // MOTOR 1: ARQUIVO MP3
    // =====================================================
    function criarMotorMp3(ev) {
        const audio = new Audio();
        audio.preload = "metadata";

        const emitir = () => ev.atualizar({
            posicao: audio.currentTime || 0,
            duracao: Number.isFinite(audio.duration) ? audio.duration : 0,
            tocando: !audio.paused && !audio.ended,
        });

        ["timeupdate", "loadedmetadata", "durationchange", "play", "pause", "seeked"]
            .forEach((nome) => audio.addEventListener(nome, emitir));

        // antes dos metadados o navegador ignora o currentTime: a posição pedida fica aqui até eles chegarem.
        // Um listener só, que a troca de faixa zera; assim a busca de uma faixa não vaza para a próxima
        let buscaPendente = null;
        audio.addEventListener("loadedmetadata", () => {
            if (buscaPendente !== null) audio.currentTime = buscaPendente;
            buscaPendente = null;
        });
        audio.addEventListener("ended", () => ev.terminou());
        audio.addEventListener("error", () => {
            if (audio.getAttribute("src")) ev.erro("Não foi possível carregar o arquivo de áudio.");
        });

        return {
            temVolume: true,
            carregar(faixa, posicao = 0) {
                buscaPendente = null;
                audio.src = faixa.mp3;
                audio.load();
                if (posicao) this.buscar(posicao);
            },
            async tocar() {
                try {
                    await audio.play();
                } catch (e) {
                    if (e.name !== "AbortError") ev.erro("O navegador bloqueou a reprodução. Clique em play novamente.");
                }
            },
            pausar() { audio.pause(); },
            buscar(segundos) {
                if (audio.readyState >= 1) audio.currentTime = segundos;
                else buscaPendente = segundos;
            },
            volume(v) { audio.volume = v / 100; },
            parar() {
                audio.pause();
                audio.removeAttribute("src");
                audio.load();
            },
        };
    }

    // =====================================================
    // MOTOR 2: SPOTIFY (iFrame API do Embed, invisível no canto da tela)
    // O volume não é controlável pelo site.
    // =====================================================
    function criarMotorSpotify(ev) {
        const alvo = document.getElementById("player-spotify");
        let controlador = null;
        let pronto = null;          // promessa: resolve quando o controlador existe
        let querTocar = false;      // dar play assim que a faixa terminar de carregar
        let carregando = false;
        let posicaoInicial = 0;     // voltar para este ponto quando começar (troca de página)
        let ultimaPosicao = 0;
        let uriAtual = "";
        let primeiraDoContexto = null; // no "Ouvir" do artista: a 1ª faixa que o Embed tocou
        let tempoLimite = null;

        function carregarApi() {
            return new Promise((resolve, reject) => {
                if (window.IFrameAPISpotify) return resolve(window.IFrameAPISpotify);

                // precisa existir ANTES de o script do Spotify carregar
                window.onSpotifyIframeApiReady = (IFrameAPI) => {
                    window.IFrameAPISpotify = IFrameAPI;
                    resolve(IFrameAPI);
                };
                const script = document.createElement("script");
                script.src = "https://open.spotify.com/embed/iframe-api/v1";
                script.async = true;
                script.onerror = () => reject(new Error("api"));
                document.head.appendChild(script);
            });
        }

        function falhou() {
            carregando = false;
            querTocar = false;
            ev.erro("Não foi possível tocar agora. Tente de novo.");
        }

        function ligar(c) {
            // a faixa só pode começar depois que o player terminou de carregar
            c.addListener("ready", () => { if (querTocar) c.play(); });

            // position e duration chegam em milissegundos
            c.addListener("playback_update", (e) => {
                const { isPaused, position, duration, playingURI } = e.data;
                const pos = position / 1000;
                const dur = duration / 1000;

                // Logo depois do loadUri o Embed ainda manda eventos da faixa anterior (tocando, com o tempo dela).
                // O playingURI diz qual faixa está tocando de verdade: enquanto não for a que pedimos, o evento é ignorado
                // e a barra continua "carregando" em 0:00, em vez de mostrar o tempo da música antiga.
                if (uriAtual.startsWith("spotify:track:") && playingURI && playingURI !== uriAtual) return;

                // "Ouvir" do artista (spotify:artist:...) faz o Embed emendar outras músicas dele sozinho.
                // Pela regra do site, ali toca só uma faixa: quando o Embed troca de faixa, paramos.
                if (uriAtual.startsWith("spotify:artist:") && playingURI && !isPaused) {
                    primeiraDoContexto ??= playingURI;
                    if (playingURI !== primeiraDoContexto) {
                        c.pause();
                        ev.terminou();
                        return;
                    }
                }

                if (carregando && !isPaused) {
                    carregando = false;
                    querTocar = false;
                    clearTimeout(tempoLimite);
                    if (logado() && dur > 0 && dur <= 31) avisar("Tocando a prévia de 30 s (entre no Spotify neste navegador para ouvir inteira)", 4000);
                    if (posicaoInicial) {
                        c.seek(Math.floor(posicaoInicial));
                        posicaoInicial = 0;
                    }
                }

                // fim da faixa: parou e voltou para o começo logo depois de chegar ao fim
                const terminou = isPaused && pos < 1 && dur > 0 && ultimaPosicao > dur - 2;
                ultimaPosicao = pos;

                ev.atualizar({ posicao: pos, duracao: dur, tocando: !isPaused, carregando });
                if (terminou) ev.terminou();
            });
        }

        return {
            temVolume: false,
            carregar(faixa, posicao = 0) {
                ultimaPosicao = 0;
                primeiraDoContexto = null;
                uriAtual = faixa.spotify;
                posicaoInicial = posicao;

                if (controlador) {
                    controlador.loadUri(faixa.spotify);
                    return;
                }
                // o player ainda está sendo criado (clicaram em outra faixa antes de terminar): troca quando ficar pronto
                if (pronto) {
                    pronto.then(() => controlador?.loadUri(faixa.spotify));
                    return;
                }
                pronto = carregarApi()
                    .then((IFrameAPI) => new Promise((resolve) => {
                        IFrameAPI.createController(alvo, { uri: faixa.spotify, width: 300, height: 80 },
                            (c) => { controlador = c; ligar(c); resolve(); });
                    }))
                    .catch(() => {
                        // sem isso o player do Spotify ficava morto até recarregar a página: o próximo play tenta criar de novo
                        pronto = null;
                        falhou();
                    });
            },
            tocar() {
                // já tocou antes (estava pausada): é só continuar
                if (!carregando && controlador && !querTocar && ultimaPosicao > 0) {
                    controlador.resume();
                    return;
                }
                // primeira vez desta faixa: o listener "ready" dá o play quando ela terminar de carregar
                querTocar = true;
                carregando = true;
                ev.atualizar({ carregando: true });
                clearTimeout(tempoLimite);
                tempoLimite = setTimeout(falhou, 15000);
            },
            pausar() { controlador?.pause(); },
            buscar(segundos) { controlador?.seek(Math.floor(segundos)); },
            volume() { /* o Embed não tem controle de volume */ },
            parar() {
                querTocar = false;
                carregando = false;
                clearTimeout(tempoLimite);
                controlador?.pause();
            },
        };
    }

    // =====================================================
    // ESTADO
    // =====================================================
    const estado = {
        fila: [],            // faixas: { spotify, mp3, nome, artista, capa }
        atual: 0,            // índice na fila
        origem: null,        // seletor do data-fila que gerou a fila (para marcar o play grande)
        contexto: null,      // { nome, url, propria } quando a fila é uma playlist; senão null
        posicao: 0,          // segundos
        duracao: 0,          // segundos
        tocando: false,
        carregando: false,
        carregada: false,    // a faixa atual já foi entregue ao motor?
        aleatorio: false,
        repetir: false,
        volume: 75,
    };
    let arrastando = false;  // true enquanto o usuário arrasta a barra de progresso
    let fonteAtual = null;   // "mp3" ou "spotify"
    let ui = null;           // elementos da barra (null até o primeiro play)
    let curtidas = null;     // Set com os ids das músicas curtidas (null até o servidor responder)

    const faixaAtual = () => estado.fila[estado.atual];

    // cada motor só pode mexer na tela se for o motor da faixa atual
    const eventosDe = (nome) => ({
        atualizar(e) {
            // sem faixa entregue ao motor, o evento é resto da faixa anterior (ex.: a prévia que acabou de ser parada)
            if (nome !== fonteAtual || !estado.carregada) return;
            if (e.posicao !== undefined) estado.posicao = e.posicao;
            // na prévia a barra vai só até 0:30, então também não dá para pular para depois dela
            if (e.duracao !== undefined) estado.duracao = logado() ? e.duracao : Math.min(e.duracao, PREVIA);
            if (e.tocando !== undefined) estado.tocando = e.tocando;
            estado.carregando = !!e.carregando;
            renderPlay();
            renderProgresso();
            // acabou a prévia: segue a fila como se a faixa tivesse terminado
            if (!logado() && estado.tocando && estado.posicao >= PREVIA) avancar();
        },
        terminou() { if (nome === fonteAtual) avancar(); },
        erro(msg) {
            if (nome !== fonteAtual) return;
            estado.tocando = false;
            estado.carregando = false;
            renderPlay();
            avisar(msg, 4000);
        },
    });

    const motores = {
        mp3: criarMotorMp3(eventosDe("mp3")),
        spotify: criarMotorSpotify(eventosDe("spotify")),
    };
    const motor = () => motores[fonteAtual];

    // =====================================================
    // BARRA (criada no primeiro play)
    // =====================================================
    function criarBarra() {
        if (ui) return;

        const tpl = document.getElementById("tpl-player");
        document.body.appendChild(tpl.content.cloneNode(true));
        document.body.classList.add("com-player");

        const barra = $(".player");
        const tela = $(".reproducao");
        ui = {
            barra, tela,
            capa: $(".player-capa", barra),
            titulo: $(".player-textos strong", barra),
            artista: $(".player-textos span", barra),
            abrir: $(".player-abrir", barra),
            curtir: $(".player-curtir", barra), // null para quem não está logado
            play: $(".player-play", barra),
            aleatorio: $('[data-acao="aleatorio"]', barra),
            anterior: $('[data-acao="anterior"]', barra),
            voltar: $('[data-acao="voltar"]', barra),
            avancar: $('[data-acao="avancar"]', barra),
            proxima: $('[data-acao="proxima"]', barra),
            repetir: $('[data-acao="repetir"]', barra),
            tempoAtual: $(".player-progresso span:first-child", barra),
            tempoTotal: $(".player-progresso span:last-child", barra),
            progresso: $(".player-progresso .barra", barra),
            volume: $(".barra-volume", barra),
            blocoVolume: $(".player-volume", barra),
            iconeVolume: $(".player-volume i", barra),
            telaContexto: $(".reproducao-contexto", tela),
            telaFundo: $(".reproducao-fundo", tela),
            telaCapa: $(".reproducao-capa", tela),
            telaTitulo: $(".reproducao-textos strong", tela),
            telaArtista: $(".reproducao-textos span", tela),
            telaFechar: $(".reproducao-fechar", tela),
        };

        ligarEventosDaBarra();
        ui.volume.value = estado.volume;
        mudarVolume(estado.volume);
        renderModos();
        carregarCurtidas();
    }

    // =====================================================
    // CURTIR ("+" na barra): grava em "Músicas Curtidas" (PlaylistController.Curtir)
    // =====================================================
    async function carregarCurtidas() {
        if (!ui.curtir) return; // não está logado
        try {
            const resp = await fetch("/Playlist/Curtidas", { headers: { Accept: "application/json" } });
            if (!resp.ok) return;
            curtidas = new Set(await resp.json());
            renderCurtir();
        } catch { /* sem a lista o "+" fica escondido, a música toca normalmente */ }
    }

    // "+" quando não está nas curtidas, "✓" quando está; escondido se a faixa não tem id no banco
    function renderCurtir() {
        if (!ui?.curtir) return;
        const f = faixaAtual();
        const pode = !!f?.idMusica && curtidas !== null;
        ui.curtir.hidden = !pode;
        if (!pode) return;

        const curtida = curtidas.has(f.idMusica);
        $("i", ui.curtir).className = curtida ? "fa-solid fa-check" : "fa-solid fa-plus";
        ui.curtir.setAttribute("aria-pressed", String(curtida));
        ui.curtir.setAttribute("aria-label", curtida ? "Remover de Músicas Curtidas" : "Adicionar a Músicas Curtidas");
        ui.curtir.title = curtida ? "Remover de Músicas Curtidas" : "Adicionar a Músicas Curtidas";
    }

    async function alternarCurtida() {
        const f = faixaAtual();
        if (!f?.idMusica || curtidas === null || ui.curtir.disabled) return;

        const token = $('input[name="__RequestVerificationToken"]', ui.barra)?.value ?? "";
        ui.curtir.disabled = true;
        try {
            const resp = await fetch("/Playlist/Curtir", {
                method: "POST",
                headers: { Accept: "application/json" },
                body: new URLSearchParams({ idMusica: f.idMusica, __RequestVerificationToken: token }),
            });
            if (!resp.ok) throw new Error(resp.status);

            const { curtida } = await resp.json();
            if (curtida) curtidas.add(f.idMusica);
            else curtidas.delete(f.idMusica);
            avisar(curtida ? "Adicionada a Músicas Curtidas" : "Removida de Músicas Curtidas", 2500);
        } catch {
            avisar("Não foi possível atualizar suas curtidas. Tente de novo.", 3500);
        } finally {
            ui.curtir.disabled = false;
            renderCurtir();
        }
    }

    function renderFaixa() {
        const f = faixaAtual();
        ui.titulo.textContent = f.nome;
        ui.artista.textContent = f.artista;
        ui.capa.src = f.capa;
        ui.abrir.setAttribute("aria-label", `Abrir tela de reprodução de ${f.nome}`);
        renderCurtir();

        ui.telaFundo.src = f.capa;
        ui.telaCapa.src = f.capa;
        ui.telaCapa.alt = `Capa de ${f.nome}${f.artista ? `, de ${f.artista}` : ""}`;
        escreverLink(ui.telaTitulo, f.nome, f.urlAlbum);
        escreverLink(ui.telaArtista, f.artista, f.urlArtista);

        // "Tocando de sua playlist: nome" só aparece quando a fila veio de uma playlist
        const contexto = estado.contexto;
        ui.telaContexto.hidden = !contexto;
        ui.telaContexto.textContent = "";
        if (contexto) {
            ui.telaContexto.append(contexto.propria ? "Tocando de sua playlist: " : "Tocando da playlist: ");
            const nome = document.createElement(contexto.url ? "a" : "strong");
            nome.textContent = contexto.nome;
            if (contexto.url) nome.href = contexto.url;
            ui.telaContexto.append(nome);
        }

        // volume só existe para MP3
        const temVolume = motores[fonteDe(f)].temVolume;
        ui.volume.disabled = !temVolume;
        ui.blocoVolume.classList.toggle("sem-volume", !temVolume);
        ui.blocoVolume.title = temVolume ? "" : "O volume do Spotify é controlado pelo aparelho";

        // com uma faixa só (ou um álbum/playlist inteiro do Spotify) não há anterior/próxima
        const umaSo = estado.fila.length < 2;
        ui.anterior.disabled = umaSo && fonteDe(f) === "spotify" && !f.spotify.startsWith("spotify:track:");
        ui.proxima.disabled = umaSo;
    }

    function renderPlay() {
        if (!ui) return;
        const icone = estado.carregando ? "fa-solid fa-spinner fa-spin"
            : estado.tocando ? "fa-solid fa-pause" : "fa-solid fa-play";
        $("i", ui.play).className = icone;
        ui.play.setAttribute("aria-label", estado.tocando ? "Pausar" : "Tocar");
        atualizarBotoesDaPagina();
    }

    function renderProgresso() {
        if (!ui) return;
        const dur = Math.floor(estado.duracao);
        ui.tempoTotal.textContent = formatar(dur);
        ui.progresso.max = dur || 1;
        ui.progresso.disabled = !dur; // sem duração conhecida não dá para buscar

        if (!arrastando) {
            ui.progresso.value = Math.floor(estado.posicao);
            ui.tempoAtual.textContent = formatar(estado.posicao);
        }
        pintarBarra(ui.progresso, Number(ui.progresso.value), dur || 1);
    }

    function renderModos() {
        ui.aleatorio.classList.toggle("ativo", estado.aleatorio);
        ui.aleatorio.setAttribute("aria-pressed", String(estado.aleatorio));
        ui.repetir.classList.toggle("ativo", estado.repetir);
        ui.repetir.setAttribute("aria-pressed", String(estado.repetir));
    }

    // os botões de play da página mostram ⏸ / carregando só se forem da faixa (ou da fila) que está tocando
    function atualizarBotoesDaPagina() {
        const f = faixaAtual();
        const chave = f ? chaveDe(f) : null;

        document.querySelectorAll(SELETOR_BOTAO).forEach((botao) => {
            const esse = botao.dataset.filaDe
                ? botao.dataset.filaDe === estado.origem
                : chaveDe(faixaDoBotao(botao)) === chave;

            const icone = botao.querySelector("i");
            const texto = botao.querySelector("span");
            const carregando = esse && estado.carregando;
            const tocando = esse && estado.tocando && !carregando;

            if (icone) {
                icone.className = carregando ? "fa-solid fa-spinner fa-spin"
                    : tocando ? "fa-solid fa-pause"
                    : "fa-solid fa-play";
            }

            // guarda o texto original ("Ouvir agora") para devolver depois.
            // Só em botão com ícone: nos cards de humor o "Alegre" continua "Alegre", o card só fica destacado
            if (texto && icone) {
                texto.dataset.original ??= texto.textContent;
                texto.textContent = carregando ? "Carregando..." : tocando ? "Pausar" : texto.dataset.original;
            }

            botao.classList.toggle("tocando", tocando || carregando);
            botao.setAttribute("aria-pressed", String(tocando));
        });
    }

    // =====================================================
    // NAVEGAÇÃO ENTRE FAIXAS
    // =====================================================
    function irPara(indice, tocar = true, posicao = 0) {
        if (fonteAtual && estado.carregada) motor().parar(); // para a faixa anterior (de qualquer fonte)

        estado.atual = indice;
        fonteAtual = fonteDe(faixaAtual());
        estado.posicao = posicao;
        estado.duracao = 0;
        estado.tocando = false;
        estado.carregando = false;
        estado.carregada = false;

        criarBarra();
        renderFaixa();
        renderPlay();
        renderProgresso();
        salvar();

        if (tocar) tocarAtual();
    }

    // entrega a faixa ao motor só na hora de tocar (assim o Spotify não carrega à toa ao trocar de página)
    function tocarAtual() {
        if (!logado() && !avisouPrevia) {
            avisouPrevia = true;
            avisar("Tocando a prévia de 30 s. Entre no MusicHub para ouvir as músicas inteiras.", 4000);
        }
        if (!estado.carregada) {
            motor().volume(estado.volume);
            motor().carregar(faixaAtual(), estado.posicao);
            estado.carregada = true;
        }
        motor().tocar();
    }

    function proximoIndice() {
        const n = estado.fila.length;
        if (estado.aleatorio && n > 1) {
            let i;
            do { i = Math.floor(Math.random() * n); } while (i === estado.atual);
            return i;
        }
        return (estado.atual + 1) % n;
    }

    // sem "Repetir", a fila acaba na última faixa (ou já na primeira, se só tem uma: o aleatório não tem o que sortear)
    function fimDaFila() {
        if (estado.repetir) return false;
        if (estado.fila.length < 2) return true;
        return !estado.aleatorio && estado.atual === estado.fila.length - 1;
    }

    // fim da fila: volta para a primeira faixa e para; senão segue para a próxima
    function avancar(tocar = true) {
        if (fimDaFila()) irPara(0, false);
        else irPara(proximoIndice(), tocar);
    }

    function alternarPlay() {
        if (estado.carregando) return;
        if (estado.tocando) motor().pausar();
        else tocarAtual();
    }

    function mudarVolume(v) {
        estado.volume = v;
        pintarBarra(ui.volume, v, 100);
        ui.iconeVolume.className = v === 0 ? "fa-solid fa-volume-xmark"
            : v < 50 ? "fa-solid fa-volume-low"
            : "fa-solid fa-volume-high";
        if (fonteAtual) motor().volume(v);
    }

    // =====================================================
    // TELA DE REPRODUÇÃO (capa grande, vinda de pages/reproducao)
    // É uma camada por cima da página, e não outra página, para a música não parar.
    // =====================================================
    const DURACAO_SAIDA = 300; // ms: tem que ser igual ao tempo da animação reproducao-sair (components.css)
    let temporizadorSaida = null;

    function abrirTela() {
        clearTimeout(temporizadorSaida); // abriu de novo no meio da saída
        ui.tela.classList.remove("saindo");
        ui.tela.hidden = false;
        document.body.classList.add("reproducao-aberta");
        ui.telaFechar.focus();
    }

    // a tela desce com animação (classe "saindo") e só então some de vez (hidden)
    function fecharTela() {
        if (!ui || ui.tela.hidden || ui.tela.classList.contains("saindo")) return;

        const tela = ui.tela;
        tela.classList.add("saindo");
        ui.abrir.focus();

        temporizadorSaida = setTimeout(() => {
            tela.hidden = true;
            tela.classList.remove("saindo");
            document.body.classList.remove("reproducao-aberta");
        }, DURACAO_SAIDA);
    }

    // =====================================================
    // EVENTOS
    // =====================================================
    function ligarEventosDaBarra() {
        ui.play.addEventListener("click", alternarPlay);
        ui.proxima.addEventListener("click", () => avancar(estado.tocando));

        ui.anterior.addEventListener("click", () => {
            // passou de 3 s (ou é a primeira): volta ao início da mesma faixa
            if (estado.posicao > 3 || estado.atual === 0) motor().buscar(0);
            else irPara(estado.atual - 1, estado.tocando);
        });

        ui.voltar.addEventListener("click", () => motor().buscar(Math.max(0, estado.posicao - 5)));
        ui.avancar.addEventListener("click", () => {
            if (estado.duracao && estado.posicao + 5 >= estado.duracao) avancar();
            else motor().buscar(estado.posicao + 5);
        });

        ui.aleatorio.addEventListener("click", () => { estado.aleatorio = !estado.aleatorio; renderModos(); salvar(); });
        ui.repetir.addEventListener("click", () => { estado.repetir = !estado.repetir; renderModos(); salvar(); });

        // barra: enquanto arrasta só mostra o tempo; ao soltar, busca de verdade
        ui.progresso.addEventListener("input", () => {
            arrastando = true;
            const v = Number(ui.progresso.value);
            ui.tempoAtual.textContent = formatar(v);
            pintarBarra(ui.progresso, v, Number(ui.progresso.max));
        });
        ui.progresso.addEventListener("change", () => {
            arrastando = false;
            motor().buscar(Number(ui.progresso.value));
        });

        ui.volume.addEventListener("input", () => mudarVolume(Number(ui.volume.value)));

        ui.curtir?.addEventListener("click", alternarCurtida);
        ui.abrir.addEventListener("click", abrirTela);
        ui.telaFechar.addEventListener("click", fecharTela);
    }

    // =====================================================
    // LINHAS DE MÚSICA (Top 10, busca e tabelas de álbum e playlist)
    // Um clique na linha só a destaca (classe "selecionada"). Para tocar: um clique no ▶ da linha
    // ou duplo clique na linha. Os botões grandes e os cards (Ouvir agora, humor) continuam tocando num clique.
    // =====================================================
    const SELETOR_LINHA = "[data-fila] > tr, [data-fila] > .top-item";
    const SELETOR_INTERATIVO = "a, button, input, select, textarea, label, form";

    function selecionarLinha(linha) {
        document.querySelectorAll(".selecionada").forEach((l) => l.classList.remove("selecionada"));
        linha?.classList.add("selecionada");
    }

    document.addEventListener("click", (evento) => {
        const alvo = evento.target;
        const botao = alvo.closest(SELETOR_BOTAO);

        if (!botao) {
            // links e botões da linha (remover, "+" de adicionar, nome do artista...) fazem o que já faziam
            if (alvo.closest(SELETOR_INTERATIVO)) return;
            // clique na linha destaca; clique fora de qualquer linha tira o destaque
            selecionarLinha(alvo.closest(SELETOR_LINHA));
            return;
        }

        // botão de formulário dentro da linha não é play: deixa o formulário enviar
        if (alvo.closest("form")) return;

        evento.preventDefault();

        // duplo clique no ▶ de uma linha: o 2º clique não pode pausar o que o 1º acabou de tocar
        if (evento.detail > 1 && botao.closest(SELETOR_LINHA)) return;

        tocarBotao(botao);
    });

    // duplo clique na linha toca a música (ou volta ao começo, se ela já é a que está tocando)
    document.addEventListener("dblclick", (evento) => {
        const alvo = evento.target;
        if (alvo.closest(SELETOR_INTERATIVO)) return;

        const linha = alvo.closest(SELETOR_LINHA);
        const botao = linha?.querySelector("[data-tocar], [data-audio]");
        if (!botao) return;

        selecionarLinha(linha);

        const faixa = faixaDoBotao(botao);
        if (ui && faixaAtual() && chaveDe(faixa) === chaveDe(faixaAtual())) {
            estado.posicao = 0;
            if (estado.carregada) motor().buscar(0);
            if (!estado.tocando) alternarPlay();
            return;
        }

        tocarBotao(botao);
    });

    // toca (ou pausa/continua) a faixa ou a fila que o botão representa
    function tocarBotao(botao) {
        // play grande: toca a fila inteira do elemento apontado (ou pausa/continua se já for ela)
        if (botao.dataset.filaDe) {
            if (estado.origem === botao.dataset.filaDe && ui) return alternarPlay();

            const container = document.querySelector(botao.dataset.filaDe);
            const botoes = container ? botoesDaFila(container) : [];
            if (botoes.length === 0) return;

            estado.fila = botoes.map(faixaDoBotao);
            estado.origem = botao.dataset.filaDe;
            estado.contexto = contextoDe(container);
            irPara(estado.aleatorio ? Math.floor(Math.random() * botoes.length) : 0);
            return;
        }

        // mesma faixa que já está no player: só pausa ou continua
        const faixa = faixaDoBotao(botao);
        if (ui && faixaAtual() && chaveDe(faixa) === chaveDe(faixaAtual())) {
            alternarPlay();
            return;
        }

        // faixa dentro de uma lista (data-fila): a fila vira a lista toda, começando nela
        const container = botao.closest("[data-fila]");
        if (container) {
            const botoes = botoesDaFila(container);
            estado.fila = botoes.map(faixaDoBotao);
            estado.origem = container.id ? `#${container.id}` : null;
            estado.contexto = contextoDe(container);
            irPara(botoes.indexOf(botao));
        } else {
            estado.fila = [faixa];
            estado.origem = null;
            estado.contexto = null;
            irPara(0);
        }
    }

    // atalhos: espaço = play/pause, setas = ±5 s, Esc fecha a tela de reprodução
    document.addEventListener("keydown", (e) => {
        if (!ui) return;
        if (e.key === "Escape") return fecharTela();
        if (e.target.closest("input, button, a, textarea, select, [contenteditable]")) return;
        if (e.code === "Space") { e.preventDefault(); alternarPlay(); }
        if (e.code === "ArrowLeft") ui.voltar.click();
        if (e.code === "ArrowRight") ui.avancar.click();
    });

    // =====================================================
    // TROCA DE PÁGINA
    // O site recarrega a cada página, então a música para. Guardamos fila e posição
    // na sessão para a barra voltar no mesmo ponto. Se estava tocando, tenta continuar sozinha;
    // se o navegador bloquear o autoplay, o player avisa e fica pausado esperando o play.
    // A barra só aparece depois do primeiro play e não some mais (não há botão de fechar).
    // O estado salvo é do usuário logado: ao entrar ou sair da conta, a página começa sem player.
    // =====================================================
    const usuario = document.body.dataset.usuario ?? "";

    function salvar() {
        if (!estado.fila.length) return;
        const { fila, atual, origem, contexto, posicao, aleatorio, repetir, volume, tocando } = estado;
        sessionStorage.setItem(CHAVE_SESSAO, JSON.stringify({ usuario, fila, atual, origem, contexto, posicao, aleatorio, repetir, volume, tocando }));
    }

    window.addEventListener("pagehide", salvar);

    function restaurar() {
        try {
            const salvo = JSON.parse(sessionStorage.getItem(CHAVE_SESSAO));
            if (!salvo?.fila?.length) return;
            if (salvo.usuario !== usuario) {
                sessionStorage.removeItem(CHAVE_SESSAO);
                return;
            }
            delete salvo.usuario;
            Object.assign(estado, salvo);
            // a fila de outra página não tem botões aqui, então o play grande não deve parecer ativo
            if (!estado.origem || !document.querySelector(estado.origem)) estado.origem = null;
            irPara(Math.min(salvo.atual, salvo.fila.length - 1), !!salvo.tocando, salvo.posicao || 0);
        } catch {
            sessionStorage.removeItem(CHAVE_SESSAO);
        }
    }

    restaurar();
})();
