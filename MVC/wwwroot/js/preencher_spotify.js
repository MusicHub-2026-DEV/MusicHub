/* ==========================================================================
   BOTÃO "PREENCHER COM O SPOTIFY" (formulários de música e de álbum do admin)
   Pega o link colado, pede os dados para GET /Admin/Importar/Preencher (ImportarAdminController)
   e preenche os campos. Não salva nada: o admin revisa e clica em Cadastrar/Salvar.
   Cada clique gasta 1 da cota do Spotify.
   ========================================================================== */

const botaoSpotify = document.querySelector("[data-preencher-spotify]");

if (botaoSpotify) {
    const tipo = botaoSpotify.dataset.preencherSpotify;   // "track" ou "album"
    const status = botaoSpotify.parentElement.querySelector("[data-preencher-status]");
    const inputLink = document.getElementById("LinkSpotify");

    // muda o valor de um campo e avisa os outros scripts da página (ex.: filtro de álbuns)
    function definir(id, valor) {
        const campo = document.getElementById(id);
        if (!campo || valor == null) return;

        if (campo.type === "checkbox") campo.checked = valor;
        else campo.value = valor;

        campo.dispatchEvent(new Event("change", { bubbles: true }));
    }

    function mostrar(mensagem, tipoMensagem) {
        status.innerHTML = mensagem;
        status.className = "spotify-status " + (tipoMensagem || "");
    }

    // o texto vem do Spotify: escapa antes de colocar no innerHTML
    function texto(valor) {
        const div = document.createElement("div");
        div.textContent = valor;
        return div.innerHTML;
    }

    // ---------- Música ----------
    function preencherMusica(dados) {
        const idAtual = Number(document.getElementById("IdMusica")?.value || 0);

        if (dados.idJaCadastrada && dados.idJaCadastrada !== idAtual) {
            mostrar("Essa música já está cadastrada na biblioteca.", "erro");
            return;
        }

        definir("Nome", dados.nome);
        definir("Duracao", dados.duracao);
        definir("NumeroFaixa", dados.numeroFaixa);
        definir("Explicito", dados.explicito);
        definir("LinkSpotify", "https://open.spotify.com/track/" + dados.spotifyId);

        if (dados.album.idAlbum) {
            // limpa o filtro de artista antes, senão o álbum pode estar escondido no select
            definir("artista", "");
            definir("album", dados.album.idAlbum);
            mostrar(`Dados preenchidos. Álbum: <strong>${texto(dados.album.nome)}</strong>. Confira e salve.`, "sucesso");
        } else {
            mostrar(`Dados preenchidos, mas o álbum <strong>${texto(dados.album.nome)}</strong> (${texto(dados.album.artistas)}) ainda não está cadastrado. Cadastre ou importe o álbum primeiro e depois escolha ele aqui.`, "aviso");
        }
    }

    // ---------- Álbum ----------
    function preencherAlbum(dados) {
        const idAtual = Number(document.getElementById("IdAlbum")?.value || 0);

        if (dados.idJaCadastrado && dados.idJaCadastrado !== idAtual) {
            mostrar("Esse álbum já está cadastrado na biblioteca.", "erro");
            return;
        }

        definir("Nome", dados.nome);
        definir("DataLancamento", dados.dataLancamento);
        definir("LinkSpotify", "https://open.spotify.com/album/" + dados.spotifyId);

        const radioTipo = document.querySelector(`input[name="Tipo"][value="${dados.tipo}"]`);
        if (radioTipo) radioTipo.checked = true;

        // capa: a URL vai no campo escondido CaminhoCapa e aparece na prévia
        if (dados.capa) {
            const campoCapa = document.querySelector("[data-capa-url]");
            const preview = document.querySelector("[data-capa-preview] img");
            if (campoCapa) campoCapa.value = dados.capa;
            if (preview) {
                preview.src = dados.capa;
                preview.hidden = false;
            }
        }

        // artistas: marca os que já estão no banco
        const faltando = [];
        for (const artista of dados.artistas) {
            const caixa = artista.idArtista && document.querySelector(`input[name="IdArtistas"][value="${artista.idArtista}"]`);
            if (caixa) {
                caixa.checked = true;
                caixa.dispatchEvent(new Event("change", { bubbles: true }));
            } else {
                faltando.push(artista.nome);
            }
        }

        let mensagem = "Dados preenchidos. Escolha o gênero (o Spotify não informa), confira e salve.";
        let tipoMensagem = "sucesso";

        if (faltando.length > 0) {
            mensagem += ` Artista não cadastrado: <strong>${faltando.map(texto).join(", ")}</strong>.`;
            tipoMensagem = "aviso";
        }

        if (dados.faixas > 0 && !idAtual) {
            mensagem += ` As ${dados.faixas} músicas não entram por aqui: para trazer o álbum inteiro use <strong>Importar do Spotify</strong>.`;
        }

        mostrar(mensagem, tipoMensagem);
    }

    // ---------- Clique ----------
    botaoSpotify.addEventListener("click", async () => {
        if (!inputLink.value.trim()) {
            mostrar(tipo === "track" ? "Cole o link da música primeiro." : "Cole o link do álbum primeiro.", "erro");
            inputLink.focus();
            return;
        }

        botaoSpotify.disabled = true;
        mostrar("Buscando no Spotify...", "");

        try {
            const url = `${botaoSpotify.dataset.url}?tipo=${tipo}&link=${encodeURIComponent(inputLink.value.trim())}`;
            const resposta = await fetch(url, { headers: { Accept: "application/json" } });
            const dados = await resposta.json();

            if (!resposta.ok) {
                mostrar(texto(dados.erro || "Não foi possível buscar no Spotify."), "erro");
                return;
            }

            if (tipo === "track") preencherMusica(dados);
            else preencherAlbum(dados);
        } catch {
            mostrar("Não foi possível buscar no Spotify. Tente de novo.", "erro");
        } finally {
            botaoSpotify.disabled = false;
        }
    });
}
