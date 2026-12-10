/* =====================================================
   ALBUM VIEW (Views/Album/Index.cshtml)
   - salvar álbum na biblioteca (POST /Album/Favoritar, precisa de login)
   - menu "mais opções" + copiar link
   Tocar o álbum ou uma faixa fica com o player global (player.js),
   pelos botões com data-tocar. O toast é o global (site.js).
   ===================================================== */

const $ = (seletor, raiz = document) => raiz.querySelector(seletor);

const formSalvar = $("#formSalvar");
const btnSalvar = $("#btnSalvar");
const btnMais = $("#btnMais");
const menuMais = $("#menuMais");
const btnCopiar = $("#btnCopiar");

// ---------- SALVAR ÁLBUM ----------
function mostrarSalvo(salvo) {
    btnSalvar.classList.toggle("salvo", salvo);
    $("i", btnSalvar).className = `${salvo ? "fa-solid" : "fa-regular"} fa-heart`;
    $("span", btnSalvar).textContent = salvo ? "Salvo" : "Salvar";
    btnSalvar.setAttribute("aria-pressed", String(salvo));
}

// envia por fetch para a música que está tocando não parar (recarregar a página pararia o player)
formSalvar.addEventListener("submit", async (e) => {
    e.preventDefault();

    if (formSalvar.dataset.logado !== "true") {
        mostrarToast("Entre na sua conta para salvar o álbum.");
        return;
    }

    btnSalvar.disabled = true;
    try {
        // o FormData leva junto o token antiforgery que o asp-action colocou no formulário
        const resp = await fetch(formSalvar.action, {
            method: "POST",
            body: new FormData(formSalvar),
            headers: { Accept: "application/json" },
        });

        // sessão expirou: o [Authorize] redireciona para o login
        if (resp.redirected) {
            mostrarToast("Sua sessão expirou. Entre novamente para salvar.");
            return;
        }
        if (!resp.ok) throw new Error(`HTTP ${resp.status}`);

        const { salvo } = await resp.json();
        mostrarSalvo(salvo);
        mostrarToast(salvo ? "Álbum salvo na sua biblioteca." : "Álbum removido da sua biblioteca.");
    } catch (erro) {
        console.error(erro);
        mostrarToast("Não foi possível salvar agora. Tente novamente.");
    } finally {
        btnSalvar.disabled = false;
    }
});

// ---------- MENU "MAIS OPÇÕES" ----------
function fecharMenu() {
    menuMais.hidden = true;
    btnMais.setAttribute("aria-expanded", "false");
}

btnMais.addEventListener("click", () => {
    menuMais.hidden = !menuMais.hidden;
    btnMais.setAttribute("aria-expanded", String(!menuMais.hidden));
});

document.addEventListener("click", (e) => {
    if (!menuMais.hidden && !menuMais.contains(e.target) && !btnMais.contains(e.target)) fecharMenu();
});

document.addEventListener("keydown", (e) => {
    if (e.key === "Escape" && !menuMais.hidden) {
        fecharMenu();
        btnMais.focus();
    }
});

btnCopiar.addEventListener("click", async () => {
    fecharMenu();
    try {
        await navigator.clipboard.writeText(location.href);
        mostrarToast("Link do álbum copiado.");
    } catch {
        mostrarToast("Não foi possível copiar o link.");
    }
});
