/* AI-WAF guide: theme toggle, term popovers, checklist state, copy buttons.
   Everything works without localStorage (private window, file:// with blocked storage). */
(function () {
  'use strict';
  var PREFIX = 'aiwaf-guide:';
  function load(k) { try { return window.localStorage.getItem(PREFIX + k); } catch (e) { return null; } }
  function save(k, v) { try { if (v === null) window.localStorage.removeItem(PREFIX + k); else window.localStorage.setItem(PREFIX + k, v); } catch (e) { /* ignore */ } }

  // Theme: applied before first paint (script is loaded in <head> without defer).
  var root = document.documentElement;
  var theme = load('theme');
  if (theme === 'light' || theme === 'dark') root.setAttribute('data-theme', theme);

  function currentTheme() {
    var t = root.getAttribute('data-theme');
    if (t) return t;
    return window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light';
  }

  document.addEventListener('DOMContentLoaded', function () {
    // ----- theme button -----
    var btn = document.querySelector('.theme-btn');
    function label() { if (btn) btn.textContent = currentTheme() === 'dark' ? 'світла тема' : 'темна тема'; }
    if (btn) {
      label();
      btn.addEventListener('click', function () {
        var next = currentTheme() === 'dark' ? 'light' : 'dark';
        root.setAttribute('data-theme', next);
        save('theme', next);
        label();
      });
    }

    // ----- checkboxes with saved state -----
    var page = document.body.getAttribute('data-page') || 'page';
    var boxes = document.querySelectorAll('input[type="checkbox"][data-key]');
    function mark(box) {
      var li = box.closest('li, .step');
      if (li) li.classList.toggle('done', box.checked);
    }
    function updateProgress() {
      document.querySelectorAll('[data-progress]').forEach(function (p) {
        var list = document.getElementById(p.getAttribute('data-progress'));
        if (!list) return;
        var all = list.querySelectorAll('input[type="checkbox"]');
        var on = list.querySelectorAll('input[type="checkbox"]:checked');
        p.textContent = 'Виконано: ' + on.length + ' з ' + all.length;
      });
    }
    boxes.forEach(function (box) {
      var key = page + ':' + box.getAttribute('data-key');
      if (load(key) === '1') box.checked = true;
      mark(box);
      box.addEventListener('change', function () {
        save(key, box.checked ? '1' : null);
        mark(box);
        updateProgress();
      });
    });
    updateProgress();

    // ----- term popovers -----
    var pop = document.createElement('div');
    pop.className = 'term-pop';
    pop.id = 'term-pop';
    pop.setAttribute('role', 'tooltip');
    pop.hidden = true;
    document.body.appendChild(pop);
    var active = null;

    function show(el) {
      active = el;
      pop.innerHTML = '';
      var b = document.createElement('b');
      b.textContent = el.getAttribute('data-name') || el.textContent;
      var s = document.createElement('span');
      s.textContent = el.getAttribute('data-def') || '';
      pop.appendChild(b); pop.appendChild(s);
      pop.hidden = false;
      el.setAttribute('aria-describedby', 'term-pop');
      var r = el.getBoundingClientRect();
      var pw = pop.offsetWidth, ph = pop.offsetHeight;
      var x = Math.min(Math.max(12, r.left), window.innerWidth - pw - 12);
      var y = r.bottom + 8;
      if (y + ph > window.innerHeight - 8) y = Math.max(8, r.top - ph - 8);
      pop.style.left = x + 'px';
      pop.style.top = y + 'px';
    }
    function hide() {
      if (active) active.removeAttribute('aria-describedby');
      active = null;
      pop.hidden = true;
    }
    document.querySelectorAll('.term').forEach(function (el) {
      el.addEventListener('mouseenter', function () { show(el); });
      el.addEventListener('mouseleave', function () { if (document.activeElement !== el) hide(); });
      el.addEventListener('focus', function () { show(el); });
      el.addEventListener('blur', hide);
      el.addEventListener('click', function (e) { e.stopPropagation(); if (active === el && !pop.hidden) hide(); else show(el); });
    });
    document.addEventListener('click', hide);
    document.addEventListener('keydown', function (e) { if (e.key === 'Escape') hide(); });
    window.addEventListener('scroll', hide, { passive: true });

    // ----- copy buttons on code blocks -----
    document.querySelectorAll('pre > code').forEach(function (code) {
      var b = document.createElement('button');
      b.type = 'button';
      b.className = 'copy';
      b.textContent = 'копіювати';
      b.addEventListener('click', function () {
        var text = code.textContent;
        function ok() { b.textContent = 'скопійовано'; setTimeout(function () { b.textContent = 'копіювати'; }, 1500); }
        if (navigator.clipboard && navigator.clipboard.writeText) {
          navigator.clipboard.writeText(text).then(ok, function () { b.textContent = 'виділи вручну'; });
        } else {
          b.textContent = 'виділи вручну';
        }
      });
      code.parentNode.appendChild(b);
    });
  });
})();
