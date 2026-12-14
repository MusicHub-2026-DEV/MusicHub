/* =====================================================
   CRIAR PLAYLIST (Views/Playlist/Criar.cshtml)
   - nome (até 60), descrição (até 150), capa (arquivo)
   - visibilidade: pública / privada
   - adicionar / remover músicas (busca no banco: /Playlist/BuscarMusicas)
   O salvamento é o envio normal do <form> para POST /Playlist/Criar.
   O servidor valida tudo de novo; aqui é só para ajudar quem está preenchendo.
   ===================================================== */

const TAMANHO_MAX_CAPA = 5 * 1024 * 1024; // 5 MB (o controller confere também)
const TIPOS_CAPA = ["image/png", "image/jpeg", "image/webp"];
const CAPA_PADRAO = "/images/user.svg";   // mesma imagem reserva das outras telas

// ---------- ELEMENTOS ----------
const $ = (id) => document.getElementById(id);
const el = {
    form: $("formPlaylist"),
    fundoCapa: $("fundoCapa"), btnCapa: $("btnCapa"), inputCapa: $("inputCapa"),
    capaImg: $("capaImg"), capaVazia: $("capaVazia"),
    btnRemoverCapa: $("btnRemoverCapa"), erroCapa: $("erroCapa"),
    nome: $("nomePlaylist"), desc: $("descPlaylist"),
    contNome: $("contNome"), contDesc: $("contDesc"),
    metaQtd: $("metaQtd"), metaMin: $("metaMin"),
    btnSalvar: $("btnSalvar"),
    listaPlaylist: $("listaPlaylist"), vazioPlaylist: $("vazioPlaylist"), inputsMusicas: $("inputsMusicas"),
    busca: $("buscaMusica"), listaBusca: $("listaBusca"),
    vazioBusca: $("vazioBusca"), vazioBuscaTitulo: $("vazioBuscaTitulo"), vazioBuscaTexto: $("vazioBuscaTexto"),
};

const URL_BUSCA = el.form.dataset.urlBusca;
const CAPA_ATUAL = el.capaImg.dataset.capaAtual; // só no Editar: a capa já salva

// ---------- ESTADO ----------
const estado = {
    // músicas da playlist, na ordem de adição: { id, nome, artistas, capa, duracao (s), explicito }
    faixas: JSON.parse($("musicasIniciais").textContent || "[]"),
    resultados: [],       // última resposta da busca
    capaPreviewUrl: null, // URL temporária só para mostrar a prévia
    capaValida: null,     // último arquivo aceito, para voltar a ele se escolherem um inválido
};

// ---------- AUXILIARES ----------
const estaNaPlaylist = (id) => estado.faixas.some((f) => f.id === id);
const formatarDuracao = (s) => `${Math.floor(s / 60)}:${String(s % 60).padStart(2, "0")}`;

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

// ---------- LINHAS DAS TABELAS ----------
function celulaFaixa(m) {
    const td = document.createElement("td");
    const faixa = criar("div", "faixa");

    const capa = document.createElement("img");
    capa.src = m.capa || CAPA_PADRAO;
    capa.alt = "";
    capa.loading = "lazy";

    const textos = document.createElement("div");
    textos.appendChild(criar("strong", "", m.nome));

    const sub = criar("span", "faixa-artista");
    if (m.explicito) {
        const e = criar("b", "explicito", "E");
        e.title = "Explícito";
        sub.appendChild(e);
    }
    sub.appendChild(document.createTextNode(m.artistas));

    textos.appendChild(sub);
    faixa.append(capa, textos);
    td.appendChild(faixa);
    return td;
}

function linhaPlaylist(m, posicao) {
    const tr = document.createElement("tr");
    tr.appendChild(criar("td", "col-numero", String(posicao)));
    tr.appendChild(celulaFaixa(m));
    tr.appendChild(criar("td", "col-duracao", formatarDuracao(m.duracao)));

    const td = criar("td", "col-acoes");
    const btn = criar("button", "faixa-remover");
    btn.type = "button";
    btn.title = "Remover da playlist";
    btn.setAttribute("aria-label", `Remover ${m.nome} da playlist`);
    btn.appendChild(icone("fa-regular fa-trash-can"));
    btn.addEventListener("click", () => removerMusica(m.id));
    td.appendChild(btn);
    tr.appendChild(td);
    return tr;
}

function linhaBusca(m) {
    const tr = document.createElement("tr");
    tr.appendChild(celulaFaixa(m));
    tr.appendChild(criar("td", "col-duracao", formatarDuracao(m.duracao)));

    const td = criar("td", "col-acoes-larga");
    const btn = criar("button", "btn-linha");
    btn.type = "button";

    if (estaNaPlaylist(m.id)) {
        btn.classList.add("adicionada");
        btn.disabled = true;
        btn.append(icone("fa-solid fa-check"), criar("span", "texto-btn", "Adicionada"));
    } else {
        btn.setAttribute("aria-label", `Adicionar ${m.nome} à playlist`);
        btn.append(icone("fa-solid fa-plus"), criar("span", "texto-btn", "Adicionar"));
        btn.addEventListener("click", () => adicionarMusica(m));
    }

    td.appendChild(btn);
    tr.appendChild(td);
    return tr;
}

// ---------- RENDERIZAÇÃO ----------
function renderPlaylist() {
    el.listaPlaylist.replaceChildren(...estado.faixas.map((m, i) => linhaPlaylist(m, i + 1)));
    el.vazioPlaylist.hidden = estado.faixas.length > 0;

    // um <input name="Musicas"> por música: é assim que a lista chega no controller (List<int> Musicas)
    el.inputsMusicas.replaceChildren(...estado.faixas.map((m) => {
        const input = document.createElement("input");
        input.type = "hidden";
        input.name = "Musicas";
        input.value = m.id;
        return input;
    }));

    const n = estado.faixas.length;
    const seg = estado.faixas.reduce((soma, m) => soma + m.duracao, 0);
    el.metaQtd.textContent = `${n} ${n === 1 ? "música" : "músicas"}`;
    el.metaMin.textContent = `${Math.round(seg / 60)} min`;
}

function renderBusca() {
    el.listaBusca.replaceChildren(...estado.resultados.map(linhaBusca));
    el.vazioBusca.hidden = estado.resultados.length > 0;
}

function mostrarVazioBusca(titulo, texto) {
    estado.resultados = [];
    el.listaBusca.replaceChildren();
    el.vazioBuscaTitulo.textContent = titulo;
    el.vazioBuscaTexto.textContent = texto;
    el.vazioBusca.hidden = false;
}

function atualizarTudo() {
    renderPlaylist();
    renderBusca();
}

// ---------- MÚSICAS ----------
function adicionarMusica(m) {
    if (estaNaPlaylist(m.id)) return;
    estado.faixas.push(m);
    atualizarTudo();
}

function removerMusica(id) {
    estado.faixas = estado.faixas.filter((f) => f.id !== id);
    atualizarTudo();
}

// ---------- BUSCA (no banco, pelo controller) ----------
let temporizadorBusca;
let buscaAtual; // AbortController da busca em andamento: uma busca nova cancela a anterior

async function buscar() {
    buscaAtual?.abort();
    buscaAtual = new AbortController();

    const url = `${URL_BUSCA}?q=${encodeURIComponent(el.busca.value.trim())}`;

    try {
        const resp = await fetch(url, { signal: buscaAtual.signal, headers: { Accept: "application/json" } });

        // sessão expirou: o [Authorize] redireciona para o login, e o fetch recebe o HTML dele
        if (resp.redirected || !resp.ok) throw new Error(`HTTP ${resp.status}`);

        estado.resultados = await resp.json();
        el.vazioBuscaTitulo.textContent = "Nenhuma música encontrada";
        el.vazioBuscaTexto.textContent = "Tente buscar por outro nome ou artista.";
        renderBusca();
    } catch (erro) {
        if (erro.name === "AbortError") return;
        console.error(erro);
        mostrarVazioBusca("Não foi possível buscar", "Verifique sua conexão e tente novamente.");
    }
}

el.busca?.addEventListener("input", () => {
    clearTimeout(temporizadorBusca);
    temporizadorBusca = setTimeout(buscar, 300); // espera parar de digitar
});

// Enter na busca não pode enviar o formulário da playlist
el.busca?.addEventListener("keydown", (e) => {
    if (e.key === "Enter") {
        e.preventDefault();
        clearTimeout(temporizadorBusca);
        buscar();
    }
});

// ---------- CAPA ----------
// O próprio <input type="file" name="Capa"> é enviado com o formulário; aqui só mostramos a prévia.
function mostrarErroCapa(msg) {
    el.erroCapa.textContent = msg;
    el.erroCapa.hidden = !msg;
}

function aplicarCapa(arquivo) {
    if (estado.capaPreviewUrl) URL.revokeObjectURL(estado.capaPreviewUrl); // libera memória
    estado.capaValida = arquivo;
    estado.capaPreviewUrl = arquivo ? URL.createObjectURL(arquivo) : null;
    if (!arquivo) el.inputCapa.value = ""; // nada de capa no envio

    // sem foto nova, mostra a capa salva (Editar) ou a padrão
    const url = estado.capaPreviewUrl || CAPA_ATUAL;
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
    el.btnRemoverCapa.hidden = !estado.capaPreviewUrl;
}

// volta o input para o último arquivo aceito (ou vazio), para não enviar o inválido
function restaurarInputCapa() {
    const dt = new DataTransfer();
    if (estado.capaValida) dt.items.add(estado.capaValida);
    el.inputCapa.files = dt.files;
}

el.btnCapa.addEventListener("click", () => el.inputCapa.click());

el.inputCapa.addEventListener("change", () => {
    const arquivo = el.inputCapa.files[0];
    if (!arquivo) { // cancelou a janela de escolha
        restaurarInputCapa();
        return;
    }

    if (!TIPOS_CAPA.includes(arquivo.type)) {
        mostrarErroCapa("Use uma imagem PNG, JPG ou WEBP.");
        restaurarInputCapa();
    } else if (arquivo.size > TAMANHO_MAX_CAPA) {
        mostrarErroCapa("A imagem deve ter no máximo 5 MB.");
        restaurarInputCapa();
    } else {
        mostrarErroCapa("");
        aplicarCapa(arquivo);
    }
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

// ---------- SALVAR ----------
el.form.addEventListener("submit", (e) => {
    if (!el.nome.value.trim()) {
        e.preventDefault();
        el.nome.classList.add("invalido");
        el.nome.focus();
        mostrarToast("Dê um nome para a sua playlist.");
        return;
    }

    // evita clique duplo criando duas playlists
    el.btnSalvar.disabled = true;
    el.btnSalvar.querySelector("span").textContent = "Salvando...";
});

// voltou pelo botão "voltar" do navegador depois de salvar: reativa o botão
window.addEventListener("pageshow", () => {
    el.btnSalvar.disabled = false;
    el.btnSalvar.querySelector("span").textContent = "Salvar playlist";
});

// ---------- INÍCIO ----------
atualizarContadores();

// no Editar não há lista de músicas na tela
if (el.listaPlaylist) {
    renderPlaylist();
    buscar(); // sem texto: o controller devolve as mais curtidas
}
