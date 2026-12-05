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

  // The whole film runs F times slower than the scene scripts are written: more time for every song.
  // Each scene's timeline is played inside a wrapper at 1/F speed, so its own times stay as written.
  const F = 1.5;
  function stretch(tl) {
    const o = gsap.timeline({ paused: true });
    tl.paused(false).timeScale(1 / F);
    o.add(tl, 0);
    return o;
  }
  window.MH = { F, stretch, focus, focusSet, enter, exit, union, drift, ease, rect, cam, toScreen, cursorTo, click, type, chapter, splitLetters, revelar };
})();
