# Writes the music clips into proj/index.html between the MUSIC markers.
import json, re
LIM = {"type": "limiter", "id": "lim", "label": "Ceiling", "params": {"limit": -1}}
def lp(f=18000): return {"type": "lowpass", "id": "lp", "params": {"frequency": f}}
def hp(f=20): return {"type": "highpass", "id": "hp", "params": {"frequency": f}}
def rv(wet=0, size=0.8): return {"type": "reverb", "id": "rv", "label": "Distance", "params": {"size": size, "damping": 0.5, "wet": wet, "dry": 0.9}}
def dl(mix=0, ms=375, fb=0.45): return {"type": "delay", "id": "dl", "label": "Echo", "params": {"time": ms, "feedback": fb, "mix": mix}}
def lane(target, *pts): return {"target": target, "points": [{"t": t, "v": v} for t, v in pts]}
# tuning in: a narrow band that opens in 0.15 s, like a radio landing on a station
TUNE = [lane("fx.hp.frequency", (0, 1400), (0.15, 20)), lane("fx.lp.frequency", (0, 2600), (0.15, 18000))]
# skip to the next track: a quick speed-up chirp at the tail
def skip(d): return lane("rate", (0, 1), (d - 0.14, 1), (d, 1.9))

clips = [
  # id, file, film start, duration, source start, volume, fade in/out, chain, lanes, comment
  ("m01", "dracula", 0, 19.45, 90.24, 0.36, 0.4, 0, [lp(), rv(0.5), dl(), LIM], [
     lane("volume", (0, 0.8), (3.9, 0.8), (4.05, 1)),
     lane("fx.lp.frequency", (0, 500), (3.9, 500), (4.05, 18000), (12.75, 18000), (13.2, 700), (13.85, 700), (14.3, 18000), (18.7, 18000), (19.45, 1200)),
     lane("fx.rv.wet", (0, 0.5), (3.9, 0.5), (4.1, 0.12), (14.65, 0.12), (15.2, 0.45), (16.4, 0.45), (16.9, 0.12)),
     lane("fx.dl.mix", (0, 0), (12.75, 0), (12.85, 0.45), (13.9, 0.45), (14.3, 0)),
   ], "Dracula: muffled and far under the question, opens as the logo lands (4 s); echo and a closing filter on the login/cadastro swap; reverb grows on the punch-in; the filter closes on 'Criar sua conta'"),
  ("m02", "dracula", 19.9, 4.55, 97.0, 0.42, 0.25, 0.08,
   [hp(300), lp(5000), {"type": "peaking", "id": "pk", "params": {"frequency": 1500, "gain": 3, "q": 1}}, LIM],
   [], "Dracula on a phone speaker while 'Dracula' is typed in the search"),
  ("m03", "seeyouagain", 24.4, 1.45, 51.0, 1.4, 0.03, 0.08, [lp(), LIM],
   [lane("fx.lp.frequency", (0, 18000), (0.9, 18000), (1.45, 900))], "See You Again on the Flower Boy card; the filter closes as the camera runs to the side"),
  ("m04", "flower", 25.77, 2.4, 59.95, 0.5, 0.02, 0.3, [lp(), rv(0), LIM],
   [lane("volume", (0, 1), (0.65, 1), (1.4, 0.6)), lane("fx.lp.frequency", (0, 18000), (0.65, 18000), (1.3, 1400)), lane("fx.rv.wet", (0, 0), (0.65, 0), (1.3, 0.5))],
   "Flower in a Hurricane drops on the frame the camera lands on The Slow Rush; goes distant toward the carousel"),
  ("m05", "505", 28.0, 2.75, 148.0, 0.62, 0.1, 0.15, [LIM], [],
   "505 on the carousel click"),
  ("m06", "texas", 30.6, 1.4, 41.95, 0.77, 0.02, 0.06, [lp(800), LIM], [lane("fx.lp.frequency", (0, 800), (0.4, 18000))],
   "Choosin' Texas: hover preview opens up"),
  ("m07", "taok", 32.4, 1.05, 40.0, 0.65, 0.02, 0.05, [hp(), lp(), LIM], TUNE, "Tá OK, instrumental beat only (card Alegre)"),
  ("m08", "creep", 33.4, 1.95, 59.7, 0.65, 0.02, 0.06, [hp(), lp(), LIM], TUNE, "Creep, 'But I'm a creep' (card Triste)"),
  ("m09", "ipanema", 35.3, 0.95, 91.0, 1.2, 0.02, 0.05, [hp(), lp(), LIM], TUNE, "Garota de Ipanema, instrumental (card Cansado)"),
  ("m10", "sicko", 36.2, 1.25, 60.95, 0.77, 0.02, 0.12, [hp(), lp(), LIM], TUNE,
   "SICKO MODE beat switch, no vocals (card Fit)"),
  ("m11", "tliktb", 37.25, 8.2, 9.65, 0.47, 0.05, 0.4, [lp(700), {"type": "lowshelf", "id": "ls", "params": {"frequency": 100, "gain": 0}}, rv(0), dl(0, 333, 0.5), LIM], [
     lane("fx.lp.frequency", (0, 700), (0.35, 18000), (5.95, 18000), (6.5, 1600)),
     lane("fx.ls.gain", (0, 0), (2.4, 0), (2.45, 7), (3.0, 0)),
     lane("fx.rv.wet", (0, 0), (5.95, 0), (6.5, 0.4)),
     lane("fx.dl.mix", (0, 0), (7.0, 0), (7.1, 0.55)),
   ], "The Less I Know the Better, bass intro only: filter sweep in, bass kick on 'Seguir', distant on the way back up, echo on 'Playlists'"),
  ("m12", "doiwanna", 45.2, 2.8, 0.75, 1.26, 0.05, 0.08, [lp(1200), rv(0.4), LIM],
   [lane("fx.lp.frequency", (0, 1200), (0.5, 1200), (1.0, 18000)), lane("fx.rv.wet", (0, 0.4), (1.0, 0.1))], "Do I Wanna Know? riff: distant to clean as the page lands"),
  ("m13", "seeyouagain", 47.9, 1.3, 63.0, 1.48, 0.02, 0.05, [hp(), lp(), LIM], TUNE, "See You Again on 'Privadas' (station switch)"),
  ("m14", "doiwanna", 49.15, 1.3, 72.1, 1.19, 0.02, 0.05, [hp(), lp(), LIM], TUNE, "Do I Wanna Know? chorus on 'Públicas' (station switch)"),
  ("m15", "cometogether", 50.4, 2.9, 69.7, 0.79, 0.02, 0.3, [hp(), lp(), LIM], TUNE, "Come Together on 'Todas' (Clássicos)"),
  ("m16", "thisilove", 53.0, 7.0, 152.85, 0.65, 0.02, 1.6, [rv(0.1, 0.85), LIM], [
     lane("volume", (0, 1), (5.0, 1), (7.0, 0.85)),
     lane("fx.rv.wet", (0, 0.1), (0.15, 0.1), (0.3, 0.45), (1.2, 0.15)),
   ], "This I Love: the solo's first note hits on 'Nova playlist'; fades out by 60 s"),
]

# seconds of overlap with the previous clip (pre) and the next one (post), per clip
XF = {
  "m01": (0, 0.2), "m02": (0.5, 0.3), "m03": (0.15, 0.35), "m04": (0, 0.4), "m05": (0.1, 0.35),
  "m06": (0.15, 0.25), "m07": (0.15, 0.2), "m08": (0.15, 0.2), "m09": (0.15, 0.2), "m10": (0.15, 0.35),
  "m11": (0.2, 0.55), "m12": (0.3, 0.2), "m13": (0.15, 0.2), "m14": (0.15, 0.2), "m15": (0.15, 0.4), "m16": (0.3, 0),
}
F = 1.5  # the film runs 1.5x longer than the times above (see MH.F in mh.js)
M4A = {"ipanema", "doiwanna", "sicko", "tliktb", "thisilove", "cometogether"}  # audio copied from the MP4s as is, no re-encode
VMAX = max(c[5] for c in clips)
def stretch(c):
    cid, f, s, d, src, vol, fi, fo, chain, lanes, note = c
    lanes = [{"target": l["target"], "points": [dict(p, t=round(p["t"] * F, 3)) for p in l["points"]]} for l in lanes]
    # gains are scaled so none goes past 1: nothing is pushed into the limiter
    return (cid, f, round(s * F, 3), round(d * F, 3), src, round(vol / VMAX, 3), fi, fo, chain, lanes, note)
clips = [stretch(c) for c in clips]
XF = {k: (round(a * F, 3), round(b * F, 3)) for k, (a, b) in XF.items()}

def crossfade(c):
    cid, f, s, d, src, vol, fi, fo, chain, lanes, note = c
    pre, post = XF[cid]
    rate0 = next((l["points"][0]["v"] for l in lanes if l["target"] == "rate"), 1)
    lanes = [{"target": l["target"], "points": [dict(p, t=round(p["t"] + pre, 3)) for p in l["points"]]} for l in lanes]
    # the speed at the old tail carries on through the extension
    return (cid, f, round(s - pre, 3), round(d + pre + post, 3), round(src - pre * rate0, 3), vol,
            round(max(fi, pre + 0.05) if pre else fi, 3), round(max(fo, post + 0.1) if post else fo, 3), chain, lanes, note)
clips = [crossfade(c) for c in clips]

out = ["      <!-- MUSIC (generated by music.py) -->"]
for i, (cid, f, s, d, src, vol, fi, fo, chain, lanes, note) in enumerate(clips):
    q = lambda o: json.dumps(o, separators=(",", ":")).replace('"', "&quot;")
    attrs = [f'id="{cid}"', 'class="clip"', f'src="assets/music/{f}.{"m4a" if f in M4A else "mp3"}"', f'data-start="{s}"', f'data-duration="{d}"',
             f'data-playback-start="{src}"', f'data-track-index="{6 + i % 2}"', f'data-volume="{vol}"']
    if fi: attrs.append(f'data-fade-in="{fi}"')
    if fo: attrs.append(f'data-fade-out="{fo}"')
    attrs.append(f'data-fx-chain="{q({"version": 1, "nodes": chain})}"')
    if lanes: attrs.append(f'data-automation="{q({"version": 1, "lanes": lanes})}"')
    out.append(f"      <!-- {note} -->")
    out.append(f'      <audio {" ".join(attrs)}></audio>')
out.append("      <!-- /MUSIC -->")
block = "\n".join(out)

p = "proj/index.html"
s = open(p).read()
if "<!-- MUSIC" in s:
    s = re.sub(r"      <!-- MUSIC.*?<!-- /MUSIC -->", lambda m: block, s, flags=re.S)
else:
    s = re.sub(r"      <!-- music \(waiting for the files\).*?-->", lambda m: block, s, flags=re.S)
open(p, "w").write(s)
print(len(clips), "clips")
