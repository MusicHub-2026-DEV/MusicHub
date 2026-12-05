// Shared helpers for the MusicHub pitch scenes. Every helper only adds tweens at absolute times,
// so each frame is a pure function of timeline time.
(function () {
  const E = (name, bez) => CustomEase.create(name, bez);
  gsap.registerPlugin(CustomEase);
  // The site's own CSS easings, copied from its stylesheets
  const ease = {
    css: E("mh-ease", "0.25,0.1,0.25,1"), // CSS "ease" (.revelar, .playlist entrar, carousel)
    cssOut: E("mh-ease-out", "0,0,0.58,1"), // CSS "ease-out" (slide image settle)
    std: E("mh-std", "0.4,0,0.2,1"), // painel + fundo rotation (login.css)
    sair: E("mh-sair", "0.55,0.08,0.68,0.53"), // .form-conteudo leaving
    entrar: E("mh-entrar", "0.16,1,0.3,1"), // .form-conteudo.entrando
    pulo: E("mh-pulo", "0.68,-0.55,0.27,1.55"), // .forms slide with overshoot
  };

  // Layout of an element relative to its page, measured before any tween touches transforms
  function rect(el, page) {
    const a = el.getBoundingClientRect();
    const p = page.getBoundingClientRect();
    // in page pixels: the renderer can mount the stage scaled, so undo whatever scale the page is drawn at
    const k = page.offsetWidth ? p.width / page.offsetWidth : 1;
    const x = (a.left - p.left) / k, y = (a.top - p.top) / k, w = a.width / k, h = a.height / k;
    return { x, y, w, h, cx: x + w / 2, cy: y + h / 2 };
  }

  // A camera state: page scale s, page point (fx, fy) placed at screen point (sx, sy)
  function cam(s, fx, fy, sx = 960, sy = 540) {
    return { scale: s, x: sx - fx * s, y: sy - fy * s };
  }
  function toScreen(c, px, py) {
    return { x: c.x + px * c.scale, y: c.y + py * c.scale };
  }

  // Cursor: its tip is the element's top-left corner
  function cursorTo(tl, cur, p, t, d = 0.5, e = "power3.inOut") {
    tl.to(cur, { x: p.x, y: p.y, duration: d, ease: e }, t);
  }
  function click(tl, cur, t, target) {
    tl.to(cur, { scale: 0.82, duration: 0.07, ease: "power2.out" }, t);
    tl.to(cur, { scale: 1, duration: 0.14, ease: "power2.out" }, t + 0.07);
    if (target) {
      tl.to(target, { scale: 0.96, duration: 0.07, ease: "power2.out" }, t);
      tl.to(target, { scale: 1, duration: 0.16, ease: "power2.out" }, t + 0.07);
    }
  }
  // Types text into an input at a steady rate (chars per second)
  function type(tl, input, text, t, cps = 14) {
    const o = { n: 0 };
    tl.fromTo(
      o,
      { n: 0 },
      {
        n: text.length,
        duration: text.length / cps,
        ease: "none",
        onUpdate: () => (input.value = text.slice(0, Math.round(o.n))),
      },
      t,
    );
  }

  // Lower-left chapter tag: number then word, word blurs in letter by letter
  function chapter(tl, el, t, hold) {
    const num = el.querySelector(".cap-num");
    const bar = el.querySelector(".cap-bar");
    const letters = el.querySelectorAll(".cap-word span");
    tl.fromTo(el, { autoAlpha: 0 }, { autoAlpha: 1, duration: 0.01 }, t);
    tl.fromTo(bar, { scaleX: 0 }, { scaleX: 1, duration: 0.45, ease: "expo.out" }, t);
    tl.fromTo(num, { opacity: 0, x: -12 }, { opacity: 1, x: 0, duration: 0.4, ease: "expo.out" }, t + 0.05);
    tl.fromTo(letters, { opacity: 0, filter: "blur(8px)" }, { opacity: 1, filter: "blur(0px)", duration: 0.18, stagger: 0.035, ease: "power2.out" }, t + 0.15);
    const out = t + hold;
    tl.to(letters, { opacity: 0, filter: "blur(6px)", duration: 0.14, stagger: 0.015, ease: "power2.in" }, out);
    tl.to([num, bar], { opacity: 0, duration: 0.18, ease: "power2.in" }, out + 0.08);
  }
  function splitLetters(el) {
    const w = el.querySelector(".cap-word");
    w.innerHTML = [...w.textContent].map((c) => `<span>${c === " " ? "&nbsp;" : c}</span>`).join("");
  }

  // A slow push on the whole stage, so no frame of a scene is ever still. The cursor lives inside
  // the same wrapper, so it stays on the elements it points at.
  function drift(tl, el, dur, amount = 0.025) {
    tl.fromTo(el, { scale: 1 }, { scale: 1 + amount, duration: dur, ease: "sine.inOut" }, 0);
  }

  // Only the pieces in `keep` stay on screen; the rest of `all` fades away (one UI piece at a time)
  function focus(tl, t, all, keep, d = 0.45) {
    all.forEach((el) => tl.to(el, { opacity: keep.includes(el) ? 1 : 0, duration: d, ease: "power2.inOut" }, t));
  }
  function focusSet(tl, all, keep) {
    all.forEach((el) => tl.set(el, { opacity: keep.includes(el) ? 1 : 0 }, 0));
  }
  // Depth transitions: a scene arrives from slightly behind, out of focus, and leaves past the camera
  function enter(tl, el, t = 0, d = 0.6) {
    tl.fromTo(el, { opacity: 0, scale: 0.9, filter: "blur(16px)" }, { opacity: 1, scale: 1, filter: "blur(0px)", duration: d, ease: "power3.out" }, t);
  }
  function exit(tl, el, t, d = 0.45) {
    tl.to(el, { opacity: 0, scale: 1.08, filter: "blur(16px)", duration: d, ease: "power2.in" }, t);
  }
  // union of rects
  function union(...rs) {
    const x = Math.min(...rs.map((r) => r.x)), y = Math.min(...rs.map((r) => r.y));
    const x2 = Math.max(...rs.map((r) => r.x + r.w)), y2 = Math.max(...rs.map((r) => r.y + r.h));
    return { x, y, w: x2 - x, h: y2 - y, cx: (x + x2) / 2, cy: (y + y2) / 2 };
  }

  // Revelar: same values as components.css (.revelar → .visivel)
  function revelar(tl, el, t) {
    tl.fromTo(el, { opacity: 0, y: 32 }, { opacity: 1, y: 0, duration: 0.7, ease: ease.css }, t);
  }

  // ---- Film time ----
  // The scene scripts are written on a 60 s "script" clock. The film plays that clock at a different speed
  // per stretch (REGIONS: script from, to, film seconds per script second) and holds still at some instants
  // (HOLDS: script time, film seconds) so each song plays on its own with its element on screen.
  // music.py and timing.py read the same block.
  const WARP = /*WARP*/{
    "regions": [[0, 6.5, 2.0], [6.5, 12.8, 1.4], [12.8, 19.45, 1.0], [19.45, 37.25, 1.3], [37.25, 45.2, 1.4], [45.2, 53.15, 1.3], [53.15, 60, 2.0]],
    "holds": [[22.35, 3.5], [25.3, 5.5], [26.3, 5.5], [29.1, 5.5], [31.3, 5.5], [32.85, 6.0], [33.85, 6.0], [35.75, 6.0], [36.65, 4.6], [47.22, 4.0], [48.6, 6.5], [49.85, 6.5], [51.85, 4.0]],
    "scenes": {"intro": [0, 8], "login": [6.8, 13.2], "home": [19.4, 18], "artista": [37.25, 8.3], "playlists": [45.2, 9], "final": [53.8, 6.2]}
  }/*/WARP*/;
  // knots: [script, film] pairs; a hold is two knots with the same script time
  const KN = (() => {
    const pts = new Set([0]);
    WARP.regions.forEach(([a, b]) => { pts.add(a); pts.add(b); });
    WARP.holds.forEach(([t]) => pts.add(t));
    const xs = [...pts].sort((a, b) => a - b), rate = (t) => WARP.regions.find(([a, b]) => t >= a && t < b)[2];
    const k = [[0, 0]];
    for (let i = 0; i < xs.length; i++) {
      const h = WARP.holds.find(([t]) => t === xs[i]);
      if (h) k.push([xs[i], k[k.length - 1][1] + h[1]]);
      if (i + 1 < xs.length) k.push([xs[i + 1], k[k.length - 1][1] + (xs[i + 1] - xs[i]) * rate(xs[i])]);
    }
    return k;
  })();
  // script time -> film time (at a hold, the moment the hold starts)
  function W(t) {
    for (let i = 1; i < KN.length; i++) if (t <= KN[i][0] && KN[i][0] > KN[i - 1][0]) return KN[i - 1][1] + ((t - KN[i - 1][0]) / (KN[i][0] - KN[i - 1][0])) * (KN[i][1] - KN[i - 1][1]);
    return KN[KN.length - 1][1];
  }
  const FILM = KN[KN.length - 1][1];
  // Plays a scene's timeline (written in script time) on the film clock: each stretch of the warp
  // becomes a linear tween of the scene's own time; holds keep it still.
  function stretch(tl, id) {
    const [s0, d] = WARP.scenes[id], s1 = s0 + d, f0 = W(s0);
    const o = gsap.timeline({ paused: true });
    for (let i = 1; i < KN.length; i++) {
      const [sa, fa] = KN[i - 1], [sb, fb] = KN[i];
      const a = Math.max(sa, s0), b = Math.min(sb, s1);
      if (b < a || (sb > sa && b === a) || fb === fa) continue;
      const ta = sb > sa ? fa + ((a - sa) / (sb - sa)) * (fb - fa) : fa, tb = sb > sa ? fa + ((b - sa) / (sb - sa)) * (fb - fa) : fb;
      if (tb <= ta) continue;
      o.fromTo(tl, { totalTime: a - s0 }, { totalTime: b - s0, duration: tb - ta, ease: "none", immediateRender: false }, ta - f0);
    }
    o.set(tl, { totalTime: 0 }, 0);
    return o;
  }
  window.MH = { WARP, W, FILM, stretch, focus, focusSet, enter, exit, union, drift, ease, rect, cam, toScreen, cursorTo, click, type, chapter, splitLetters, revelar };
})();
