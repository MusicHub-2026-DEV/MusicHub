#!/usr/bin/env bash
# Copies the four screens used in the video out of their branches into pitch/site:
# home + login from develop, artista from feature/artista-view, playlists from refactor/minhas-playlists.
set -euo pipefail
cd "$(dirname "$0")"
rm -rf site && mkdir site
git fetch origin develop feature/artista-view refactor/minhas-playlists
git archive origin/develop Assets pages | tar -x -C site
git archive origin/feature/artista-view pages/artistaView | tar -x -C site
git archive origin/refactor/minhas-playlists pages/playlists Assets/css/components.css | tar -x -C site
