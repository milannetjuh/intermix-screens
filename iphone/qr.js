// QR-code generator, copied from tv/slides.js (byte mode, error correction M, versions 1-10).
window.ZuilQR = (function () {
    // [ec-codewoorden per blok, [aantal blokken, datacodewoorden per blok], ...] voor niveau M
    const BLOCKS = [null, [10, [1, 16]], [16, [1, 28]], [26, [1, 44]], [18, [2, 32]], [24, [2, 43]], [16, [4, 27]],
      [18, [4, 31]], [22, [2, 38], [2, 39]], [22, [3, 36], [2, 37]], [26, [4, 43], [1, 44]]];
    const ALIGN = [null, [], [6, 18], [6, 22], [6, 26], [6, 30], [6, 34], [6, 22, 38], [6, 24, 42], [6, 26, 46], [6, 28, 50]];
    function mul(x, y) { let z = 0; for (let i = 7; i >= 0; i--) { z = (z << 1) ^ ((z >>> 7) * 0x11D); z ^= ((y >>> i) & 1) * x; } return z; }
    function divisor(deg) {
      const r = new Array(deg).fill(0); r[deg - 1] = 1; let root = 1;
      for (let i = 0; i < deg; i++) { for (let j = 0; j < deg; j++) { r[j] = mul(r[j], root); if (j + 1 < deg) r[j] ^= r[j + 1]; } root = mul(root, 2); }
      return r;
    }
    function remainder(data, div) {
      const res = div.map(() => 0);
      for (const b of data) { const f = b ^ res.shift(); res.push(0); div.forEach((c, i) => { res[i] ^= mul(c, f); }); }
      return res;
    }
    function dataCap(v) { const b = BLOCKS[v]; let n = 0; for (let k = 1; k < b.length; k++) n += b[k][0] * b[k][1]; return n; }

    function encode(text) {
      const bytes = Array.from(new TextEncoder().encode(text));
      let v = 1;
      for (; v <= 10; v++) if (4 + (v < 10 ? 8 : 16) + bytes.length * 8 <= dataCap(v) * 8) break;
      if (v > 10) return null;
      const cap = dataCap(v);
      // bits
      const bits = [];
      const put = (val, len) => { for (let i = len - 1; i >= 0; i--) bits.push((val >>> i) & 1); };
      put(4, 4); put(bytes.length, v < 10 ? 8 : 16); bytes.forEach(b => put(b, 8));
      put(0, Math.min(4, cap * 8 - bits.length));
      while (bits.length % 8) bits.push(0);
      const data = [];
      for (let i = 0; i < bits.length; i += 8) data.push(parseInt(bits.slice(i, i + 8).join(''), 2));
      for (let p = 0xEC; data.length < cap; p ^= 0xEC ^ 0x11) data.push(p);
      // blokken + foutcorrectie, dan vervlechten
      const ecLen = BLOCKS[v][0], div = divisor(ecLen), blocks = [];
      let k = 0;
      for (let g = 1; g < BLOCKS[v].length; g++) for (let n = 0; n < BLOCKS[v][g][0]; n++) {
        const d = data.slice(k, k + BLOCKS[v][g][1]); k += d.length; blocks.push({ d, e: remainder(d, div) });
      }
      const out = [];
      const maxD = Math.max(...blocks.map(b => b.d.length));
      for (let i = 0; i < maxD; i++) blocks.forEach(b => { if (i < b.d.length) out.push(b.d[i]); });
      for (let i = 0; i < ecLen; i++) blocks.forEach(b => out.push(b.e[i]));
      return { v, words: out };
    }

    function matrix(text) {
      const enc = encode(text); if (!enc) return null;
      const v = enc.v, size = v * 4 + 17;
      const m = [], fn = [];
      for (let y = 0; y < size; y++) { m.push(new Array(size).fill(false)); fn.push(new Array(size).fill(false)); }
      const set = (x, y, dark) => { m[y][x] = dark; fn[y][x] = true; };
      // timing
      for (let i = 0; i < size; i++) { set(6, i, i % 2 === 0); set(i, 6, i % 2 === 0); }
      // finders met scheiding
      [[3, 3], [size - 4, 3], [3, size - 4]].forEach(([cx, cy]) => {
        for (let dy = -4; dy <= 4; dy++) for (let dx = -4; dx <= 4; dx++) {
          const x = cx + dx, y = cy + dy; if (x < 0 || y < 0 || x >= size || y >= size) continue;
          const d = Math.max(Math.abs(dx), Math.abs(dy)); set(x, y, d !== 2 && d !== 4);
        }
      });
      // uitlijning
      const al = ALIGN[v], na = al.length;
      for (let i = 0; i < na; i++) for (let j = 0; j < na; j++) {
        if ((i === 0 && j === 0) || (i === 0 && j === na - 1) || (i === na - 1 && j === 0)) continue;
        for (let dy = -2; dy <= 2; dy++) for (let dx = -2; dx <= 2; dx++) set(al[i] + dx, al[j] + dy, Math.max(Math.abs(dx), Math.abs(dy)) !== 1);
      }
      // gereserveerd voor formaat- en versie-informatie (later ingevuld)
      const drawFormat = mask => {
        const dat = (0 << 3) | mask; let rem = dat;
        for (let i = 0; i < 10; i++) rem = (rem << 1) ^ ((rem >>> 9) * 0x537);
        const b = ((dat << 10) | rem) ^ 0x5412, bit = i => ((b >>> i) & 1) === 1;
        for (let i = 0; i <= 5; i++) set(8, i, bit(i));
        set(8, 7, bit(6)); set(8, 8, bit(7)); set(7, 8, bit(8));
        for (let i = 9; i < 15; i++) set(14 - i, 8, bit(i));
        for (let i = 0; i < 8; i++) set(size - 1 - i, 8, bit(i));
        for (let i = 8; i < 15; i++) set(8, size - 15 + i, bit(i));
        set(8, size - 8, true);
      };
      drawFormat(0);
      if (v >= 7) {
        let rem = v; for (let i = 0; i < 12; i++) rem = (rem << 1) ^ ((rem >>> 11) * 0x1F25);
        const b = (v << 12) | rem;
        for (let i = 0; i < 18; i++) { const d = ((b >>> i) & 1) === 1, a = size - 11 + i % 3, c = Math.floor(i / 3); set(a, c, d); set(c, a, d); }
      }
      // gegevens zigzaggend plaatsen
      let i = 0; const w = enc.words;
      for (let right = size - 1; right >= 1; right -= 2) {
        if (right === 6) right = 5;
        for (let vert = 0; vert < size; vert++) for (let j = 0; j < 2; j++) {
          const x = right - j, up = ((right + 1) & 2) === 0, y = up ? size - 1 - vert : vert;
          if (!fn[y][x] && i < w.length * 8) { m[y][x] = ((w[i >>> 3] >>> (7 - (i & 7))) & 1) === 1; i++; }
        }
      }
      // beste masker kiezen
      const MASK = [(x, y) => (x + y) % 2 === 0, (x, y) => y % 2 === 0, (x, y) => x % 3 === 0, (x, y) => (x + y) % 3 === 0,
        (x, y) => (Math.floor(x / 3) + Math.floor(y / 2)) % 2 === 0, (x, y) => x * y % 2 + x * y % 3 === 0,
        (x, y) => (x * y % 2 + x * y % 3) % 2 === 0, (x, y) => ((x + y) % 2 + x * y % 3) % 2 === 0];
      const apply = k => { for (let y = 0; y < size; y++) for (let x = 0; x < size; x++) if (!fn[y][x] && MASK[k](x, y)) m[y][x] = !m[y][x]; };
      const penalty = () => {
        let p = 0, dark = 0;
        const line = get => {
          let run = 1, prev = get(0);
          for (let t = 1; t < size; t++) { const c = get(t); if (c === prev) { run++; if (run === 5) p += 3; else if (run > 5) p++; } else { run = 1; prev = c; } }
          const s = []; for (let t = 0; t < size; t++) s.push(get(t) ? 1 : 0); const str = s.join('');
          p += 40 * ((str.match(/(?=10111010000)/g) || []).length + (str.match(/(?=00001011101)/g) || []).length);
        };
        for (let y = 0; y < size; y++) line(x => m[y][x]);
        for (let x = 0; x < size; x++) line(y => m[y][x]);
        for (let y = 0; y < size - 1; y++) for (let x = 0; x < size - 1; x++) { const c = m[y][x]; if (c === m[y][x + 1] && c === m[y + 1][x] && c === m[y + 1][x + 1]) p += 3; }
        for (let y = 0; y < size; y++) for (let x = 0; x < size; x++) if (m[y][x]) dark++;
        return p + Math.floor(Math.abs(dark * 20 - size * size * 10) / (size * size)) * 10;
      };
      let best = 0, bestP = Infinity;
      for (let k = 0; k < 8; k++) { apply(k); drawFormat(k); const p = penalty(); if (p < bestP) { bestP = p; best = k; } apply(k); }
      apply(best); drawFormat(best);
      return m;
    }

    function svg(text, color) {
      const m = matrix(text); if (!m) return '';
      const n = m.length, q = 4, sz = n + q * 2; let d = '';
      for (let y = 0; y < n; y++) for (let x = 0; x < n; x++) if (m[y][x]) d += 'M' + (x + q) + ' ' + (y + q) + 'h1v1h-1z';
      return '<svg viewBox="0 0 ' + sz + ' ' + sz + '" xmlns="http://www.w3.org/2000/svg" shape-rendering="crispEdges"><rect width="' + sz + '" height="' + sz + '" fill="#fff"/><path fill="' + (color || '#06272E') + '" d="' + d + '"/></svg>';
    }
    return { matrix, svg, _remainder: remainder, _divisor: divisor };
})();
