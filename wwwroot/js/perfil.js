// Meu perfil: clicar na foto abre a escolha do arquivo e a foto nova aparece na hora (só vai para o servidor no "Salvar")
const formPerfil = document.getElementById('formPerfil');
const btnFoto = document.getElementById('btnFoto');
const inputFoto = document.getElementById('inputFoto');
const fotoImg = document.getElementById('fotoImg');
const fotoVazia = document.getElementById('fotoVazia');
const erroFoto = document.getElementById('erroFoto');

const TAMANHO_MAX_FOTO = 5 * 1024 * 1024; // 5 MB (o controller confere também)
const TIPOS_FOTO = ['image/png', 'image/jpeg', 'image/webp'];

// voltou do "Salvar" com sucesso
if (formPerfil.dataset.sucesso) mostrarToast(formPerfil.dataset.sucesso);

const mostrarErro = (msg) => {
    erroFoto.textContent = msg;
    erroFoto.hidden = !msg;
};

btnFoto.addEventListener('click', () => inputFoto.click());

inputFoto.addEventListener('change', () => {
    const arquivo = inputFoto.files[0];
    if (!arquivo) return;

    if (!TIPOS_FOTO.includes(arquivo.type)) {
        mostrarErro('Use uma imagem PNG, JPG ou WEBP.');
    } else if (arquivo.size > TAMANHO_MAX_FOTO) {
        mostrarErro('A imagem deve ter no máximo 5 MB.');
    } else {
        mostrarErro('');
        fotoImg.src = URL.createObjectURL(arquivo);
        fotoImg.hidden = false;
        fotoVazia.hidden = true;
        return;
    }

    inputFoto.value = ''; // descarta o arquivo inválido
});
