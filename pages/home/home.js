// Hits do momento: top 2 do mundo e top 2 do Brasil, buscados no servidor (rota /api/top-hits no server.js)
const listaHits = document.querySelector('.hits');

async function carregarHits() {
    try {
        const resposta = await fetch('/api/top-hits');

        if (!resposta.ok) {
            throw new Error(`Servidor respondeu ${resposta.status}`);
        }

        const hits = await resposta.json();

        hits.forEach(hit => {
            const card = document.createElement('a');
            card.className = 'hit';
            card.href = hit.url;
            card.target = '_blank';

            const capa = document.createElement('img');
            capa.src = hit.capa;
            capa.alt = `Capa de ${hit.nome}`;

            const nome = document.createElement('strong');
            nome.textContent = hit.nome;

            const info = document.createElement('span');
            info.textContent = `${hit.artista} · ${hit.ranking}`;

            card.append(capa, nome, info);
            listaHits.appendChild(card);
        });
    } catch (erro) {
        // sem servidor ou sem internet: a home continua funcionando, só sem os cards
        console.error('Erro ao carregar os hits:', erro);
    }
}

carregarHits();

// Código feito para carrossel

const slides = document.querySelectorAll('.slide');
const pontos = document.querySelector('.pontos');
const btnProximo = document.getElementById('btn-proximo');
const btnAnterior = document.getElementById('btn-anterior');

let slideAtual = 0;
let timer = null;

// Pontos do slide
slides.forEach((_, i) => {
    const ponto = document.createElement('button');
    ponto.className = 'ponto';
    ponto.setAttribute('aria-label', `Slide ${i + 1}`);
    ponto.addEventListener('click', () => irPara(i));
    pontos.appendChild(ponto);
});

function irPara(index) {
    // o % faz dar a volta: depois do último volta pro primeiro (e vice-versa)
    slideAtual = (index + slides.length) % slides.length;

    slides.forEach((slide, i) => slide.classList.toggle('ativo', i === slideAtual));
    pontos.querySelectorAll('.ponto').forEach((p, i) => p.classList.toggle('ativo', i === slideAtual));

    // reinicia o tempo para não trocar logo depois de um clique
    clearInterval(timer);
    timer = setInterval(() => irPara(slideAtual + 1), 8000);
}

btnProximo.addEventListener('click', () => irPara(slideAtual + 1));
btnAnterior.addEventListener('click', () => irPara(slideAtual - 1));

irPara(0);

// quando a seção entra na tela, ganha .visivel e o CSS faz ela subir aparecendo
// entradas seria todo elemento que aparece na tela quando scrollamos
const observador = new IntersectionObserver(entradas => {
    entradas.forEach(entrada => {
        if (entrada.isIntersecting) { // o isIntersecting é pra falar onde o elemento está, retorna true para "estou na tela" e false para "não estou/sai da tela"
            entrada.target.classList.add('visivel');
            observador.unobserve(entrada.target); // depois que aparece na tela e tem a class visivel, para de observar, assim não vai sumir ou reanimar novamente (apenas se recarregar a tela)
        }
    });
}, { threshold: 0.15 }); // vale o quanto do elemento precisa estar na tela para ser considerado no "entradas", o valor vai de 0 a 1, 0.15 vale 15% do elemento na tela para ele animar igual acima.

document.querySelectorAll('.revelar').forEach(secao => observador.observe(secao));

// só evita recarregar a página; ligar na API do Spotify quando existir a tela de resultado
document.querySelector('.hero-busca').addEventListener('submit', evento => evento.preventDefault());
