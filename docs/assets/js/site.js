/*
 * KeeAnywhere website: small enhancements, no third-party code.
 * Everything works without JavaScript - the scripts only add comfort:
 * - theme toggle (automatic -> light -> dark), stored only in this browser (localStorage)
 * - tabs for sections marked with data-tabs (e.g. the installation methods), linked with the URL hash
 * - "Copy" buttons for code blocks
 * - "Show preview" for sections of an unreleased version (.coming-soon), which are blurred otherwise
 */
(function () {
  'use strict';

  /* ---------- Theme toggle ---------- */
  function initThemeToggle() {
    var button = document.getElementById('theme-toggle');
    if (!button) return;
    var root = document.documentElement;
    var modes = ['auto', 'light', 'dark'];
    var labels = { auto: 'Theme: automatic (system setting)', light: 'Theme: light', dark: 'Theme: dark' };

    function current() {
      return root.getAttribute('data-theme') || 'auto';
    }

    function apply(mode) {
      if (mode === 'auto') root.removeAttribute('data-theme');
      else root.setAttribute('data-theme', mode);
      try {
        if (mode === 'auto') localStorage.removeItem('theme');
        else localStorage.setItem('theme', mode);
      } catch (e) { }
      button.setAttribute('data-mode', mode);
      button.setAttribute('aria-label', labels[mode] + ' - click to change');
      button.title = labels[mode] + ' - click to change';
    }

    apply(current());
    button.hidden = false;
    button.addEventListener('click', function () {
      apply(modes[(modes.indexOf(current()) + 1) % modes.length]);
    });
  }

  /* ---------- Tabs ----------
   * <div data-tabs> contains panels <section class="tab-panel" id="..." data-tab-title="...">.
   * Without JavaScript all panels are shown one below the other (with their own headings).
   * The URL hash selects a panel - also for anchors inside a panel (e.g. /install#linux).
   */
  function initTabs() {
    var groups = document.querySelectorAll('[data-tabs]');
    Array.prototype.forEach.call(groups, function (group, groupIndex) {
      var panels = Array.prototype.slice.call(group.querySelectorAll(':scope > .tab-panel'));
      if (panels.length < 2) return;

      var bar = document.createElement('div');
      bar.className = 'tab-bar';
      bar.setAttribute('role', 'tablist');
      bar.setAttribute('aria-label', group.getAttribute('data-tabs-label') || 'Options');

      var buttons = panels.map(function (panel, i) {
        var button = document.createElement('button');
        button.type = 'button';
        button.className = 'tab-btn';
        button.id = 'tab-' + groupIndex + '-' + panel.id;
        button.setAttribute('role', 'tab');
        button.setAttribute('aria-controls', panel.id);
        button.textContent = panel.getAttribute('data-tab-title');
        var badge = panel.getAttribute('data-tab-badge');
        if (badge) {
          var span = document.createElement('span');
          span.className = 'tab-badge';
          span.textContent = badge;
          button.appendChild(span);
        }
        panel.setAttribute('role', 'tabpanel');
        panel.setAttribute('aria-labelledby', button.id);
        panel.setAttribute('tabindex', '0');
        button.addEventListener('click', function () {
          select(i, true);
        });
        button.addEventListener('keydown', function (e) {
          var next = null;
          if (e.key === 'ArrowRight') next = (i + 1) % panels.length;
          else if (e.key === 'ArrowLeft') next = (i - 1 + panels.length) % panels.length;
          else if (e.key === 'Home') next = 0;
          else if (e.key === 'End') next = panels.length - 1;
          if (next !== null) {
            e.preventDefault();
            select(next, true);
            buttons[next].focus();
          }
        });
        bar.appendChild(button);
        return button;
      });

      group.insertBefore(bar, group.firstChild);
      group.classList.add('tabs-ready');

      function select(index, updateHash) {
        panels.forEach(function (panel, i) {
          var active = i === index;
          panel.hidden = !active;
          buttons[i].setAttribute('aria-selected', active ? 'true' : 'false');
          buttons[i].tabIndex = active ? 0 : -1;
        });
        if (updateHash && history.replaceState) {
          history.replaceState(null, '', '#' + panels[index].id);
        }
      }

      function fromHash() {
        var id = decodeURIComponent(location.hash.replace(/^#/, ''));
        if (!id) return -1;
        var target = document.getElementById(id);
        if (!target) return -1;
        for (var i = 0; i < panels.length; i++) {
          if (panels[i] === target || panels[i].contains(target)) return i;
        }
        return -1;
      }

      var initial = fromHash();
      var preset = initial >= 0 ? initial : detectPlatform(panels);
      select(preset >= 0 ? preset : 0, false);
      if (initial >= 0) {
        var target = document.getElementById(decodeURIComponent(location.hash.replace(/^#/, '')));
        if (target && target !== panels[initial]) target.scrollIntoView();
        else group.scrollIntoView();
      }

      window.addEventListener('hashchange', function () {
        var i = fromHash();
        if (i >= 0) select(i, false);
      });

      // links on the page to a panel (e.g. "see Linux") switch the tab
      Array.prototype.forEach.call(document.querySelectorAll('a[href^="#"]'), function (link) {
        link.addEventListener('click', function () {
          setTimeout(function () {
            var i = fromHash();
            if (i >= 0) select(i, false);
          }, 0);
        });
      });
    });
  }

  /* Panels with data-platform: preselect the platform of the visitor (only a default, nothing is stored) */
  function detectPlatform(panels) {
    var ua = navigator.userAgent || '';
    var platform = /Linux|X11/.test(ua) && !/Android/.test(ua) ? 'linux' : (/Windows/.test(ua) ? 'windows' : '');
    for (var i = 0; i < panels.length; i++) {
      if (platform && panels[i].getAttribute('data-platform') === platform) return i;
    }
    return -1;
  }

  /* ---------- Copy buttons for code blocks ---------- */
  function initCopyButtons() {
    if (!navigator.clipboard) return;
    var blocks = document.querySelectorAll('.main-content pre');
    Array.prototype.forEach.call(blocks, function (pre) {
      // Rouge: <div class="highlight"><pre class="highlight"><code> - the button goes into the div
      var wrapper = pre.parentElement && pre.parentElement.matches('div.highlight') ? pre.parentElement : pre;
      if (wrapper.querySelector('.copy-btn')) return;
      var button = document.createElement('button');
      button.type = 'button';
      button.className = 'copy-btn';
      button.textContent = 'Copy';
      button.setAttribute('aria-label', 'Copy to clipboard');
      button.addEventListener('click', function () {
        var text = (pre.querySelector('code') || pre).innerText.replace(/\n$/, '');
        navigator.clipboard.writeText(text).then(function () {
          button.textContent = 'Copied';
          setTimeout(function () { button.textContent = 'Copy'; }, 1500);
        });
      });
      wrapper.classList.add('has-copy');
      wrapper.appendChild(button);
    });
  }

  /* ---------- Coming soon: "Show preview" removes the blur, the label stays as a note above ---------- */
  function initComingSoon() {
    var sections = document.querySelectorAll('.coming-soon');
    Array.prototype.forEach.call(sections, function (section) {
      var label = section.querySelector('.coming-soon-label');
      var content = section.querySelector('.coming-soon-content');
      if (!label || !content) return;
      var button = document.createElement('button');
      button.type = 'button';
      button.className = 'btn btn-secondary coming-soon-reveal';
      button.textContent = 'Show preview';
      button.addEventListener('click', function () {
        content.removeAttribute('inert');
        section.classList.add('is-revealed');
        button.remove();
        // keyboard users continue in the content (the button is gone)
        content.setAttribute('tabindex', '-1');
        content.focus({ preventScroll: true });
      });
      label.appendChild(button);
    });
  }

  /* ---------- Example URL in the hero: shows other providers (the only automatic motion on the site) ---------- */
  function initUrlCycle() {
    var el = document.querySelector('[data-url-cycle]');
    if (!el || (window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches)) return;
    var urls = [el.textContent].concat(el.getAttribute('data-url-cycle').split('|'));
    var i = 0;
    setInterval(function () {
      if (document.hidden) return;
      el.classList.add('is-changing');
      setTimeout(function () {
        i = (i + 1) % urls.length;
        el.textContent = urls[i];
        el.classList.remove('is-changing');
      }, 350);
    }, 2800);
  }

  /* ---------- Dropdowns (details.version-picker): close on a click outside or Escape ---------- */
  function initDropdowns() {
    var pickers = document.querySelectorAll('details.version-picker');
    if (!pickers.length) return;
    document.addEventListener('click', function (e) {
      Array.prototype.forEach.call(pickers, function (d) {
        if (d.open && !d.contains(e.target)) d.open = false;
      });
    });
    document.addEventListener('keydown', function (e) {
      if (e.key !== 'Escape') return;
      Array.prototype.forEach.call(pickers, function (d) {
        if (d.open) {
          d.open = false;
          d.querySelector('summary').focus();
        }
      });
    });
  }

  initThemeToggle();
  initUrlCycle();
  initDropdowns();
  initTabs();
  initCopyButtons();
  initComingSoon();
})();
