// Menu lateral (mobile)
const menu = document.querySelector('.menu-lateral');
const overlay = document.querySelector('.menu-overlay');
const botaoMenu = document.querySelector('.menu-toggle-btn');

function alternarMenu(abrir) {
    menu.classList.toggle('aberto', abrir);
    overlay.classList.toggle('aberto', abrir);
    botaoMenu.setAttribute('aria-expanded', String(abrir));
}

botaoMenu.addEventListener('click', () => alternarMenu(!menu.classList.contains('aberto')));
overlay.addEventListener('click', () => alternarMenu(false));

// Filtros + busca
const campoBusca = document.querySelector('.campo-busca input');
const botaoFiltro = document.querySelector('.btn-filtro');
const menuFiltro = document.querySelector('.menu-filtro');
const corpo = document.querySelector('.tabela-usuarios tbody');
const linhas = [...corpo.querySelectorAll('tr')];

const normalizar = (t) => t.normalize('NFD').replace(/[\u0300-\u036f]/g, '').toLowerCase().trim();
const filtros = { plano: new Set(), status: new Set() };

const linhaVazia = document.createElement('tr');
linhaVazia.className = 'linha-vazia';
linhaVazia.hidden = true;
linhaVazia.innerHTML = '<td colspan="6"><strong>Nenhum usuário encontrado</strong>Ajuste a busca ou os filtros.</td>';
corpo.appendChild(linhaVazia);

function aplicar() {
    const termo = normalizar(campoBusca.value);
    let visiveis = 0;

    linhas.forEach((linha) => {
        const texto = normalizar(linha.cells[0].textContent + ' ' + linha.cells[1].textContent);
        const ok =
            texto.includes(termo) &&
            (!filtros.plano.size || filtros.plano.has(linha.dataset.plano)) &&
            (!filtros.status.size || filtros.status.has(linha.dataset.status));
        linha.hidden = !ok;
        if (ok) visiveis++;
    });
    linhaVazia.hidden = visiveis > 0;

    const total = filtros.plano.size + filtros.status.size;
    botaoFiltro.querySelector('.contagem')?.remove();
    if (total) {
        const c = document.createElement('span');
        c.className = 'contagem';
        c.textContent = total;
        botaoFiltro.insertBefore(c, botaoFiltro.querySelector('i'));
    }
}

campoBusca.addEventListener('input', aplicar);

botaoFiltro.addEventListener('click', () => {
    const abrir = menuFiltro.hidden;
    menuFiltro.hidden = !abrir;
    botaoFiltro.setAttribute('aria-expanded', String(abrir));
});

menuFiltro.addEventListener('click', (e) => {
    const chip = e.target.closest('.chip');
    if (!chip) return;
    const grupo = chip.parentElement.dataset.grupo;
    const ligado = chip.getAttribute('aria-pressed') !== 'true';
    chip.setAttribute('aria-pressed', String(ligado));
    filtros[grupo][ligado ? 'add' : 'delete'](chip.dataset.valor);
    aplicar();
});

function fecharFiltro() {
    menuFiltro.hidden = true;
    botaoFiltro.setAttribute('aria-expanded', 'false');
}
document.addEventListener('click', (e) => {
    if (!e.target.closest('.filtro-wrap')) fecharFiltro();
});
document.addEventListener('keydown', (e) => {
    if (e.key === 'Escape') { alternarMenu(false); fecharFiltro(); }
});