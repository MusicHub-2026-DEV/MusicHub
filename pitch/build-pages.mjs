// Turns each real MusicHub screen into a scoped fragment (markup + CSS) that a scene can embed.
import fs from "node:fs";
import path from "node:path";
import postcss from "postcss";
import prefixer from "postcss-prefix-selector";

const SITE = path.resolve(process.env.SITE || "site");
const PROJ = path.resolve("proj");
const OUT = path.join(PROJ, "build");
fs.mkdirSync(OUT, { recursive: true });

const pages = {
  login: "pages/login/login",
  home: "pages/home/home",
  artista: "pages/artistaView/artistaView",
  playlists: "pages/playlists/playlists",
};

const shared = ["Assets/css/base.css", "Assets/css/components.css"];

// images the site loads from the web are saved locally, so a render never waits on the network
const REMOTE = path.join(PROJ, "assets", "site", "remote");
fs.mkdirSync(REMOTE, { recursive: true });
const remote = new Map();
const localize = (url) => {
  if (!remote.has(url)) remote.set(url, `remote-${remote.size + 1}.jpg`);
  return `assets/site/remote/${remote.get(url)}`;
};

for (const [key, rel] of Object.entries(pages)) {
  const scope = `#${key}-page`;
  const html = fs.readFileSync(path.join(SITE, rel + ".html"), "utf8");
  let body = html.match(/<body[^>]*>([\s\S]*)<\/body>/)[1];
  body = body.replace(/<script[\s\S]*?<\/script>/g, "");
  const ids = [...body.matchAll(/\bid="([^"]+)"/g)].map((m) => m[1]);
  const seen = {};
  body = body
    .replace(/\bid="([^"]+)"/g, (m, id) => { seen[id] = (seen[id] || 0) + 1; return `id="${key}-${id}${seen[id] > 1 ? "-" + seen[id] : ""}"`; })
    .replace(/\bfor="([^"]+)"/g, `for="${key}-$1"`)
    .replace(/href="#([^"]+)"/g, `href="#${key}-$1"`)
    .replace(/href="[^"#][^"]*"/g, 'href="#"')
    .replace(/\.\.\/\.\.\/Assets\/Images\//g, "assets/site/Images/")
    .replace(/<!--[\s\S]*?-->/g, "")
    .replace(/https:\/\/images\.unsplash\.com\/[^"]+/g, (u) => localize(u.replace(/&amp;/g, "&")));

  let css = [...shared, rel + ".css"]
    .map((f) => fs.readFileSync(path.join(SITE, f), "utf8"))
    .join("\n")
    .replace(/@import url\([^)]*\);/g, "");

  const root = postcss.parse(css);
  // drop the reduced-motion block: in a render every frame is seeked, nothing should be shortened
  // transitions run on the browser clock; the scenes recreate them as tweens instead
  root.walkDecls(/^transition/, (d) => d.remove());
  // viewport units would follow the renderer's window, which starts small in each render worker:
  // pin them to the film's 1920 x 1080 frame
  root.walkDecls((d) => {
    d.value = d.value.replace(/(-?[\d.]+)(?:d|s|l)?(vh|vw|vmin|vmax)\b/g, (m, n, u) => {
      const base = { vh: 1080, vw: 1920, vmin: 1080, vmax: 1920 }[u];
      return `${+(n * base / 100).toFixed(2)}px`;
    });
  });
  root.walkAtRules("media", (r) => {
    if (r.params.includes("prefers-reduced-motion")) r.remove();
    // the film is always 1920 wide: drop the responsive rules, so a page measured before the
    // renderer sets its viewport (it starts small) lays out exactly as it is drawn
    else if (/(max|min)-width/.test(r.params)) r.remove();
  });
  const out = postcss([
    prefixer({
      prefix: scope,
      transform(prefix, selector, prefixed) {
        let s = selector;
        for (const id of ids) s = s.replace(new RegExp(`#${id}(?![\\w-])`, "g"), `#${key}-${id}`);
        if (/^(:root|html|body)$/.test(s)) return prefix;
        if (/^(html|body)\s+/.test(s)) return s.replace(/^(html|body)\s+/, prefix + " ");
        return `${prefix} ${s}`;
      },
    }),
  ]).process(root.toString()).css;

  // the video drives every state change itself, so CSS transitions must never smooth a seek
  const overrides = `
${scope} { position: absolute; left: 0; top: 0; width: 1920px; background-color: transparent; color: var(--texto); font-family: var(--fonte); font-size: 16px; line-height: 1.5; -webkit-font-smoothing: antialiased; }
${scope} .revelar { opacity: 1; translate: none; }
${scope} .bola { animation-iteration-count: 12; animation-fill-mode: both; }
${scope} .onda { animation-iteration-count: 40; animation-fill-mode: both; }
${scope} .playlist { animation: none; }
/* presentation look: the video's own glowing ground shows through; the site's chrome stays laid out but unseen */
${scope} header.cabecalho, ${scope} footer.rodape, ${scope} .hero > .fundo { visibility: hidden; }
`;
  fs.writeFileSync(path.join(OUT, `${key}.css`), out + overrides);
  fs.writeFileSync(path.join(OUT, `${key}.html`), `<div id="${key}-page" class="page">${body}</div>`);
  console.log(key, "ids:", ids.join(","));
}

for (const [url, file] of remote) {
  const dest = path.join(REMOTE, file);
  if (fs.existsSync(dest)) continue;
  const res = await fetch(url);
  if (!res.ok) throw new Error(`download failed ${res.status}: ${url}`);
  fs.writeFileSync(dest, Buffer.from(await res.arrayBuffer()));
  console.log("saved", file);
}
