const inputCapa = document.getElementById("capa");
const preview = document.querySelector("[data-capa-preview] img");

if (inputCapa && preview) {
    const capaOriginal = preview.getAttribute("src");

    inputCapa.addEventListener("change", () => {
        const arquivo = inputCapa.files[0];

        // cancelou a escolha do arquivo: mostra a capa que vai ser salva (a do Spotify, se o "Preencher" trouxe uma)
        if (!arquivo) {
            const capa = document.querySelector("[data-capa-url]")?.value || capaOriginal;
            preview.src = capa;
            preview.hidden = !capa;
            return;
        }

        preview.src = URL.createObjectURL(arquivo);
        preview.hidden = false;
    });
}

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
