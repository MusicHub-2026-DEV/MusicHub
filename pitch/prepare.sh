#!/usr/bin/env bash
# Rebuilds the HyperFrames project from the site's real screens.
# Run from pitch/: needs node, and the four screens checked out under ../ (see README.md).
set -euo pipefail
cd "$(dirname "$0")"
SITE="${SITE:-site}"
npm install --no-audit --no-fund
mkdir -p proj/assets/site proj/assets/lib proj/assets/fa
cp -r "$SITE/Assets/Images" proj/assets/site/
cp node_modules/gsap/dist/gsap.min.js node_modules/gsap/dist/CustomEase.min.js proj/assets/lib/
cp -r node_modules/@fortawesome/fontawesome-free/css node_modules/@fortawesome/fontawesome-free/webfonts proj/assets/fa/
node build-pages.mjs
node assemble.mjs
