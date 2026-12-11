const revealObserver = new IntersectionObserver(entries => {
    entries.forEach(entry => {
        if (entry.isIntersecting) {
            entry.target.classList.add('visivel');
            revealObserver.unobserve(entry.target);
        }
    });
}, { threshold: 0.1 });

document.querySelectorAll('.revelar').forEach(section => revealObserver.observe(section));

// Toast do Diogo (era das páginas albumView, criarPlaylist e reproducao), agora global: qualquer página pode chamar mostrarToast("mensagem").
// duracao: some sozinho depois disso (ms). Com 0 ele fica na tela até a próxima mensagem (usado no "Carregando...").
const toast = document.getElementById('toast');
let temporizadorToast;

function mostrarToast(msg, duracao = 3000) {
    toast.textContent = msg;
    toast.classList.add('visivel');
    clearTimeout(temporizadorToast);
    if (duracao) temporizadorToast = setTimeout(() => toast.classList.remove('visivel'), duracao);
}
