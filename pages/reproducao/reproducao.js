/* =====================================================
   REPRODUÇÃO
   O mesmo player funciona com duas fontes:
   - "mp3":     arquivo próprio (HTMLAudioElement)
   - "spotify": faixa do Spotify (iFrame API do Embed)
   Cada fonte é um "motor" com os mesmos métodos, então a
   tela não precisa saber de qual fonte a música vem.
   ===================================================== */

// ---------- FILA DE FAIXAS ----------
// No MVC o servidor pode gerar esta lista. Para cada faixa escolha a `fonte`:
//   fonte: "mp3"     -> usa `mp3` (caminho do arquivo)
//   fonte: "spotify" -> usa `spotify` (URI: "spotify:track:ID_DA_FAIXA")
const FILA = [
    {
        titulo: "Mardy Bum",
        artista: "Arctic Monkeys",
        capa: "../../Assets/Images/wpstwianAlbumImage.svg",
        fonte: "mp3",
        mp3: "../../Assets/Audio/mardyBum.mp3",
        spotify: "spotify:track:COLE_O_ID_AQUI",
    },
];

// ---------- ELEMENTOS ----------
const $ = (seletor, raiz = document) => raiz.querySelector(seletor);

const tela = {
    fundo: $("#fundoBlur"),
    capaAlbum: $("#capaAlbum"),
    spotifyCartao: $("#spotifyEmbed"),
    spotifyAlvo: $("#spotifyAlvo"),
    toast: $("#toast"),
};

const player = {
    capa: $(".player-capa"),
    titulo: $(".player-textos strong"),
    artista: $(".player-textos span"),
    play: $(".player-play"),
    aleatorio: $('[aria-label="Aleatório"]'),
    anterior: $('[aria-label="Anterior"]'),
    voltar: $('[aria-label="Voltar 5 segundos"]'),
    avancar: $('[aria-label="Avançar 5 segundos"]'),
    proxima: $('[aria-label="Próxima"]'),
    repetir: $('[aria-label="Repetir"]'),
    tempoAtual: $(".player-progresso span:first-child"),
    tempoTotal: $(".player-progresso span:last-child"),
    barra: $(".player-progresso .barra"),
    volume: $(".barra-volume"),
    blocoVolume: $(".player-volume"),
    iconeVolume: $(".player-volume i"),
};

// ---------- AUXILIARES ----------
const formatar = (s) => `${Math.floor(s / 60)}:${String(Math.floor(s % 60)).padStart(2, "0")}`;

// a parte roxa da barra vem da variável --progresso (0% a 100%)
function pintarBarra(input, valor, maximo) {
    input.style.setProperty("--progresso", `${maximo ? (valor / maximo) * 100 : 0}%`);
}

let temporizadorToast;
function mostrarToast(msg) {
    tela.toast.textContent = msg;
    tela.toast.classList.add("visivel");
    clearTimeout(temporizadorToast);
    temporizadorToast = setTimeout(() => tela.toast.classList.remove("visivel"), 4000);
}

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
    audio.addEventListener("ended", () => ev.terminou());
    audio.addEventListener("error", () => ev.erro("Não foi possível carregar o arquivo de áudio (MP3)."));

    return {
        temVolume: true,
        carregar(faixa) {
            audio.src = faixa.mp3;
            audio.load();
        },
        async tocar() {
            try {
                await audio.play();
            } catch (e) {
                if (e.name !== "AbortError") ev.erro("O navegador bloqueou a reprodução. Clique em play novamente.");
            }
        },
        pausar() { audio.pause(); },
        buscar(segundos) { audio.currentTime = segundos; },
        volume(v) { audio.volume = v / 100; },
        parar() {
            audio.pause();
            audio.removeAttribute("src");
            audio.load();
        },
    };
}

// =====================================================
// MOTOR 2: SPOTIFY (iFrame API do Embed)
// O Embed fica visível num cartão: é nele que o usuário entra na conta do
// Spotify (sem login, músicas tocam só como prévia). O volume não é controlável.
// =====================================================
function criarMotorSpotify(ev) {
    let controlador = null;
    let pronto = null;     // promessa: resolve quando o controlador existe
    let ultimaPosicao = 0;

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

    function ligar(c) {
        // position e duration chegam em milissegundos
        c.addListener("playback_update", (e) => {
            const { isPaused, position, duration } = e.data;
            const pos = position / 1000;
            const dur = duration / 1000;

            // fim da faixa: parou e voltou para o começo logo depois de chegar ao fim
            const terminou = isPaused && pos < 1 && dur > 0 && ultimaPosicao > dur - 2;
            ultimaPosicao = pos;

            ev.atualizar({ posicao: pos, duracao: dur, tocando: !isPaused });
            if (terminou) ev.terminou();
        });
    }

    return {
        temVolume: false,
        carregar(faixa) {
            tela.spotifyCartao.hidden = false;
            ultimaPosicao = 0;

            if (controlador) {
                controlador.loadUri(faixa.spotify);
                return;
            }
            pronto = carregarApi()
                .then((IFrameAPI) => new Promise((resolve) => {
                    IFrameAPI.createController(
                        tela.spotifyAlvo,
                        { uri: faixa.spotify, width: "100%", height: 80 },
                        (c) => { controlador = c; ligar(c); resolve(); }
                    );
                }))
                .catch(() => ev.erro("Não foi possível carregar o Spotify."));
        },
        async tocar() {
            await pronto;
            controlador?.resume(); // se ainda não começou, o resume inicia a reprodução
        },
        pausar() { controlador?.pause(); },
        buscar(segundos) { controlador?.seek(Math.floor(segundos)); },
        volume() { /* o Embed não tem controle de volume */ },
        parar() {
            controlador?.pause();
            tela.spotifyCartao.hidden = true;
        },
    };
}

// ---------- ESTADO ----------
let atual = 0;            // índice da faixa na FILA
let fonteAtual = null;    // "mp3" ou "spotify"
let posicao = 0;          // segundos
let duracao = 0;          // segundos
let tocando = false;
let aleatorio = false;
let repetir = false;
let arrastando = false;   // true enquanto o usuário arrasta a barra

// cada motor só pode atualizar a tela se for o motor da faixa atual
const eventosDe = (nome) => ({
    atualizar(e) {
        if (nome !== fonteAtual) return;
        posicao = e.posicao;
        duracao = e.duracao;
        tocando = e.tocando;
        renderPlay();
        renderProgresso();
    },
    terminou() { if (nome === fonteAtual) terminouFaixa(); },
    erro(msg) {
        if (nome !== fonteAtual) return;
        tocando = false;
        renderPlay();
        mostrarToast(msg);
    },
});

const motores = {
    mp3: criarMotorMp3(eventosDe("mp3")),
    spotify: criarMotorSpotify(eventosDe("spotify")),
};
const motor = () => motores[fonteAtual];

// ---------- TELA ----------
function renderPlay() {
    $("i", player.play).className = tocando ? "fa-solid fa-pause" : "fa-solid fa-play";
    player.play.setAttribute("aria-label", tocando ? "Pausar" : "Tocar");
}

function renderProgresso() {
    const dur = Math.floor(duracao);
    player.tempoTotal.textContent = formatar(dur);
    player.barra.max = dur || 1;
    player.barra.disabled = !dur; // sem duração conhecida não dá para buscar

    if (!arrastando) {
        player.barra.value = Math.floor(posicao);
        player.tempoAtual.textContent = formatar(posicao);
    }
    pintarBarra(player.barra, Number(player.barra.value), dur || 1);
}

function renderFaixa(f) {
    player.titulo.textContent = f.titulo;
    player.artista.textContent = f.artista;
    player.capa.src = f.capa;
    tela.capaAlbum.src = f.capa;
    tela.capaAlbum.alt = `Capa de ${f.titulo}, de ${f.artista}`;
    tela.fundo.style.backgroundImage = `url("${f.capa}")`;
    document.title = `${f.titulo} - Music Hub`;
    document.body.classList.toggle("fonte-spotify", f.fonte === "spotify");

    // volume só existe para MP3
    const temVolume = motores[f.fonte].temVolume;
    player.volume.disabled = !temVolume;
    player.blocoVolume.classList.toggle("sem-volume", !temVolume);
    player.blocoVolume.title = temVolume ? "" : "O volume do Spotify é controlado pelo aparelho";
}

// ---------- NAVEGAÇÃO ENTRE FAIXAS ----------
function proximoIndice() {
    if (aleatorio && FILA.length > 1) {
        let i;
        do { i = Math.floor(Math.random() * FILA.length); } while (i === atual);
        return i;
    }
    return (atual + 1) % FILA.length;
}

async function irPara(indice, tocar = true) {
    const faixa = FILA[indice];

    if (fonteAtual) motor().parar(); // para a faixa anterior (de qualquer fonte)

    atual = indice;
    fonteAtual = faixa.fonte;
    posicao = 0;
    duracao = 0;
    tocando = false;

    renderFaixa(faixa);
    renderPlay();
    renderProgresso();

    motor().volume(Number(player.volume.value));
    motor().carregar(faixa);
    if (tocar) await motor().tocar();
}

function terminouFaixa() {
    const ultima = atual === FILA.length - 1;
    if (!aleatorio && ultima && !repetir) irPara(0, false); // fim da fila: volta ao início, parado
    else irPara(proximoIndice());
}

function alternarPlay() {
    if (tocando) motor().pausar();
    else motor().tocar();
}

// ---------- EVENTOS DO PLAYER ----------
player.play.addEventListener("click", alternarPlay);
player.proxima.addEventListener("click", () => irPara(proximoIndice(), tocando));

player.anterior.addEventListener("click", () => {
    if (posicao > 3 || atual === 0) motor().buscar(0); // passou de 3s (ou é a primeira): volta ao início
    else irPara(atual - 1, tocando);
});

player.voltar.addEventListener("click", () => motor().buscar(Math.max(0, posicao - 5)));

player.avancar.addEventListener("click", () => {
    if (duracao && posicao + 5 >= duracao) terminouFaixa();
    else motor().buscar(posicao + 5);
});

player.aleatorio.addEventListener("click", () => {
    aleatorio = !aleatorio;
    player.aleatorio.classList.toggle("ativo", aleatorio);
    player.aleatorio.setAttribute("aria-pressed", String(aleatorio));
});

player.repetir.addEventListener("click", () => {
    repetir = !repetir;
    player.repetir.classList.toggle("ativo", repetir);
    player.repetir.setAttribute("aria-pressed", String(repetir));
});

// barra: enquanto arrasta só mostra o tempo; ao soltar, busca de verdade
player.barra.addEventListener("input", () => {
    arrastando = true;
    const v = Number(player.barra.value);
    player.tempoAtual.textContent = formatar(v);
    pintarBarra(player.barra, v, Number(player.barra.max));
});

player.barra.addEventListener("change", () => {
    arrastando = false;
    motor().buscar(Number(player.barra.value));
});

player.volume.addEventListener("input", () => {
    const v = Number(player.volume.value);
    pintarBarra(player.volume, v, 100);
    player.iconeVolume.className = v === 0 ? "fa-solid fa-volume-xmark"
        : v < 50 ? "fa-solid fa-volume-low"
        : "fa-solid fa-volume-high";
    motor().volume(v);
});

// atalhos: espaço = play/pause, setas = ±5 segundos
document.addEventListener("keydown", (e) => {
    if (e.target.closest("input, button, a, textarea, select")) return;
    if (e.code === "Space") { e.preventDefault(); alternarPlay(); }
    if (e.code === "ArrowLeft") player.voltar.click();
    if (e.code === "ArrowRight") player.avancar.click();
});

// ---------- INÍCIO ----------
pintarBarra(player.volume, Number(player.volume.value), 100);
irPara(0, false); // carrega a primeira faixa, sem tocar (navegadores bloqueiam autoplay)
