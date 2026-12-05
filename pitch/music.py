# Writes the music clips into proj/index.html between the MUSIC markers.
# Every time below is on the script clock (the 60 s the scenes are written in); warp.py turns it into film time,
# with the same numbers the scenes use (WARP in proj/assets/lib/mh.js).
# One song at a time: each one plays on its own while its element is on screen, with a short overlap at the cut.
import json, re
from warp import W, FILM

LIM = {"type": "limiter", "id": "lim", "label": "Ceiling", "params": {"limit": -1}}
def lp(f=18000): return {"type": "lowpass", "id": "lp", "params": {"frequency": f}}
def hp(f=20): return {"type": "highpass", "id": "hp", "params": {"frequency": f}}
def rv(wet=0, size=0.8): return {"type": "reverb", "id": "rv", "label": "Distance", "params": {"size": size, "damping": 0.5, "wet": wet, "dry": 0.9}}
def dl(mix=0, ms=375, fb=0.45): return {"type": "delay", "id": "dl", "label": "Echo", "params": {"time": ms, "feedback": fb, "mix": mix}}
def ls(g=0): return {"type": "lowshelf", "id": "ls", "params": {"frequency": 100, "gain": g}}
# lane points are (film seconds from the clip start, value); helpers below build them from script times
def lane(target, *pts): return {"target": target, "points": [{"t": round(t, 3), "v": v} for t, v in pts]}
# tuning in: a narrow band that opens in 0.2 s, like a radio landing on a station
def TUNE(f0=0): return [lane("fx.hp.frequency", (0, 1400), (0.2, 20)), lane("fx.lp.frequency", (0, 2600), (0.2, 18000))]

M4A = {"ipanema", "doiwanna", "sicko", "tliktb", "thisilove", "cometogether", "sevennation"}  # audio copied from the MP4s as is

# id, file, script from, script to, source start, gain (never above 1), chain, lanes(clip film start -> list), note
# "src" is the source second at the clip's first film frame
X = 0.25  # overlap at each cut, film seconds: the old song fades while the new one is already there
clips = [
  ("m01", "sevennation", 0, 6.5, 0.5, 0.62, [LIM], None,
   "Seven Nation Army: the riff alone under the question, the drums land with the logo (8.3 s in the song = the logo at 7.8 s); out before the voice"),
  ("m02", "thisilove", 6.5, 19.45, 152.85, 0.62, [rv(0.05, 0.85), LIM], None,
   "This I Love, the solo (2:33 on): from the cut to the login through the sign-up, out on 'Criar sua conta'"),
  ("m03", "dracula", 19.45, 24.4, None, 0.55, [hp(300), lp(5000), LIM],
   lambda f0: [lane("fx.hp.frequency", (0, 300), (W(22.95) - f0, 300), (W(22.95) - f0 + 0.3, 20)),
               lane("fx.lp.frequency", (0, 5000), (W(22.95) - f0, 5000), (W(22.95) - f0 + 0.3, 18000))],
   "Dracula: small, like a phone speaker, while 'Dracula' is typed; opens to full on 'Buscar' as 'Run from the sunlight' starts"),
  ("m04", "seeyouagain", 24.4, 25.77, 51.0, 0.95, [LIM], None, "See You Again, 'Can I get a kiss' (card Flower Boy)"),
  ("m05", "flower", 25.77, 28.0, 59.95, 0.34, [LIM], None, "Flower in a Hurricane, chorus (The Slow Rush cover)"),
  ("m06", "505", 28.0, 30.6, 148.0, 0.42, [LIM], None, "505, 'But I crumble completely' (carousel)"),
  ("m07", "texas", 30.6, 32.4, 41.0, 0.52, [hp(), lp(), LIM], TUNE, "Choosin' Texas, 'I got a spark, she's from Texas' (1st in the Top 10)"),
  ("m08", "taok", 32.4, 33.4, 36.75, 0.44, [hp(), lp(), LIM], TUNE, "Tá OK, beat only (0:36.5 to 0:44.3), out before the voice at 0:44.6 (card Alegre)"),
  ("m09", "creep", 33.4, 35.3, 59.0, 0.44, [hp(), lp(), LIM], TUNE, "Creep, 'But I'm a creep, I'm a weirdo' (card Triste)"),
  ("m10", "ipanema", 35.3, 36.2, 90.0, 0.81, [hp(), lp(), LIM], TUNE, "Garota de Ipanema, instrumental (card Cansado)"),
  ("m11", "sicko", 36.2, 37.25, 58.15, 0.52, [hp(), lp(), LIM], TUNE, "SICKO MODE, into the beat switch, out before the voice at 1:04.7 (card Fit)"),
  ("m12", "tliktb", 37.25, 45.2, 9.65, 0.32, [lp(700), ls(), rv(0), dl(0, 333, 0.5), LIM],
   lambda f0: [lane("fx.lp.frequency", (0, 700), (0.5, 18000), (W(43.2) - f0, 18000), (W(43.75) - f0, 2400)),
               lane("fx.ls.gain", (0, 0), (W(39.68) - f0, 0), (W(39.72) - f0, 7), (W(40.3) - f0, 0)),
               lane("fx.rv.wet", (0, 0), (W(43.2) - f0, 0), (W(43.75) - f0, 0.3))],
   "The Less I Know the Better, bass intro only: filter opens, bass kick on 'Seguir', a little distant on the way out"),
  ("m13", "doiwanna", 45.2, 47.9, 0.75, 0.85, [LIM], None, "Do I Wanna Know?, the riff (Minhas playlists)"),
  ("m14", "seeyouagain", 47.9, 49.15, 62.6, 1.0, [hp(), lp(), LIM], TUNE, "See You Again (filter Privadas) - to be swapped for a new song"),
  ("m15", "doiwanna", 49.15, 50.4, 71.6, 0.8, [hp(), lp(), LIM], TUNE, "Do I Wanna Know? chorus (filter Públicas) - to be swapped for a new song"),
  ("m16", "cometogether", 50.4, 53.15, 69.5, 0.53, [hp(), lp(), LIM], TUNE, "Come Together, 'Come together, right now' (filter Todas, Clássicos)"),
  ("m17", "thisilove", 53.15, 60, 216.3, 0.62, [rv(0.1, 0.85), LIM],
   lambda f0: [lane("fx.rv.wet", (0, 0.1), (0.2, 0.4), (1.2, 0.12))],
   "This I Love, the top of the solo (3:36 on) from 'Nova playlist' to the end; out before the voice at 3:51"),
]

out = ["      <!-- MUSIC (generated by music.py) -->"]
for i, (cid, f, a, b, src, vol, chain, lanes, note) in enumerate(clips):
    f0, f1 = W(a), W(b)
    if cid == "m03":  # 'Run from the sunlight' (1:34.2) lands on the 'Buscar' click
        src = 94.2 - (W(22.95) - f0)
    first, last = i == 0, i == len(clips) - 1
    s = f0 - (0 if first else X)
    d = (f1 if last else f1 + X) - s
    L = lanes(f0) if lanes else []
    # the clip starts X earlier than its moment: shift lane times and the source to match
    pre = f0 - s
    L = [{"target": l["target"], "points": [dict(p, t=round(p["t"] + pre, 3)) for p in l["points"]]} for l in L]
    attrs = [f'id="{cid}"', 'class="clip"', f'src="assets/music/{f}.{"m4a" if f in M4A else "mp3"}"', f'data-start="{s:.3f}"',
             f'data-duration="{d:.3f}"', f'data-playback-start="{src - pre:.3f}"', f'data-track-index="{6 + i % 2}"', f'data-volume="{vol}"']
    attrs.append(f'data-fade-in="{0.02 if first else X + 0.05}"')
    attrs.append(f'data-fade-out="{1.8 if last else X + 0.1}"')
    q = lambda o: json.dumps(o, separators=(",", ":")).replace('"', "&quot;")
    attrs.append(f'data-fx-chain="{q({"version": 1, "nodes": chain})}"')
    if L: attrs.append(f'data-automation="{q({"version": 1, "lanes": L})}"')
    out.append(f"      <!-- {note} -->")
    out.append(f'      <audio {" ".join(attrs)}></audio>')
    print(f"{cid} {f:12s} film {s:7.2f}-{s + d:7.2f} ({d:5.2f} s)  source {src - pre:7.2f}-{src - pre + d:7.2f}")
out.append("      <!-- /MUSIC -->")

p = "proj/index.html"
s = open(p).read()
s = re.sub(r"      <!-- MUSIC.*?<!-- /MUSIC -->", lambda m: "\n".join(out), s, flags=re.S)
open(p, "w").write(s)
print(f"{len(clips)} clips, film {FILM:.2f} s")
