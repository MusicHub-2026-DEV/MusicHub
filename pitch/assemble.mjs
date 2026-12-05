// Fills the scene sources in src/ with the real screens and writes proj/compositions/.
import fs from "node:fs";
import path from "node:path";

const PROJ = path.resolve("proj");
const SRC = path.resolve("src");
const BUILD = path.join(PROJ, "build");
const OUT = path.join(PROJ, "compositions");
fs.mkdirSync(OUT, { recursive: true });

const cursorSvg = `<svg viewBox="0 0 23 32"><path d="M2 1.5v24.2l6.2-5.9 4.2 9.6 4.4-1.9-4.2-9.4h8.6z" fill="#fff" stroke="#111" stroke-width="1.6" stroke-linejoin="round"/></svg>`;

const fix = {
  // <use> clones live in a shadow tree that the scoped selectors cannot reach: inline the wave paths instead
  login: (h) => {
    const sym = h.match(/<symbol id="login-ondas"[^>]*>([\s\S]*?)<\/symbol>/)[1];
    return h.replace(/<svg class="painel-ondas"><use href="#login-ondas"\/><\/svg>/g, `<svg class="painel-ondas" viewBox="0 0 700 600" preserveAspectRatio="none">${sym}</svg>`);
  },
  // the carousel dots are made by home.js at load; written here as markup, first one active
  home: (h) =>
    h.replace(
      '<div class="pontos"></div>',
      '<div class="pontos">' + [0, 1, 2, 3].map((i) => `<button class="ponto${i ? "" : " ativo"}" aria-label="Slide ${i + 1}"></button>`).join("") + "</div>",
    ),
};

for (const f of fs.readdirSync(SRC)) {
  let s = fs.readFileSync(path.join(SRC, f), "utf8");
  s = s.replace(/\/\*CSS:(\w+)\*\//g, (_, k) => fs.readFileSync(path.join(BUILD, `${k}.css`), "utf8"));
  s = s.replace(/<!--PAGE:(\w+)-->/g, (_, k) => {
    const h = fs.readFileSync(path.join(BUILD, `${k}.html`), "utf8");
    return fix[k] ? fix[k](h) : h;
  });
  s = s.replace(/<!--CURSOR:([\w-]+)-->/g, (_, id) => `<div id="${id}" class="cursor">${cursorSvg}</div>`);
  fs.writeFileSync(path.join(OUT, f), s);
  console.log("wrote", f);
}
