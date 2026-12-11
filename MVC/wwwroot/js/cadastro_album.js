/* ==========================================================================
   ADICIONAR / EDITAR ÁLBUM (admin)
   1. Prévia da capa escolhida, antes de enviar o formulário
   2. Busca e contador na lista de artistas
   ========================================================================== */

// ---------- 1. Prévia da capa ----------
const inputCapa = document.getElementById("capa");
const preview = document.querySelector("[data-capa-preview] img");

if (inputCapa && preview) {
    const capaOriginal = preview.getAttribute("src");

    inputCapa.addEventListener("change", () => {
        const arquivo = inputCapa.files[0];

        // tirou o arquivo: volta para a capa que já estava (no Editar) ou para o vazio
        if (!arquivo) {
            preview.src = capaOriginal;
            preview.hidden = !capaOriginal;
            return;
        }

        preview.src = URL.createObjectURL(arquivo);
        preview.hidden = false;
    });
}

// ---------- 2. Artistas ----------
const seletor = document.querySelector("[data-artistas]");

if (seletor) {
    const busca = seletor.querySelector("[data-artistas-busca]");
    const contador = seletor.querySelector("[data-artistas-contador]");
    const nenhum = seletor.querySelector("[data-artistas-nenhum]");
    const chips = [...seletor.querySelectorAll(".chip-opcao")];

    function atualizarContador() {
        const total = chips.filter((chip) => chip.querySelector("input").checked).length;
        contador.textContent = total === 0 ? "" : total === 1 ? "1 selecionado" : `${total} selecionados`;
    }

    function filtrar() {
        const texto = busca.value.trim().toLowerCase();
        let visiveis = 0;

        for (const chip of chips) {
            // artista marcado continua visível mesmo fora da busca, para não sumir da tela
            const mostra = texto === "" || chip.dataset.nome.includes(texto) || chip.querySelector("input").checked;
            chip.hidden = !mostra;
            if (mostra) visiveis++;
        }

        nenhum.hidden = visiveis > 0;
    }

    busca.addEventListener("input", filtrar);
    seletor.addEventListener("change", atualizarContador);
    atualizarContador();
}
