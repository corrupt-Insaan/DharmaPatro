(function () {
  'use strict';
  document.addEventListener('DOMContentLoaded', function () {

    /* ---- Theme toggle ---- */
    var themeBtn = document.getElementById('dpThemeToggle');
    function getPref() {
      try { return localStorage.getItem('dp-theme'); } catch (e) { return null; }
    }
    function applyTheme(theme) {
      document.documentElement.setAttribute('data-theme', theme);
      if (themeBtn) {
        themeBtn.innerHTML = theme === 'dark'
          ? '<i class="fa-solid fa-sun"></i>'
          : '<i class="fa-solid fa-moon"></i>';
      }
      // Notify Chart.js instances to re-render with new colors
      if (window.Chart && Chart.instances) {
        Object.values(Chart.instances).forEach(function (ch) {
          if (ch && typeof ch.update === 'function') ch.update();
        });
      }
    }
    var initial = getPref() || 'light';
    applyTheme(initial);
    if (themeBtn) {
      themeBtn.addEventListener('click', function () {
        var cur = document.documentElement.getAttribute('data-theme') === 'dark' ? 'light' : 'dark';
        try { localStorage.setItem('dp-theme', cur); } catch (e) {}
        applyTheme(cur);
      });
    }

    /* ---- Sidebar collapse (desktop) ---- */
    var shell = document.getElementById('dpShell');
    var collapseBtn = document.getElementById('dpCollapseToggle');
    var sideToggle = document.getElementById('dpSidebarToggle');

    function isMobile() { return window.matchMedia('(max-width: 820px)').matches; }

    if (collapseBtn && shell) {
      collapseBtn.addEventListener('click', function () {
        var collapsed = shell.classList.toggle('dp-collapsed');
        collapseBtn.innerHTML = collapsed
          ? '<i class="fa-solid fa-angles-right"></i><span class="dp-sb-lbl">Expand</span>'
          : '<i class="fa-solid fa-angles-left"></i><span class="dp-sb-lbl">Collapse</span>';
      });
    }

    /* ---- Landing panel sidebar (same as dashboard/pandit panel) ---- */
    var lpToggle = document.getElementById('lpSbToggle');
    var lpPanel = document.querySelector('.lp-with-panel');
    function lpIsMobile() { return window.matchMedia('(max-width: 1024px)').matches; }
    function setLpToggle() {
      if (!lpToggle) return;
      lpToggle.innerHTML = lpPanel.classList.contains('dp-collapsed')
        ? '<i class="fa-solid fa-angles-right"></i><span class="dp-sb-lbl">Expand</span>'
        : '<i class="fa-solid fa-angles-left"></i><span class="dp-sb-lbl">Collapse</span>';
    }
    if (lpToggle && lpPanel) {
      lpToggle.addEventListener('click', function () {
        lpPanel.classList.toggle('dp-collapsed');
        setLpToggle();
      });
      var lpSideToggle = document.getElementById('dpSidebarToggle');
      if (lpSideToggle) {
        lpSideToggle.addEventListener('click', function () {
          if (lpIsMobile()) {
            lpPanel.classList.toggle('dp-mobile-open');
          } else {
            lpPanel.classList.toggle('dp-collapsed');
            setLpToggle();
          }
        });
        // Close drawer on nav + overlay click (mobile)
        document.addEventListener('click', function (e) {
          if (!lpIsMobile()) return;
          if (!lpPanel.classList.contains('dp-mobile-open')) return;
          if (e.target.closest('.dp-sb-link') || !e.target.closest('.dp-sidebar') && !e.target.closest('#dpSidebarToggle')) {
            lpPanel.classList.remove('dp-mobile-open');
          }
        });
      }
    }

    /* ---- Mobile drawer toggle ---- */
    if (sideToggle && shell) {
      sideToggle.addEventListener('click', function () {
        if (isMobile()) {
          shell.classList.toggle('dp-mobile-open');
        } else {
          shell.classList.toggle('dp-collapsed');
          if (collapseBtn) {
            collapseBtn.innerHTML = shell.classList.contains('dp-collapsed')
              ? '<i class="fa-solid fa-angles-right"></i><span class="dp-sb-lbl">Expand</span>'
              : '<i class="fa-solid fa-angles-left"></i><span class="dp-sb-lbl">Collapse</span>';
          }
        }
      });
      // Close drawer on nav + overlay click (mobile)
      document.addEventListener('click', function (e) {
        if (!isMobile()) return;
        if (!shell.classList.contains('dp-mobile-open')) return;
        if (e.target.closest('.dp-sb-link') || !e.target.closest('.dp-sidebar') && !e.target.closest('#dpSidebarToggle')) {
          shell.classList.remove('dp-mobile-open');
        }
      });
    }

    /* ---- Sidebar group hide / unhide ---- */
    var SB_KEY = 'dp-sb-group-state-v1';
    function getSavedKeys() {
      try { var v = JSON.parse(localStorage.getItem(SB_KEY) || '[]'); return Array.isArray(v) ? v : []; }
      catch (e) { return []; }
    }
    function saveKeys() {
      var keys = [];
      document.querySelectorAll('.dp-sb-group').forEach(function (g) {
        if (g.classList.contains('collapsed')) {
          var t = g.querySelector('.dp-sb-group-title span');
          if (t) keys.push(t.textContent.trim());
        }
      });
      try { localStorage.setItem(SB_KEY, JSON.stringify(keys)); } catch (e) {}
    }
    function applySavedKeys() {
      var saved = getSavedKeys();
      if (!saved.length) return;
      document.querySelectorAll('.dp-sb-group').forEach(function (g) {
        var t = g.querySelector('.dp-sb-group-title span');
        var key = t ? t.textContent.trim() : '';
        if (saved.indexOf(key) !== -1) {
          g.classList.add('collapsed');
          var title = g.querySelector('.dp-sb-group-title');
          if (title) title.setAttribute('aria-expanded', 'false');
        }
      });
    }
    applySavedKeys();
    document.addEventListener('click', function (e) {
      var title = e.target.closest('.dp-sb-group-title');
      if (!title) return;
      var group = title.closest('.dp-sb-group');
      if (!group) return;
      var hidden = group.classList.toggle('collapsed');
      title.setAttribute('aria-expanded', hidden ? 'false' : 'true');
      saveKeys();
    });
  });
})();
