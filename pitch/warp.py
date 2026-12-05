# Film time, read from the WARP block in proj/assets/lib/mh.js (the same numbers the scenes use).
import json, re
_s = open("proj/assets/lib/mh.js").read()
WARP = json.loads(re.search(r"/\*WARP\*/(.*?)/\*/WARP\*/", _s, re.S).group(1))

def _knots():
    xs = sorted({0, *[x for r in WARP["regions"] for x in r[:2]], *[h[0] for h in WARP["holds"]]})
    rate = lambda t: next(r[2] for r in WARP["regions"] if r[0] <= t < r[1])
    holds = dict((t, d) for t, d in WARP["holds"])
    k = [(0, 0)]
    for i, x in enumerate(xs):
        if x in holds: k.append((x, k[-1][1] + holds[x]))
        if i + 1 < len(xs): k.append((xs[i + 1], k[-1][1] + (xs[i + 1] - x) * rate(x)))
    return k
KN = _knots()
FILM = KN[-1][1]

def W(t, after_hold=False):
    """script time -> film time. At a hold: its start, or its end with after_hold."""
    if after_hold:
        for (sa, fa), (sb, fb) in zip(KN, KN[1:]):
            if sa == sb == t: return fb
    for (sa, fa), (sb, fb) in zip(KN, KN[1:]):
        if t <= sb and sb > sa: return fa + (t - sa) / (sb - sa) * (fb - fa)
    return FILM
