# Writes the film-time start and duration of every scene into proj/index.html.
import re
from warp import WARP, W, FILM
p = "proj/index.html"
s = open(p).read()
def fix(m):
    tag, cid = m.group(0), m.group(1)
    if cid in WARP["scenes"]:
        a, d = WARP["scenes"][cid]; st, du = W(a), W(a + d) - W(a)
    else:
        st, du = 0, FILM
    tag = re.sub(r'data-start="[\d.]+"', f'data-start="{st:.3f}"', tag)
    return re.sub(r'data-duration="[\d.]+"', f'data-duration="{du:.3f}"', tag)
s = re.sub(r'<div id="(\w+)" data-composition-id[^>]*>', fix, s)
open(p, "w").write(s)
print(f"film {FILM:.2f} s")
