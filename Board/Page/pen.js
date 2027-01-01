// Draws on a canvas what Board/Pen.cs wrote (PenText.cs): the same picture as the game's own.
'use strict';
function BoardPen(assets) {
  // assets: image(name), map(dark), pattern(name) -> {side, strength}, fonts: 'b0', 'b1'...
  const tinted = new Map(), tiles = new Map();
  const rgba = c => {
    if (!c) return [0, 0, 0, 0];
    const n = parseInt(c, 16);
    return c.length === 8 ? [n >>> 24, n >>> 16 & 255, n >>> 8 & 255, n & 255] : [n >> 16, n >> 8 & 255, n & 255, 255];
  };
  const css = (c, a = 1) => { const [r, g, b, o] = rgba(c); return `rgba(${r},${g},${b},${o / 255 * a})`; };

  function paint(g, p, x, y, w, h) {
    if (!p) return null;
    if (typeof p === 'string') return css(p);
    const to = p[2] === 0 ? [x, y, x, y + h] : p[2] === 1 ? [x, y, x + w, y] : [x, y, x + w, y + h], fill = g.createLinearGradient(...to);
    fill.addColorStop(0, css(p[0])); fill.addColorStop(1, css(p[1]));
    return fill;
  }
  function round(g, x, y, w, h, r) {
    g.beginPath();
    if (r > 0.3) g.roundRect(x, y, Math.max(0, w), Math.max(0, h), r); else g.rect(x, y, w, h);
  }
  // A picture as the tint wants it: 1 gray, 2 dark, 3 one color, 4 a ghost.
  function picture(name, tint, ink) {
    const image = assets.image(name);
    if (!image || !image.width) return null;
    if (tint === 0) return image;
    const key = name + '|' + tint + '|' + (tint === 3 ? ink : '');
    if (tinted.has(key)) return tinted.get(key);
    const to = document.createElement('canvas'); to.width = image.width; to.height = image.height;
    const g = to.getContext('2d', { willReadFrequently: true }); g.drawImage(image, 0, 0);
    const data = g.getImageData(0, 0, to.width, to.height), d = data.data, [r, v, b, a] = rgba(ink);
    for (let i = 0; i < d.length; i += 4) {
      const l = d[i] * 0.3 + d[i + 1] * 0.59 + d[i + 2] * 0.11;
      if (tint === 1) { d[i] = d[i + 1] = d[i + 2] = l * 0.62; }
      else if (tint === 2) for (let k = 0; k < 3; k++) d[i + k] = (l * 0.7 + d[i + k] * 0.3) * 0.36;
      else if (tint === 3) { d[i] = r; d[i + 1] = v; d[i + 2] = b; d[i + 3] = d[i + 3] * a / 255; }
      else { d[i] = d[i + 1] = d[i + 2] = l * 0.8; d[i + 3] *= 0.38; }
    }
    g.putImageData(data, 0, 0); tinted.set(key, to);
    return to;
  }
  function tile(name, ink) {
    const key = name + '|' + ink;
    if (tiles.has(key)) return tiles.get(key);
    const { side, strength } = assets.pattern(name), to = document.createElement('canvas'); to.width = to.height = side;
    const g = to.getContext('2d'), data = g.createImageData(side, side), [r, v, b, a] = rgba(ink);
    for (let i = 0; i < side * side; i++) { data.data[i * 4] = r; data.data[i * 4 + 1] = v; data.data[i * 4 + 2] = b; data.data[i * 4 + 3] = strength[i] * a / 255; }
    g.putImageData(data, 0, 0); tiles.set(key, to);
    return to;
  }

  // holes(g, x, y, w, h, what, radius) and game(g, x, y, w, h): what the page puts there; none: left empty.
  return function draw(g, strokes, scale, { holes, game } = {}) {
    for (const s of strokes) {
      switch (s[0]) {
        case 0: {
          const [, x, y, w, h, r, fill, line, width, shade, blur, drop] = s;
          const f = paint(g, fill, x, y, w, h);
          if (f) {
            if (shade) { g.save(); g.shadowColor = css(shade); g.shadowBlur = blur * scale; g.shadowOffsetY = drop * scale; }
            round(g, x, y, w, h, r); g.fillStyle = f; g.fill();
            if (shade) g.restore();
          }
          if (line && width > 0) { round(g, x + width / 2, y + width / 2, w - width, h - width, Math.max(0, r - width / 2)); g.strokeStyle = css(line); g.lineWidth = width; g.lineJoin = 'miter'; g.stroke(); }
          break;
        }
        case 1: {
          const [, fill, line, width, p] = s;
          let l = 1e9, t = 1e9, e = -1e9, b = -1e9;
          g.beginPath();
          for (let i = 0; i < p.length; i += 2) { l = Math.min(l, p[i]); e = Math.max(e, p[i]); t = Math.min(t, p[i + 1]); b = Math.max(b, p[i + 1]); i ? g.lineTo(p[i], p[i + 1]) : g.moveTo(p[i], p[i + 1]); }
          g.closePath();
          const f = paint(g, fill, l, t, e - l, b - t);
          if (f) { g.fillStyle = f; g.fill(); }
          if (line && width > 0) { g.strokeStyle = css(line); g.lineWidth = width; g.lineJoin = 'round'; g.stroke(); }
          break;
        }
        case 2: {
          const [, x, y, r, width, ink, from, sweep] = s, a = (from - 0.25) * Math.PI * 2;
          g.beginPath(); g.arc(x, y, r, a, a + sweep * Math.PI * 2); g.strokeStyle = css(ink); g.lineWidth = width; g.lineCap = 'butt'; g.stroke();
          break;
        }
        case 3: {
          const [, p, width, ink, dashed] = s;
          g.beginPath(); g.moveTo(p[0], p[1]); g.lineTo(p[2], p[3]); g.strokeStyle = css(ink); g.lineWidth = width; g.lineCap = dashed ? 'butt' : 'round';
          if (dashed) g.setLineDash([width * 4, width * 3]);
          g.stroke(); g.setLineDash([]);
          break;
        }
        case 4: {
          const [, name, x, y, w, h, tint, ink, alpha] = s, image = picture(name, tint, ink);
          if (!image) break;
          g.imageSmoothingEnabled = false; g.globalAlpha = alpha; g.drawImage(image, x, y, w, h); g.globalAlpha = 1;
          break;
        }
        case 5: {
          const [, text, x, y, size, font, fill, spacing, edge, width, shade, blur, drop, alpha] = s;
          g.save();
          g.font = `${size}px b${font}`; g.fontKerning = 'none'; g.letterSpacing = spacing + 'px'; g.textBaseline = 'alphabetic'; g.globalAlpha = alpha;
          if (shade) { g.shadowColor = css(shade); g.shadowBlur = blur * scale; g.shadowOffsetY = drop * scale; }
          if (edge && width > 0) { g.strokeStyle = css(edge); g.lineWidth = width * 2; g.lineJoin = 'round'; g.strokeText(text, x, y); g.shadowColor = 'transparent'; }
          g.fillStyle = paint(g, fill, x, y - size * 0.75, 1, size * 0.8) || 'transparent'; g.fillText(text, x, y);
          g.restore();
          break;
        }
        case 6: {
          const [, name, x, y, w, h, ink, size] = s;
          if (!ink) break;
          const fill = g.createPattern(tile(name, ink), 'repeat');
          fill.setTransform(new DOMMatrix().translate(x, y).scale(size)); g.imageSmoothingEnabled = size !== 1; g.fillStyle = fill; g.fillRect(x, y, w, h);
          break;
        }
        case 7: {
          const [, x, y, w, h, ink] = s;
          if (!ink || w <= 0 || h <= 0) break;
          g.save(); g.translate(x + w / 2, y + h / 2); g.scale(w / 2, h / 2);
          const fill = g.createRadialGradient(0, 0, 0, 0, 0, 1);
          for (let k = 0; k <= 8; k++) fill.addColorStop(k / 8, css(ink, (1 - k / 8) ** 2));
          g.fillStyle = fill; g.fillRect(-1, -1, 2, 2); g.restore();
          break;
        }
        case 8: g.save(); round(g, s[1], s[2], s[3], s[4], s[5]); g.clip(); break;
        case 9: case 11: g.restore(); break;
        case 10: g.save(); g.translate(s[1], s[2]); g.rotate(s[3] * Math.PI / 180); g.translate(-s[1], -s[2]); break;
        case 12: {
          const [, x, y, w, h, what, r] = s;
          g.save(); g.globalCompositeOperation = 'destination-out'; round(g, x, y, w, h, r); g.fillStyle = '#000'; g.fill(); g.restore();
          if (holes) { g.save(); round(g, x, y, w, h, r); g.clip(); holes(g, x, y, w, h, what, r); g.restore(); }
          break;
        }
        case 13: {
          const [, x, y, w, h] = s;
          g.clearRect(x, y, w, h);
          if (game) { g.save(); round(g, x, y, w, h, 0); g.clip(); game(g, x, y, w, h); g.restore(); }
          break;
        }
        case 14: { const [, x, y, w, h, which] = s, map = assets.map(which === 'dark'); if (map) { g.imageSmoothingEnabled = true; g.drawImage(map, x, y, w, h); } break; }
      }
    }
  };
}
