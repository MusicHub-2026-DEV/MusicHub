const express = require("express");
const path = require("path");
const crypto = require("crypto");
require("dotenv").config();

const { SPOTIFY_CLIENT_ID, SPOTIFY_CLIENT_SECRET, SPOTIFY_REDIRECT_URI, PORT = 3000 } = process.env;

const app = express()
app.use(express.json())

for (const pasta of ["Assets", "pages", "test", "design"]){
    app.use(`/${pasta}`, express.static(path.join(__dirname, pasta)))
}

app.get("/", (req, res) => res.redirect("/pages/home/home.html"));

// ================= LOGIN NO SPOTIFY =================
let accessToken = null;
let refreshToken = process.env.SPOTIFY_REFRESH_TOKEN || null;
let tokenExpiraEm = 0;
let stateDoLogin = null;

async function pedirToken(parametros) {
    const credenciais = Buffer.from(`${SPOTIFY_CLIENT_ID}:${SPOTIFY_CLIENT_SECRET}`).toString("base64")

    const resposta = await fetch("https://accounts.spotify.com/api/token", {
        method: "POST",
        headers: { Authorization: `Basic ${credenciais}`, "Content-Type": "application/x-www-form-urlencoded" },
        body: new URLSearchParams(parametros)
    })

    const dados = await resposta.json()

    if (!resposta.ok) {
        throw new Error(`Spotify recusou o token: ${JSON.stringify(dados)}`)
    }

    accessToken = dados.access_token
    refreshToken = dados.refresh_token || refreshToken
    tokenExpiraEm = Date.now() + (dados.expires_in - 60) * 1000
}

async function obterToken() {
    if (accessToken && Date.now() < tokenExpiraEm) return accessToken // valida se o acessToken existe e se ele AINDA não expirou.
    if (!refreshToken) return null // o refresh token não veio na requisição então retorna null

    try {
        await pedirToken({ grant_type: "refresh_token", refresh_token: refreshToken })
    } catch (erro) {
        console.error(erro.message)
        accessToken = null
    }

    return accessToken
}

// validando que o token realmente existe para as requisições
async function exigirLogin(req, res, next) {
    req.token = await obterToken();

    if (!req.token) {
        return res.status(401).json({ erro: "Spotify não autenticado" }); 
    }

    next();
}

// fazer buscas ou usar a API do spotify passando caminho, token de acesso e as opções se for preciso.
// as opções são enviadas como algo a mais para a requisição como o player do spotify.
// no player ele pede para mudar o estado de tocando ou seja:
// em um exemplo o spotify fala: player_do_musichub = {tocando: false}
// nos então trocamos com um put para: player_do_musichub = {tocando: true, musica:link}

async function spotify(caminho, token, opcoes = {}) {
    for (let tentativa = 1; tentativa <= 3; tentativa++) {
        const resposta = await fetch(`https://api.spotify.com/v1${caminho}`, {
            ...opcoes,
            headers: { Authorization: `Bearer ${token}`, "Content-Type": "application/json" }
        });

        if (resposta.status === 502 || resposta.status === 503) {
            await new Promise(pronto => setTimeout(pronto, 500 * tentativa));
            continue;
        }

        const texto = await resposta.text();

        if (!resposta.ok) {
            const erro = new Error(`Spotify ${resposta.status}: ${texto}`);
            erro.status = resposta.status;
            throw erro;
        }

        return texto ? JSON.parse(texto) : null;
    }

    throw new Error("Spotify fora do ar");
}

app.get("/auth/login", (req, res) => {
    stateDoLogin = crypto.randomBytes(16).toString("hex");

    const params = new URLSearchParams({
        response_type: "code",
        client_id: SPOTIFY_CLIENT_ID,
        scope: "streaming user-read-email user-read-private user-read-playback-state user-modify-playback-state",
        redirect_uri: SPOTIFY_REDIRECT_URI,
        state: stateDoLogin
    });

    res.redirect(`https://accounts.spotify.com/authorize?${params}`);
});

app.get("/auth/callback", async (req, res) => {
    if (!req.query.code || req.query.state !== stateDoLogin) {
        return res.status(400).send("Login inválido, tente de novo.");
    }

    await pedirToken({ grant_type: "authorization_code", code: req.query.code, redirect_uri: SPOTIFY_REDIRECT_URI });

    console.log("Spotify autenticado. REFRESH TOKEN (coloque no .env):");
    console.log(refreshToken);

    res.redirect("/pages/home/home.html");
});

app.get("/auth/token", exigirLogin, (req, res) => {
    res.json({ access_token: req.token });
});

// ================= MÚSICAS =================
app.get("/api/spotify/search", exigirLogin, async (req, res) => {
    if (!req.query.q) {
        return res.status(400).json({ erro: "Informe uma música" });
    }

    const limite = Math.min(Math.max(parseInt(req.query.limit) || 5, 1), 30);
    const faixas = [];

    while (faixas.length < limite) {
        const params = new URLSearchParams({
            q: req.query.q,
            type: "track",
            limit: Math.min(10, limite - faixas.length),
            offset: faixas.length
        });

        const { tracks } = await spotify(`/search?${params}`, req.token);
        faixas.push(...tracks.items);

        if (tracks.items.length < 10) break;
    }

    res.json(faixas.map(faixa => ({
        id: faixa.id,
        nome: faixa.name,
        artista: faixa.artists.map(artista => artista.name).join(", "),
        capa: faixa.album.images[0]?.url,
        duracao: faixa.duration_ms,
        uri: faixa.uri,
        url: faixa.external_urls.spotify
    })));
});

app.put("/api/spotify/play", exigirLogin, async (req, res) => {
    const { uri, deviceId } = req.body;

    if (!uri || !deviceId) {
        return res.status(400).json({ erro: "URI ou deviceId ausente" });
    }

    await spotify(`/me/player/play?device_id=${encodeURIComponent(deviceId)}`, req.token, {
        method: "PUT",
        body: JSON.stringify({ uris: [uri] })
    });

    res.sendStatus(204);
});

// ================= TOP HITS (home) =================
// ranking do kworb.net, porque a API do Spotify não libera o Top 50 para apps novos
let topHits = null;

function textoDoHtml(texto) {
    return texto
        .replace(/&quot;/g, '"')
        .replace(/&#0?39;/g, "'")
        .replace(/&lt;/g, "<")
        .replace(/&gt;/g, ">")
        .replace(/&amp;/g, "&");
}

async function top2(pagina, lugar) {
    const html = await (await fetch(pagina)).text();

    const linha = /<a href="\.\.\/artist\/[^"]+">([^<]+)<\/a> - <a href="\.\.\/track\/([A-Za-z0-9]+)\.html">([^<]+)<\/a>/g;
    const faixas = [...html.matchAll(linha)].slice(0, 2);

    return Promise.all(faixas.map(async ([, artista, id, nome], i) => {
        const url = `https://open.spotify.com/track/${id}`;
        const { thumbnail_url } = await (await fetch(`https://open.spotify.com/oembed?url=${url}`)).json();

        return { nome: textoDoHtml(nome), artista: textoDoHtml(artista), capa: thumbnail_url, url, ranking: `#${i + 1} ${lugar}` };
    }));
}

// o kworb demora uns segundos, então buscamos ao ligar o servidor e uma vez por dia, e a rota só devolve o que já está pronto
async function atualizarTopHits() {
    try {
        const [mundo, brasil] = await Promise.all([
            top2("https://kworb.net/spotify/country/global_daily.html", "no mundo"),
            top2("https://kworb.net/spotify/country/br_daily.html", "no Brasil")
        ]);

        topHits = [mundo[0], brasil[0], mundo[1], brasil[1]];
    } catch (erro) {
        console.error("Erro ao buscar os top hits:", erro.message);
    }
}

atualizarTopHits();
setInterval(atualizarTopHits, 24 * 60 * 60 * 1000);

// bucasmos os hits do spotify para carregar no home e se precisar em outros lugares
app.get("/api/top-hits", (req, res) => {
    if (!topHits) {
        return res.status(503).json({ erro: "Top hits ainda carregando" });
    }

    res.json(topHits);
});

// ================= ERROS =================
// o Express 5 manda para cá os erros das rotas async
app.use((erro, req, res, next) => {
    console.error(erro);
    res.status(erro.status || 500).json({ erro: erro.message });
});


// Iniciando servidor no localhost e porta padrao 3000.

app.listen(PORT, "127.0.0.1", () => {
    console.log(`Servidor rodando em http://127.0.0.1:${PORT}`);
});