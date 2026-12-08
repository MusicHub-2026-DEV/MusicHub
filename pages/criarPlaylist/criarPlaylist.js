/* =====================================================
   CRIAR PLAYLIST
   - nome (até 60), descrição (até 150), capa (arquivo)
   - visibilidade: pública / privada
   - adicionar / remover músicas
   - só salva se o usuário estiver logado
   ===================================================== */

// ---------- CONFIGURAÇÃO ----------
const API_URL = "/playlists";                       // TODO: rota real de criação (POST)
const URL_PLAYLIST = "../playlistView/playlistView.html";
const MODO_DEMO = true;                             // true = não chama o servidor, só simula e mostra no console

const TAMANHO_MAX_CAPA = 5 * 1024 * 1024;           // 5 MB (o servidor deve validar também)
const TIPOS_CAPA = ["image/png", "image/jpeg", "image/webp"];

// O servidor deve renderizar <body data-logado="true"> quando houver sessão ativa.
// IMPORTANTE: isso é só para a interface. O servidor precisa recusar (401) o POST de quem não está logado.
const estaLogado = () => document.body.dataset.logado === "true";

// ---------- LISTA FICTÍCIA ----------
// Colaborações aparecem só no título (feat.); `artista` é sempre o artista principal.
const MUSICAS = [
    { id: 1,  titulo: "Foreword (feat. Rex Orange County)",               artista: "Tyler, The Creator", duracao: "3:14", explicito: true },
    { id: 2,  titulo: "Where This Flower Blooms (feat. Frank Ocean)",     artista: "Tyler, The Creator", duracao: "3:14", explicito: true },
    { id: 3,  titulo: "See You Again (feat. Kali Uchis)",                 artista: "Tyler, The Creator", duracao: "3:00", explicito: true },
    { id: 4,  titulo: "911 / Mr. Lonely (feat. Frank Ocean, Steve Lacy)", artista: "Tyler, The Creator", duracao: "4:16", explicito: false },
    { id: 5,  titulo: "Garden Shed (feat. Estelle)",                      artista: "Tyler, The Creator", duracao: "3:44", explicito: false },
    { id: 6,  titulo: "Choosin' Texas",                                   artista: "Ella Langley",       duracao: "3:05", explicito: false },
    { id: 7,  titulo: "The Fate of Ophelia",                              artista: "Taylor Swift",       duracao: "3:46", explicito: false },
    { id: 8,  titulo: "I Just Might",                                     artista: "Bruno Mars",         duracao: "3:02", explicito: false },
    { id: 9,  titulo: "I Knew It, I Knew You",                            artista: "Taylor Swift",       duracao: "3:31", explicito: false },
    { id: 10, titulo: "I Hate That I Made You Love Me",                   artista: "Ariana Grande",      duracao: "3:18", explicito: false },
    { id: 11, titulo: "Janice STFU",                                      artista: "Drake",              duracao: "5:12", explicito: true },
    { id: 12, titulo: "SWIM",                                             artista: "BTS",                duracao: "3:09", explicito: false },
    { id: 13, titulo: "Drop Dead",                                        artista: "Olivia Rodrigo",     duracao: "3:27", explicito: true },
    { id: 14, titulo: "DtMF",                                             artista: "Bad Bunny",          duracao: "3:57", explicito: false },
    { id: 15, titulo: "Aperture",                                         artista: "Harry Styles",       duracao: "3:10", explicito: false },
];

// ---------- ESTADO ----------
const estado = {
    faixas: [],          // ids, na ordem de adição
    capaArquivo: null,   // File escolhido (é ele que vai para o servidor)
    capaPreviewUrl: null // URL temporária só para mostrar a prévia
};

// ---------- ELEMENTOS ----------
const $ = (id) => document.getElementById(id);
const el = {
    fundoCapa: $("fundoCapa"), btnCapa: $("btnCapa"), inputCapa: $("inputCapa"),
    capaImg: $("capaImg"), capaVazia: $("capaVazia"),
    btnRemoverCapa: $("btnRemoverCapa"), erroCapa: $("erroCapa"),
    nome: $("nomePlaylist"), desc: $("descPlaylist"),
    contNome: $("contNome"), contDesc: $("contDesc"),
    metaQtd: $("metaQtd"), metaMin: $("metaMin"),
    avisoLogin: $("avisoLogin"), btnSalvar: $("btnSalvar"),
    listaPlaylist: $("listaPlaylist"), vazioPlaylist: $("vazioPlaylist"),
    busca: $("buscaMusica"), listaBusca: $("listaBusca"), vazioBusca: $("vazioBusca"),
    toast: $("toast"),
};

// ---------- AUXILIARES ----------
const buscarMusica = (id) => MUSICAS.find((m) => m.id === id);
const estaNaPlaylist = (id) => estado.faixas.includes(id);
const normalizar = (t) => t.normalize("NFD").replace(/[\u0300-\u036f]/g, "").toLowerCase();
const paraSegundos = (d) => { const [m, s] = d.split(":").map(Number); return m * 60 + s; };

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
    temporizadorToast = setTimeout(() => el.toast.classList.remove("visivel"), 3000);
}

// ---------- LINHAS DAS TABELAS ----------
function celulaFaixa(m) {
    const td = document.createElement("td");
    const faixa = criar("div", "faixa");

    const capa = criar("span", "faixa-capa");
    capa.appendChild(icone("fa-solid fa-music"));

    const textos = document.createElement("div");
    textos.appendChild(criar("strong", "", m.titulo));

    const sub = criar("span", "faixa-artista");
    if (m.explicito) sub.appendChild(criar("b", "explicito", "E"));
    sub.appendChild(document.createTextNode(m.artista)); // só o artista principal

    textos.appendChild(sub);
    faixa.append(capa, textos);
    td.appendChild(faixa);
    return td;
}

function linhaPlaylist(m, posicao) {
    const tr = document.createElement("tr");
    tr.appendChild(criar("td", "col-numero", String(posicao)));
    tr.appendChild(celulaFaixa(m));
    tr.appendChild(criar("td", "col-duracao", m.duracao));

    const td = criar("td", "col-acoes");
    const btn = criar("button", "faixa-remover");
    btn.type = "button";
    btn.title = "Remover da playlist";
    btn.setAttribute("aria-label", `Remover ${m.titulo} da playlist`);
    btn.appendChild(icone("fa-regular fa-trash-can"));
    btn.addEventListener("click", () => removerMusica(m.id));
    td.appendChild(btn);
    tr.appendChild(td);
    return tr;
}

function linhaBusca(m) {
    const tr = document.createElement("tr");
    tr.appendChild(celulaFaixa(m));
    tr.appendChild(criar("td", "col-duracao", m.duracao));

    const td = criar("td", "col-acoes-larga");
    const btn = criar("button", "btn-linha");
    btn.type = "button";

    if (estaNaPlaylist(m.id)) {
        btn.classList.add("adicionada");
        btn.disabled = true;
        btn.append(icone("fa-solid fa-check"), criar("span", "texto-btn", "Adicionada"));
    } else {
        btn.setAttribute("aria-label", `Adicionar ${m.titulo} à playlist`);
        btn.append(icone("fa-solid fa-plus"), criar("span", "texto-btn", "Adicionar"));
        btn.addEventListener("click", () => adicionarMusica(m.id));
    }

    td.appendChild(btn);
    tr.appendChild(td);
    return tr;
}

// ---------- RENDERIZAÇÃO ----------
function renderPlaylist() {
    el.listaPlaylist.replaceChildren(
        ...estado.faixas.map((id, i) => linhaPlaylist(buscarMusica(id), i + 1))
    );
    el.vazioPlaylist.hidden = estado.faixas.length > 0;

    const n = estado.faixas.length;
    const seg = estado.faixas.reduce((soma, id) => soma + paraSegundos(buscarMusica(id).duracao), 0);
    el.metaQtd.textContent = `${n} ${n === 1 ? "música" : "músicas"}`;
    el.metaMin.textContent = `${Math.round(seg / 60)} min`;
}

function renderBusca() {
    const termo = normalizar(el.busca.value.trim());
    const resultado = MUSICAS.filter((m) => normalizar(`${m.titulo} ${m.artista}`).includes(termo));
    el.listaBusca.replaceChildren(...resultado.map(linhaBusca));
    el.vazioBusca.hidden = resultado.length > 0;
}

function atualizarTudo() {
    renderPlaylist();
    renderBusca();
}

// ---------- MÚSICAS ----------
function adicionarMusica(id) {
    if (estaNaPlaylist(id)) return;
    estado.faixas.push(id);
    atualizarTudo();
}

function removerMusica(id) {
    estado.faixas = estado.faixas.filter((f) => f !== id);
    atualizarTudo();
}

el.busca.addEventListener("input", renderBusca);

// ---------- CAPA (guardamos o ARQUIVO, não base64) ----------
function mostrarErroCapa(msg) {
    el.erroCapa.textContent = msg;
    el.erroCapa.hidden = !msg;
}

function aplicarCapa(arquivo) {
    if (estado.capaPreviewUrl) URL.revokeObjectURL(estado.capaPreviewUrl); // libera memória
    estado.capaArquivo = arquivo;
    estado.capaPreviewUrl = arquivo ? URL.createObjectURL(arquivo) : null;

    const url = estado.capaPreviewUrl;
    if (url) {
        el.capaImg.src = url;
        el.fundoCapa.src = url;
    } else {
        el.capaImg.removeAttribute("src");
        el.fundoCapa.removeAttribute("src");
    }
    el.capaImg.hidden = !url;
    el.fundoCapa.hidden = !url;
    el.capaVazia.hidden = !!url;
    el.btnRemoverCapa.hidden = !url;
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
        aplicarCapa(arquivo);
    }
    el.inputCapa.value = ""; // permite escolher o mesmo arquivo de novo
});

el.btnRemoverCapa.addEventListener("click", () => {
    mostrarErroCapa("");
    aplicarCapa(null);
});

// ---------- CONTADORES ----------
function atualizarContadores() {
    el.contNome.textContent = `${el.nome.value.length}/${el.nome.maxLength}`;
    el.contDesc.textContent = `${el.desc.value.length}/${el.desc.maxLength}`;
}

el.nome.addEventListener("input", () => {
    el.nome.classList.remove("invalido");
    atualizarContadores();
});
el.desc.addEventListener("input", atualizarContadores);

// ---------- LOGIN ----------
function configurarLogin() {
    const logado = estaLogado();
    el.avisoLogin.hidden = logado;
    el.btnSalvar.setAttribute("aria-disabled", String(!logado));
}

// ---------- SALVAR ----------
async function salvar() {
    // 1) precisa estar logado
    if (!estaLogado()) {
        el.avisoLogin.hidden = false;
        mostrarToast("Entre na sua conta para salvar a playlist.");
        return;
    }

    // 2) precisa ter nome
    const nome = el.nome.value.trim();
    if (!nome) {
        el.nome.classList.add("invalido");
        el.nome.focus();
        mostrarToast("Dê um nome para a sua playlist.");
        return;
    }

    // 3) monta o envio: a capa vai como ARQUIVO (multipart/form-data)
    const dados = new FormData();
    dados.append("nome", nome);
    dados.append("descricao", el.desc.value.trim());
    dados.append("visibilidade", document.querySelector('input[name="visibilidade"]:checked').value); // "publica" | "privada"
    if (estado.capaArquivo) dados.append("capa", estado.capaArquivo);
    estado.faixas.forEach((id) => dados.append("faixas", id)); // repete o campo, na ordem

    const rotulo = el.btnSalvar.querySelector("span");
    el.btnSalvar.disabled = true;
    rotulo.textContent = "Salvando...";

    try {
        if (MODO_DEMO) {
            console.log("Enviaria para", API_URL, [...dados.entries()]);
            await new Promise((r) => setTimeout(r, 600));
        } else {
            // Não defina Content-Type: o navegador coloca o multipart com o boundary certo.
            const resp = await fetch(API_URL, { method: "POST", body: dados, credentials: "include" });

            if (resp.status === 401 || resp.status === 403) { // sessão expirou / sem permissão
                el.avisoLogin.hidden = false;
                mostrarToast("Sua sessão expirou. Entre novamente para salvar.");
                return;
            }
            if (!resp.ok) throw new Error(`HTTP ${resp.status}`);

            const criada = await resp.json().catch(() => ({}));
            mostrarToast("Playlist salva!");
            setTimeout(() => { // ajuste conforme o que o back-end devolver
                location.href = criada.id ? `${URL_PLAYLIST}?id=${encodeURIComponent(criada.id)}` : URL_PLAYLIST;
            }, 1000);
            return;
        }
        mostrarToast(`Playlist "${nome}" salva (modo demonstração).`);
    } catch (erro) {
        console.error(erro);
        mostrarToast("Não foi possível salvar. Tente novamente.");
    } finally {
        el.btnSalvar.disabled = false;
        rotulo.textContent = "Salvar playlist";
    }
}

el.btnSalvar.addEventListener("click", salvar);

// ---------- INÍCIO ----------
configurarLogin();
atualizarContadores();
atualizarTudo();
