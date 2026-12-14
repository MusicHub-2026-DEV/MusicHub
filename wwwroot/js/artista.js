const formSeguir = document.querySelector('#formSeguir');

// Segue por fetch para o player não parar; deslogado o botão é um link para o login
formSeguir?.addEventListener('submit', async (e) => {
    e.preventDefault();
    const botao = formSeguir.querySelector('button');
    botao.disabled = true;

    try {
        const resp = await fetch(formSeguir.action, {
            method: 'POST',
            body: new FormData(formSeguir),
            headers: { Accept: 'application/json' },
        });

        if (resp.redirected) {
            mostrarToast('Sua sessão expirou. Entre novamente para seguir.');
            return;
        }
        if (!resp.ok) throw new Error(`HTTP ${resp.status}`);

        const { seguindo, seguidores } = await resp.json();
        botao.setAttribute('aria-pressed', seguindo);
        botao.querySelector('span').textContent = seguindo ? 'Seguindo' : 'Seguir';
        botao.querySelector('i').className = seguindo ? 'fa-solid fa-check' : 'fa-solid fa-plus';
        document.querySelector('[data-seguidores]').textContent =
            `${seguidores.toLocaleString('pt-BR')} ${seguidores === 1 ? 'seguidor' : 'seguidores'}`;
    } catch (erro) {
        console.error(erro);
        mostrarToast('Não foi possível seguir agora. Tente novamente.');
    } finally {
        botao.disabled = false;
    }
});
