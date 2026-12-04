// Busca dentro da playlist: esconde as linhas que não batem com o nome da música ou do artista
const campoBusca = document.getElementById('busca-faixa');
const linhas = document.querySelectorAll('.tabela-musicas tbody tr');
const tabela = document.querySelector('.tabela-container');
const vazio = document.querySelector('.vazio');

campoBusca.addEventListener('input', () => {
    const termo = campoBusca.value.trim().toLowerCase();
    let visiveis = 0;

    linhas.forEach(linha => {
        const texto = linha.querySelector('.faixa').textContent.toLowerCase();
        const mostrar = texto.includes(termo);

        linha.hidden = !mostrar;
        if (mostrar) visiveis++;
    });

    tabela.hidden = visiveis === 0;
    vazio.hidden = visiveis > 0;
});

// mesmo efeito da home: a seção sobe aparecendo quando entra na tela
const observador = new IntersectionObserver(entradas => {
    entradas.forEach(entrada => {
        if (entrada.isIntersecting) {
            entrada.target.classList.add('visivel');
            observador.unobserve(entrada.target);
        }
    });
}, { threshold: 0.1 });

document.querySelectorAll('.revelar').forEach(secao => observador.observe(secao));
