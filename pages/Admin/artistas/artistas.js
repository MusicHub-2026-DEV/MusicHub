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
document.addEventListener('keydown', (e) => { if (e.key === 'Escape') alternarMenu(false); });

// Busca de artistas (ignora acentos e maiúsculas)
const campoBusca = document.querySelector('.campo-busca input');
const grid = document.querySelector('.grid-artistas');
const cards = [...grid.querySelectorAll('.card-artista')];

const normalizar = (t) => t.normalize('NFD').replace(/[\u0300-\u036f]/g, '').toLowerCase().trim();

const vazio = document.createElement('div');
vazio.className = 'sem-resultado';
vazio.hidden = true;
grid.appendChild(vazio);

campoBusca.addEventListener('input', () => {
    const termo = normalizar(campoBusca.value);
    let visiveis = 0;

    cards.forEach((card) => {
        const nome = normalizar(card.querySelector('h4').textContent);
        const mostrar = nome.includes(termo);
        card.hidden = !mostrar;
        if (mostrar) visiveis++;
    });

    vazio.hidden = visiveis > 0;
    if (!visiveis) {
        vazio.innerHTML = '<strong>Nenhum artista encontrado</strong>Tente outro nome ou limpe a busca.';
    }
});