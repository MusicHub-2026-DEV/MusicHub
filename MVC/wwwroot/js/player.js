// Player provisório: toca pelo iFrame do Spotify (o mesmo da página de reprodução do site antigo), invisível no canto da tela.
// Quando o player do Diogo ficar pronto, é só trocar este arquivo: as views continuam usando o mesmo data-tocar.
//
// Como usar numa view: qualquer botão com data-tocar vira play/pause. O data-nome aparece no aviso ("Tocando ...").
//   <button type="button" data-tocar="spotify:track:ID" data-nome="Nome da música"><i class="fa-solid fa-play"></i> <span>Ouvir</span></button>
// Aceita track, album, artist ou playlist (spotify:album:ID...). Sem login no Spotify o navegador toca só a prévia de 30 segundos.

const alvo = document.getElementById('player-spotify');

let controlador = null;
let uriAtual = null;
let nomeAtual = '';
let tocando = false;
let carregando = false;

// se o Spotify não começar a tocar nesse tempo, avisamos que deu errado
let tempoLimite = null;

// carrega o script do Spotify uma vez só e cria o player na primeira vez que alguém clica em play
let pronto = null;

function criarPlayer(uri) {
    pronto ??= new Promise(resolve => {
        // precisa existir ANTES do script do Spotify carregar
        window.onSpotifyIframeApiReady = IFrameAPI => {
            IFrameAPI.createController(alvo, { uri, width: 300, height: 80 }, c => {
                controlador = c;

                // o Spotify avisa aqui sempre que toca, pausa ou termina
                c.addListener('playback_update', e => {
                    tocando = !e.data.isPaused;

                    // primeira atualização tocando = terminou de carregar
                    if (carregando && tocando) {
                        carregando = false;
                        clearTimeout(tempoLimite);

                        // a prévia tem ~30 s; a música inteira só toca com o navegador logado no Spotify
                        const previa = e.data.duration > 0 && e.data.duration <= 31000;
                        mostrarToast(`Tocando ${nomeAtual}${previa ? ' · prévia de 30 s' : ''}`);
                    }

                    atualizarBotoes();
                });

                // a música só pode começar depois que o player terminou de carregar
                c.addListener('ready', () => c.play());

                resolve();
            });
        };

        const script = document.createElement('script');
        script.src = 'https://open.spotify.com/embed/iframe-api/v1';
        script.onerror = () => falhou();
        document.head.appendChild(script);
    });

    return pronto;
}

async function alternar(botao) {
    const uri = botao.dataset.tocar;

    // mesma música: só pausa ou continua
    if (uri === uriAtual && controlador && !carregando) {
        controlador.togglePlay();
        return;
    }

    uriAtual = uri;
    nomeAtual = botao.dataset.nome ? `"${botao.dataset.nome}"` : 'a música';
    tocando = false;
    carregando = true;
    atualizarBotoes();
    mostrarToast(`Carregando ${nomeAtual}...`, 0);

    clearTimeout(tempoLimite);
    tempoLimite = setTimeout(falhou, 15000);

    if (!controlador) {
        await criarPlayer(uri);
        return;
    }

    // outra música: troca e toca (o listener 'ready' dá o play quando ela carregar)
    controlador.loadUri(uri);
}

function falhou() {
    carregando = false;
    tocando = false;
    atualizarBotoes();
    mostrarToast('Não foi possível tocar agora. Tente de novo.', 4000);
}

// deixa como "pausar" só o botão da música que está tocando; o resto volta pra "play"
function atualizarBotoes() {
    document.querySelectorAll('[data-tocar]').forEach(botao => {
        const esse = botao.dataset.tocar === uriAtual;
        const icone = botao.querySelector('i');
        const texto = botao.querySelector('span');

        if (icone) {
            icone.className = esse && carregando ? 'fa-solid fa-spinner fa-spin'
                : esse && tocando ? 'fa-solid fa-pause'
                : 'fa-solid fa-play';
        }

        // guarda o texto original ("Ouvir agora") pra devolver depois.
        // Só em botão com ícone: nos cards de humor o "Alegre" continua "Alegre", o card só fica destacado
        if (texto && icone) {
            texto.dataset.original ??= texto.textContent;
            texto.textContent = esse && carregando ? 'Carregando...'
                : esse && tocando ? 'Pausar'
                : texto.dataset.original;
        }

        botao.classList.toggle('tocando', esse && (tocando || carregando));
        botao.setAttribute('aria-pressed', esse && tocando);
    });
}

document.addEventListener('click', evento => {
    // botão de formulário dentro da linha (o "+" de adicionar à playlist) não é play: deixa o formulário enviar
    if (evento.target.closest('form')) return;

    // clicar em qualquer parte da linha de uma lista (Top 10, busca) também toca, não só no ▶
    const botao = evento.target.closest('[data-tocar]') ?? evento.target.closest('.top-item')?.querySelector('[data-tocar]');
    if (!botao) return;

    evento.preventDefault();
    alternar(botao);
});
