/* =====================================================
   CRIAR PLAYLIST - lógica da tela
   - adicionar / remover músicas
   - trocar / remover a capa
   - buscar na lista fictícia (mock)
   ===================================================== */

// ---------- LISTA FICTÍCIA (substitua por dados reais depois) ----------
const MUSICAS = [
    { id: 1,  titulo: "Foreword (feat. Rex Orange County)",  artistas: "Tyler, The Creator, Rex Orange County", duracao: "3:14", explicito: true },
    { id: 2,  titulo: "Where This Flower Blooms (feat. Frank Ocean)", artistas: "Tyler, The Creator, Frank Ocean", duracao: "3:14", explicito: true },
    { id: 3,  titulo: "See You Again (feat. Kali Uchis)",    artistas: "Tyler, The Creator, Kali Uchis",        duracao: "3:00", explicito: true },
    { id: 4,  titulo: "911 / Mr. Lonely (feat. Frank Ocean, Steve Lacy)", artistas: "Tyler, The Creator, Frank Ocean, Steve Lacy", duracao: "4:16", explicito: false },
    { id: 5,  titulo: "Garden Shed (feat. Estelle)",         artistas: "Tyler, The Creator, Estelle",           duracao: "3:44", explicito: false },
    { id: 6,  titulo: "Choosin' Texas",                      artistas: "Ella Langley",                          duracao: "3:05", explicito: false },
    { id: 7,  titulo: "The Fate of Ophelia",                 artistas: "Taylor Swift",                          duracao: "3:46", explicito: false },
    { id: 8,  titulo: "I Just Might",                        artistas: "Bruno Mars",                            duracao: "3:02", explicito: false },
    { id: 9,  titulo: "I Knew It, I Knew You",               artistas: "Taylor Swift",                          duracao: "3:31", explicito: false },
    { id: 10, titulo: "I Hate That I Made You Love Me",      artistas: "Ariana Grande",                         duracao: "3:18", explicito: false },
    { id: 11, titulo: "Janice STFU",                         artistas: "Drake",                                 duracao: "5:12", explicito: true },
    { id: 12, titulo: "SWIM",                                artistas: "BTS",                                   duracao: "3:09", explicito: false },
    { id: 13, titulo: "Drop Dead",                           artistas: "Olivia Rodrigo",                        duracao: "3:27", explicito: true },
    { id: 14, titulo: "DtMF",                                artistas: "Bad Bunny",                             duracao: "3:57", explicito: false },
    { id: 15, titulo: "Aperture",                            artistas: "Harry Styles",                          duracao: "3:10", explicito: false },
];

const TAMANHO_MAX_CAPA = 5 * 1024 * 1024; // 5 MB
const TIPOS_CAPA = ["image/png", "image/jpeg", "image/webp"];

// ---------- ESTADO ----------
const playlist = {
    nome: "",
    descricao: "",
    capa: null,      // data URL da imagem escolhida (ou null)
    faixas: [],      // ids das músicas, na ordem em que foram adicionadas
};

// ---------- ELEMENTOS ----------
const $ = (id) => document.getElementById(id);

const el = {
    fundo: $("plFundo"),
    btnCapa: $("btnCapa"),
    inputCapa: $("inputCapa"),
    capaImg: $("capaImg"),
    capaVazia: $("capaVazia"),
    btnRemoverCapa: $("btnRemoverCapa"),
    erroCapa: $("erroCapa"),
    nome: $("nomePlaylist"),
    desc: $("descPlaylist"),
    resumo: $("resumo"),
    btnSalvar: $("btnSalvar"),
    listaPlaylist: $("listaPlaylist"),
    vazioPlaylist: $("vazioPlaylist"),
    busca: $("buscaMusica"),
    listaBusca: $("listaBusca"),
    vazioBusca: $("vazioBusca"),
    toast: $("toast"),
};

// ---------- AUXILIARES ----------
const buscarMusica = (id) => MUSICAS.find((m) => m.id === id);
const estaNaPlaylist = (id) => playlist.faixas.includes(id);

// tira acentos e deixa minúsculo para a busca ("açai" encontra "Acai")
const normalizar = (txt) => txt.normalize("NFD").replace(/[\u0300-\u036f]/g, "").toLowerCase();

// "3:14" -> 194 segundos
const paraSegundos = (d) => {
    const [m, s] = d.split(":").map(Number);
    return m * 60 + s;
};

function criar(tag, classe, texto) {
    const e = document.createElement(tag);
    if (classe) e.className = classe;
    if (texto !== undefined) e.textContent = texto; // textContent evita injeção de HTML
    return e;
}

function icone(classes) {
    const i = criar("i", classes);
    i.setAttribute("aria-hidden", "true");
    return i;
}

let temporizadorToast;
function mostrarToast(msg) {
    el.toast.textContent = msg;
    el.toast.classList.add("visivel");
    clearTimeout(temporizadorToast);
    temporizadorToast = setTimeout(() => el.toast.classList.remove("visivel"), 2800);
}

// ---------- LINHAS DE TABELA ----------
function celulaFaixa(m) {
    const td = document.createElement("td");
    const div = criar("div", "faixa");
    div.appendChild(criar("strong", "", m.titulo));

    const sub = document.createElement("span");
    if (m.explicito) sub.appendChild(criar("b", "explicito", "E"));
    sub.appendChild(document.createTextNode(m.artistas));

    div.appendChild(sub);
    td.appendChild(div);
    return td;
}

function linhaPlaylist(m, posicao) {
    const tr = document.createElement("tr");
    tr.appendChild(criar("td", "col-numero", String(posicao)));
    tr.appendChild(celulaFaixa(m));
    tr.appendChild(criar("td", "col-duracao", m.duracao));

    const tdAcao = criar("td", "col-acao");
    const btn = criar("button", "btn-linha remover");
    btn.type = "button";
    btn.setAttribute("aria-label", `Remover ${m.titulo} da playlist`);
    btn.appendChild(icone("fa-solid fa-xmark"));
    btn.addEventListener("click", () => removerMusica(m.id));
    tdAcao.appendChild(btn);
    tr.appendChild(tdAcao);
    return tr;
}

function linhaBusca(m) {
    const tr = document.createElement("tr");
    tr.appendChild(celulaFaixa(m));
    tr.appendChild(criar("td", "col-duracao", m.duracao));

    const tdAcao = criar("td", "col-acao");
    const btn = criar("button", "btn-linha");
    btn.type = "button";

    if (estaNaPlaylist(m.id)) {
        btn.classList.add("adicionada");
        btn.disabled = true;
        btn.appendChild(icone("fa-solid fa-check"));
        btn.appendChild(criar("span", "texto-btn", "Adicionada"));
    } else {
        btn.setAttribute("aria-label", `Adicionar ${m.titulo} à playlist`);
        btn.appendChild(icone("fa-solid fa-plus"));
        btn.appendChild(criar("span", "texto-btn", "Adicionar"));
        btn.addEventListener("click", () => adicionarMusica(m.id));
    }

    tdAcao.appendChild(btn);
    tr.appendChild(tdAcao);
    return tr;
}

// ---------- RENDERIZAÇÃO ----------
function renderPlaylist() {
    el.listaPlaylist.replaceChildren(
        ...playlist.faixas.map((id, i) => linhaPlaylist(buscarMusica(id), i + 1))
    );
    el.vazioPlaylist.hidden = playlist.faixas.length > 0;

    // resumo: "3 músicas · 9 min"
    const n = playlist.faixas.length;
    const totalSeg = playlist.faixas.reduce((soma, id) => soma + paraSegundos(buscarMusica(id).duracao), 0);
    const min = Math.round(totalSeg / 60);
    el.resumo.textContent = `${n} ${n === 1 ? "música" : "músicas"}` + (n ? ` · ${min} min` : "");
}

function renderBusca() {
    const termo = normalizar(el.busca.value.trim());
    const resultado = MUSICAS.filter((m) => normalizar(m.titulo + " " + m.artistas).includes(termo));

    el.listaBusca.replaceChildren(...resultado.map(linhaBusca));
    el.vazioBusca.hidden = resultado.length > 0;
}

function atualizarTudo() {
    renderPlaylist();
    renderBusca();
}

// ---------- AÇÕES: MÚSICAS ----------
function adicionarMusica(id) {
    if (estaNaPlaylist(id)) return;
    playlist.faixas.push(id);
    atualizarTudo();
}

function removerMusica(id) {
    playlist.faixas = playlist.faixas.filter((f) => f !== id);
    atualizarTudo();
}

// ---------- AÇÕES: CAPA ----------
function mostrarErroCapa(msg) {
    el.erroCapa.textContent = msg;
    el.erroCapa.hidden = !msg;
}

function aplicarCapa(dataUrl) {
    playlist.capa = dataUrl;

    if (dataUrl) {
        el.capaImg.src = dataUrl;
        el.fundo.style.backgroundImage = `url("${dataUrl}")`;
    } else {
        el.capaImg.removeAttribute("src");
        el.fundo.style.backgroundImage = ""; // volta ao brilho roxo padrão
    }

    el.capaImg.hidden = !dataUrl;
    el.capaVazia.hidden = !!dataUrl;
    el.btnRemoverCapa.hidden = !dataUrl;
}

el.btnCapa.addEventListener("click", () => el.inputCapa.click());

el.inputCapa.addEventListener("change", () => {
    const arquivo = el.inputCapa.files[0];
    if (!arquivo) return;

    if (!TIPOS_CAPA.includes(arquivo.type)) {
        mostrarErroCapa("Use uma imagem PNG, JPG ou WEBP.");
    } else if (arquivo.size > TAMANHO_MAX_CAPA) {
        mostrarErroCapa("A imagem deve ter no máximo 5 MB.");
    } else {
        mostrarErroCapa("");
        const leitor = new FileReader();
        leitor.onload = () => aplicarCapa(leitor.result);
        leitor.onerror = () => mostrarErroCapa("Não foi possível ler a imagem.");
        leitor.readAsDataURL(arquivo);
    }

    el.inputCapa.value = ""; // permite escolher o mesmo arquivo de novo
});

el.btnRemoverCapa.addEventListener("click", () => {
    mostrarErroCapa("");
    aplicarCapa(null);
});

// ---------- SALVAR ----------
el.nome.addEventListener("input", () => el.nome.classList.remove("invalido"));

el.btnSalvar.addEventListener("click", () => {
    playlist.nome = el.nome.value.trim();
    playlist.descricao = el.desc.value.trim();

    if (!playlist.nome) {
        el.nome.classList.add("invalido");
        el.nome.focus();
        mostrarToast("Dê um nome para a sua playlist.");
        return;
    }

    // TODO: enviar `playlist` para o back-end (fetch/POST). Por enquanto só mostramos no console.
    console.log("Playlist salva:", {
        nome: playlist.nome,
        descricao: playlist.descricao,
        capa: playlist.capa ? "(imagem em base64)" : null,
        faixas: playlist.faixas,
    });
    mostrarToast(`Playlist "${playlist.nome}" salva com ${playlist.faixas.length} música(s)!`);
});

// ---------- INÍCIO ----------
el.busca.addEventListener("input", renderBusca);
atualizarTudo();
