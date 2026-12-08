/* =====================================================
   ALBUM VIEW - interações
   - tocar álbum / faixa (reprodução simulada, sem áudio)
   - player: play/pause, anterior/próxima, ±5s, barra, volume,
     aleatório e repetir
   - salvar álbum (precisa estar logado, como em criarPlaylist)
   - menu "mais opções" + aviso (toast)
   ===================================================== */

// O servidor deve renderizar <body data-logado="true"> quando houver sessão ativa.
// Isso é só para a interface: o servidor também precisa validar a ação de salvar.
const estaLogado = () => document.body.dataset.logado === "true";

// ---------- ELEMENTOS ----------
const $ = (seletor, raiz = document) => raiz.querySelector(seletor);

const btnPlayAlbum = $(".btn-play");
const btnSalvar = $("#btnSalvar");
const btnMais = $("#btnMais");
const menuMais = $("#menuMais");
const btnCopiar = $("#btnCopiar");
const toast = $("#toast");

const player = {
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
    iconeVolume: $(".player-volume i"),
};

// ---------- AUXILIARES ----------
const paraSegundos = (d) => {
    const [m, s] = d.split(":").map(Number);
    return m * 60 + s;
};
const formatar = (s) => `${Math.floor(s / 60)}:${String(s % 60).padStart(2, "0")}`;

// a barra roxa do CSS usa a variável --progresso (0% a 100%)
function pintarBarra(input, valor, maximo) {
    input.style.setProperty("--progresso", `${maximo ? (valor / maximo) * 100 : 0}%`);
}

let temporizadorToast;
function mostrarToast(msg) {
    toast.textContent = msg;
    toast.classList.add("visivel");
    clearTimeout(temporizadorToast);
    temporizadorToast = setTimeout(() => toast.classList.remove("visivel"), 3000);
}

// ---------- FAIXAS (lidas da própria tabela) ----------
const faixas = [...document.querySelectorAll(".tabela-musicas tbody tr")].map((linha) => ({
    linha,
    botao: $(".faixa-play", linha),
    titulo: $(".faixa strong", linha).textContent.trim(),
    duracao: paraSegundos($(".col-duracao", linha).textContent.trim()),
}));

// ---------- ESTADO ----------
let atual = 0;          // índice da faixa carregada no player
let segundos = 0;       // posição dentro da faixa
let tocando = false;
let aleatorio = false;
let repetir = false;
let timer = null;

player.artista.textContent = $(".album-artista span").textContent.trim();

// ---------- ATUALIZAÇÃO DA TELA ----------
function atualizarProgresso() {
    const total = faixas[atual].duracao;
    player.tempoAtual.textContent = formatar(segundos);
    player.barra.value = segundos;
    pintarBarra(player.barra, segundos, total);
}

function atualizarPlayer() {
    const f = faixas[atual];
    player.titulo.textContent = f.titulo;
    player.tempoTotal.textContent = formatar(f.duracao);
    player.barra.max = f.duracao;
    atualizarProgresso();

    // ícones e textos de acessibilidade dos botões de play
    const icone = tocando ? "fa-solid fa-pause" : "fa-solid fa-play";
    $("i", btnPlayAlbum).className = icone;
    $("i", player.play).className = icone;
    btnPlayAlbum.setAttribute("aria-label", tocando ? "Pausar álbum" : "Tocar álbum");
    player.play.setAttribute("aria-label", tocando ? "Pausar" : "Tocar");

    // destaca a faixa que está tocando na tabela
    faixas.forEach((x, i) => {
        const ativa = tocando && i === atual;
        x.linha.classList.toggle("tocando", ativa);
        $("i", x.botao).className = ativa ? "fa-solid fa-pause" : "fa-solid fa-play";
        x.botao.setAttribute("aria-label", `${ativa ? "Pausar" : "Tocar"} ${x.titulo}`);
    });
}

// ---------- REPRODUÇÃO (simulada: conta 1 segundo por vez) ----------
function pararTimer() {
    clearInterval(timer);
    timer = null;
}

function iniciarTimer() {
    pararTimer();
    timer = setInterval(() => {
        segundos++;
        if (segundos >= faixas[atual].duracao) terminouFaixa();
        else atualizarProgresso();
    }, 1000);
}

function proximoIndice() {
    if (aleatorio && faixas.length > 1) {
        let i;
        do { i = Math.floor(Math.random() * faixas.length); } while (i === atual);
        return i;
    }
    return (atual + 1) % faixas.length;
}

function irPara(indice, tocar = true) {
    atual = indice;
    segundos = 0;
    tocando = tocar;
    if (tocando) iniciarTimer(); else pararTimer();
    atualizarPlayer();
}

function terminouFaixa() {
    const ultima = atual === faixas.length - 1;
    if (!aleatorio && ultima && !repetir) {
        irPara(0, false); // fim do álbum: volta para a primeira faixa, parado
    } else {
        irPara(repetir && !aleatorio && ultima ? 0 : proximoIndice());
    }
}

function alternarPlay() {
    tocando = !tocando;
    if (tocando) iniciarTimer(); else pararTimer();
    atualizarPlayer();
}

// ---------- EVENTOS: tocar ----------
btnPlayAlbum.addEventListener("click", alternarPlay);
player.play.addEventListener("click", alternarPlay);

faixas.forEach((f, i) => {
    f.botao.addEventListener("click", () => (i === atual ? alternarPlay() : irPara(i)));
    f.linha.addEventListener("dblclick", () => irPara(i));
});

// ---------- EVENTOS: controles do player ----------
player.proxima.addEventListener("click", () => irPara(proximoIndice(), tocando));

player.anterior.addEventListener("click", () => {
    if (segundos > 3 || atual === 0) { // passou de 3s: volta ao início da mesma faixa
        segundos = 0;
        atualizarProgresso();
    } else {
        irPara(atual - 1, tocando);
    }
});

player.voltar.addEventListener("click", () => {
    segundos = Math.max(0, segundos - 5);
    atualizarProgresso();
});

player.avancar.addEventListener("click", () => {
    if (segundos + 5 >= faixas[atual].duracao) return terminouFaixa();
    segundos += 5;
    atualizarProgresso();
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

player.barra.addEventListener("input", () => {
    segundos = Number(player.barra.value);
    atualizarProgresso();
});

player.volume.addEventListener("input", () => {
    const v = Number(player.volume.value);
    pintarBarra(player.volume, v, 100);
    player.iconeVolume.className = v === 0 ? "fa-solid fa-volume-xmark"
        : v < 50 ? "fa-solid fa-volume-low"
        : "fa-solid fa-volume-high";
    // TODO: ligar a um <audio> real: audio.volume = v / 100
});

// ---------- SALVAR ÁLBUM ----------
btnSalvar.addEventListener("click", () => {
    if (!estaLogado()) {
        mostrarToast("Entre na sua conta para salvar o álbum.");
        return;
    }

    const salvo = btnSalvar.classList.toggle("salvo");
    $("i", btnSalvar).className = salvo ? "fa-solid fa-heart" : "fa-regular fa-heart";
    $("span", btnSalvar).textContent = salvo ? "Salvo" : "Salvar";
    btnSalvar.setAttribute("aria-pressed", String(salvo));
    mostrarToast(salvo ? "Álbum salvo na sua biblioteca." : "Álbum removido da sua biblioteca.");
    // TODO: enviar ao servidor (fetch POST/DELETE com credentials: "include")
});

// ---------- MENU "MAIS OPÇÕES" ----------
function fecharMenu() {
    menuMais.hidden = true;
    btnMais.setAttribute("aria-expanded", "false");
}

btnMais.addEventListener("click", () => {
    menuMais.hidden = !menuMais.hidden;
    btnMais.setAttribute("aria-expanded", String(!menuMais.hidden));
});

document.addEventListener("click", (e) => {
    if (!menuMais.hidden && !menuMais.contains(e.target) && !btnMais.contains(e.target)) fecharMenu();
});

document.addEventListener("keydown", (e) => {
    if (e.key === "Escape" && !menuMais.hidden) {
        fecharMenu();
        btnMais.focus();
    }
});

btnCopiar.addEventListener("click", async () => {
    fecharMenu();
    try {
        await navigator.clipboard.writeText(location.href);
        mostrarToast("Link do álbum copiado.");
    } catch {
        mostrarToast("Não foi possível copiar o link.");
    }
});

// ---------- INÍCIO ----------
atualizarPlayer();
