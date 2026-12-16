// DK Portfolio — progressive enhancement only. The site works without this file;
// it adds scroll-reveal, parallax, header behaviour, the mobile menu and count-up numbers.
(() => {
  clearTimeout(window.__dkFail);

  const root = document.documentElement;
  const reduce = matchMedia('(prefers-reduced-motion: reduce)').matches;
  const clamp = (v, a, b) => Math.min(b, Math.max(a, v));

  /* ── Reveal on scroll ─────────────────────────────────────── */
  const revealIO = new IntersectionObserver((entries) => {
    for (const e of entries) {
      if (!e.isIntersecting) continue;
      e.target.setAttribute('data-in', '');
      revealIO.unobserve(e.target);
      if (e.target.hasAttribute('data-count')) countUp(e.target);
    }
  }, { rootMargin: '0px 0px -8% 0px', threshold: 0.06 });

  const parallax = new Set();

  const SEL = '[data-reveal]:not([data-in]):not([data-seen]), [data-reveal-words]:not([data-in]):not([data-seen]), [data-count]:not([data-seen])';

  function scan(scope) {
    const found = [...scope.querySelectorAll(SEL)];
    if (scope.matches && scope.matches(SEL)) found.push(scope);
    found.forEach((el) => { el.setAttribute('data-seen', ''); revealIO.observe(el); });
    const px = [...scope.querySelectorAll('[data-parallax]')];
    if (scope.matches && scope.matches('[data-parallax]')) px.push(scope);
    px.forEach((el) => parallax.add(el));
    queueFrame();
  }

  /* ── Count-up numbers (admin dashboard) ───────────────────── */
  function countUp(el) {
    const target = parseInt(el.getAttribute('data-count'), 10);
    const node = el.firstChild;                 // mutate the text node Blazor owns, don't replace it
    if (!node || isNaN(target) || reduce || target === 0) return;
    const start = performance.now(), dur = 900;
    const tick = (t) => {
      const p = clamp((t - start) / dur, 0, 1);
      node.nodeValue = String(Math.round(target * (1 - Math.pow(1 - p, 3))));
      if (p < 1) requestAnimationFrame(tick); else node.nodeValue = String(target);
    };
    node.nodeValue = '0';
    requestAnimationFrame(tick);
  }

  /* ── Scroll-driven bits: header, progress bar, parallax ───── */
  const header = () => document.getElementById('site-header');
  let lastY = scrollY, ticking = false;

  function queueFrame() {
    if (ticking) return;
    ticking = true;
    requestAnimationFrame(frame);
  }

  function frame() {
    ticking = false;
    const y = scrollY;
    const h = header();

    if (h) {
      h.toggleAttribute('data-scrolled', y > 8);
      const menuOpen = h.hasAttribute('data-open');
      const goingDown = y > lastY + 4, goingUp = y < lastY - 4;
      if (menuOpen || y < 120 || goingUp) h.removeAttribute('data-hidden');
      else if (goingDown) h.setAttribute('data-hidden', '');
      const max = document.documentElement.scrollHeight - innerHeight;
      root.style.setProperty('--progress', max > 0 ? (y / max).toFixed(4) : '0');
    }
    if (Math.abs(y - lastY) > 4) lastY = y;

    if (!reduce) driftTargets();
  }

  /* ── Drift: layers slide against the scroll and ease toward their target ── */
  const drift = new Map();   // el -> { x, y, tx, ty }
  let drifting = false;

  function driftTargets() {
    for (const el of parallax) {
      if (!el.isConnected) { parallax.delete(el); drift.delete(el); continue; }
      const box = el.parentElement.getBoundingClientRect();
      if (box.bottom < -300 || box.top > innerHeight + 300) continue;
      // p runs about -0.5 → 0.5 while the parent travels through the viewport
      const p = (innerHeight / 2 - (box.top + box.height / 2)) / (innerHeight + box.height);
      const v = parseFloat(el.getAttribute('data-parallax')) || 0.3;
      const h = parseFloat(el.getAttribute('data-pan')) || 0;
      const st = drift.get(el) || (drift.set(el, { x: 0, y: 0, tx: 0, ty: 0, init: false }), drift.get(el));
      st.ty = clamp(-p * 2 * v, -1, 1) * box.height * 0.12;
      st.tx = clamp(-p * 2 * h, -1, 1) * box.width * 0.14;
      if (!st.init) { st.x = st.tx; st.y = st.ty; st.init = true; }
    }
    if (!drifting) { drifting = true; requestAnimationFrame(driftStep); }
  }

  function driftStep() {
    let moving = false;
    for (const [el, st] of drift) {
      st.x += (st.tx - st.x) * 0.07;
      st.y += (st.ty - st.y) * 0.07;
      if (Math.abs(st.tx - st.x) > 0.15 || Math.abs(st.ty - st.y) > 0.15) moving = true;
      el.style.setProperty('--px', st.x.toFixed(1) + 'px');
      el.style.setProperty('--py', st.y.toFixed(1) + 'px');
    }
    drifting = moving;
    if (moving) requestAnimationFrame(driftStep);
  }

  addEventListener('scroll', queueFrame, { passive: true });
  addEventListener('resize', queueFrame, { passive: true });

  /* ── Mobile menu ──────────────────────────────────────────── */
  function setMenu(open) {
    const h = header();
    if (!h) return;
    h.toggleAttribute('data-open', open);
    root.toggleAttribute('data-menu-open', open);
    const btn = h.querySelector('[data-nav-toggle]');
    if (btn) btn.setAttribute('aria-expanded', String(open));
    if (open) h.removeAttribute('data-hidden');
  }
  document.addEventListener('click', (e) => {
    if (e.target.closest('[data-nav-toggle]')) {
      setMenu(!header()?.hasAttribute('data-open'));
    } else if (e.target.closest('.nav-mobile-menu a')) {
      setMenu(false);
    }
  });
  addEventListener('keydown', (e) => { if (e.key === 'Escape') setMenu(false); });
  addEventListener('resize', () => { if (innerWidth > 640) setMenu(false); });
  window.Blazor?.addEventListener('enhancedload', () => { setMenu(false); scan(document); });

  /* ── Watch for content Blazor renders later (navigation, circuits) ── */
  new MutationObserver((muts) => {
    for (const m of muts) for (const n of m.addedNodes) if (n.nodeType === 1) scan(n);
  }).observe(document.body, { childList: true, subtree: true });

  scan(document);
  frame();
})();
