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


// ---------- Trocar a foto da playlist (só o dono tem o botão; o servidor confere tudo de novo) ----------
const btnCapa = document.getElementById('btnCapa');

if (btnCapa) {
    const TAMANHO_MAX_CAPA = 5 * 1024 * 1024; // 5 MB (o controller confere também)
    const TIPOS_CAPA = ['image/png', 'image/jpeg', 'image/webp'];

    const formCapa = document.getElementById('formCapa');
    const inputCapa = document.getElementById('inputCapa');
    const erroCapa = document.getElementById('erroCapa');

    const mostrarErro = (msg) => {
        erroCapa.textContent = msg;
        erroCapa.hidden = !msg;
    };

    btnCapa.addEventListener('click', () => inputCapa.click());

    inputCapa.addEventListener('change', () => {
        const arquivo = inputCapa.files[0];
        if (!arquivo) return;

        if (!TIPOS_CAPA.includes(arquivo.type)) {
            mostrarErro('Use uma imagem PNG, JPG ou WEBP.');
        } else if (arquivo.size > TAMANHO_MAX_CAPA) {
            mostrarErro('A imagem deve ter no máximo 5 MB.');
        } else {
            mostrarErro('');
            formCapa.submit(); // volta para esta mesma página já com a foto nova
            return;
        }

        inputCapa.value = ''; // descarta o arquivo inválido
    });
}
