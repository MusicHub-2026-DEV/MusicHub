// Filtro (Todas / Públicas / Privadas) + busca pelo nome das playlists
const botoesFiltro = document.querySelectorAll('[data-filtro]');
const campoBusca = document.getElementById('busca-playlist');
const cards = document.querySelectorAll('.playlist[data-publico]');
const cardNova = document.querySelector('.playlist-nova');
const contador = document.getElementById('contador');
const vazio = document.querySelector('.vazio');

let filtroAtual = 'todas';

// minúsculo e sem acento ("Músicas" → "musicas"): a busca acha o nome digitado com ou sem acento
function normalizar(texto) {
    return texto.normalize('NFD').replace(/[\u0300-\u036f]/g, '').toLowerCase();
}

function filtrar() {
    const termo = normalizar(campoBusca.value.trim());
    let visiveis = 0;

    cards.forEach(card => {
        const nome = normalizar(card.querySelector('h3').textContent);
        const publica = card.dataset.publico === 'sim';

        let mostrar = nome.includes(termo);
        if (filtroAtual === 'publicas' && !publica) mostrar = false;
        if (filtroAtual === 'privadas' && publica) mostrar = false;

        card.hidden = !mostrar;
        if (mostrar) visiveis++;
    });

    // o card "Criar playlist" só aparece sem busca e sem filtro
    cardNova.hidden = termo !== '' || filtroAtual !== 'todas';
    contador.textContent = `(${visiveis})`;
    vazio.hidden = visiveis > 0;
}

botoesFiltro.forEach(botao => {
    botao.addEventListener('click', () => {
        filtroAtual = botao.dataset.filtro;
        botoesFiltro.forEach(outro => outro.classList.toggle('ativo', outro === botao));
        filtrar();
    });
});

campoBusca.addEventListener('input', filtrar);

// Ordenar: reorganiza os cards na grade (no MVC isso pode vir pronto do servidor)
const grade = document.querySelector('.playlists');
const ordenar = document.querySelector('.ordenar');
const ordemAtual = document.getElementById('ordem-atual');
const botoesOrdem = document.querySelectorAll('[data-ordem]');

botoesOrdem.forEach(botao => {
    botao.addEventListener('click', () => {
        const ordem = botao.dataset.ordem;

        const lista = [...cards].sort((a, b) => {
            // "Músicas Curtidas" (data-fixa) fica sempre em primeiro, em qualquer ordem
            if (a.dataset.fixa !== b.dataset.fixa) return a.dataset.fixa ? -1 : 1;
            if (ordem === 'nome') return a.querySelector('h3').textContent.localeCompare(b.querySelector('h3').textContent, 'pt-BR');
            if (ordem === 'musicas') return b.dataset.musicas - a.dataset.musicas;
            return b.dataset.criacao.localeCompare(a.dataset.criacao); // mais recentes
        });

        lista.forEach(card => grade.appendChild(card)); // appendChild move o card para o final, na nova ordem

        botoesOrdem.forEach(outro => outro.classList.toggle('ativo', outro === botao));
        ordemAtual.textContent = botao.textContent.trim();
        ordenar.open = false;
    });
});

// fecha o dropdown ao clicar fora dele
document.addEventListener('click', evento => {
    if (!ordenar.contains(evento.target)) ordenar.open = false;
});

