document.addEventListener('DOMContentLoaded', function () {
  var navbar = document.querySelector('.navbar-dp');

  /* ---- Navbar scroll state for hero overlay (Home page) ---- */
  function handleScroll() {
    if (!navbar) return;
    if (navbar.classList.contains('page-nav')) return; // already solid on inner pages
    if (window.scrollY > 60) {
      navbar.classList.add('scrolled');
    } else {
      navbar.classList.remove('scrolled');
    }
  }
  window.addEventListener('scroll', handleScroll, { passive: true });
  handleScroll();

  /* ---- Single menu drawer: open/close ---- */
  var navMenu = document.getElementById('navMenu');
  var navToggle = document.getElementById('navToggle');
  var navClose = document.getElementById('navClose');
  var navOverlay = document.getElementById('navOverlay');

  function setDrawer(open) {
    if (!navMenu) return;
    navMenu.classList.toggle('open', open);
    navMenu.setAttribute('aria-hidden', open ? 'false' : 'true');
    if (navToggle) {
      navToggle.classList.toggle('open', open);
      navToggle.setAttribute('aria-expanded', open ? 'true' : 'false');
    }
    if (navOverlay) navOverlay.hidden = !open;
    if (open) {
      document.body.style.overflow = 'hidden';
    } else {
      document.body.style.overflow = '';
    }
    // keyboard focus into drawer
    if (open) {
      var first = navMenu.querySelector('a, button');
      if (first) first.focus({ preventScroll: true });
    }
  }

  if (navToggle) {
    navToggle.addEventListener('click', function () {
      setDrawer(!navMenu.classList.contains('open'));
    });
  }
  if (navClose) {
    navClose.addEventListener('click', function () { setDrawer(false); });
  }
  if (navOverlay) {
    navOverlay.addEventListener('click', function () { setDrawer(false); });
  }
  document.addEventListener('keydown', function (e) {
    if (e.key === 'Escape' && navMenu && navMenu.classList.contains('open')) setDrawer(false);
  });
  if (navMenu) {
    navMenu.addEventListener('click', function (e) {
      var target = e.target.closest('a[href]');
      if (target) setDrawer(false);
    });
  }

  /* ---- Admin mobile quick-nav bar toggle ---- */
  var adminToggle = document.getElementById('adminNavToggle');
  var adminBar = document.getElementById('adminMobileBar');
  if (adminToggle && adminBar) {
    adminToggle.addEventListener('click', function () {
      var open = adminBar.classList.toggle('open');
      adminToggle.setAttribute('aria-expanded', open ? 'true' : 'false');
      adminToggle.classList.toggle('open', open);
    });
  }

  /* ---- Pandit carousel (Home page) ---- */
  var track = document.getElementById('panditTrack');
  var prevBtn = document.getElementById('panditPrev');
  var nextBtn = document.getElementById('panditNext');

  function getSlideWidth() {
    if (!track || !track.children.length) return 0;
    var first = track.children[0];
    var styles = getComputedStyle(track);
    var gap = parseFloat(styles.columnGap) || parseFloat(styles.gap) || 22;
    return first.offsetWidth + gap;
  }

  if (prevBtn && nextBtn && track) {
    nextBtn.addEventListener('click', function () {
      track.scrollBy({ left: getSlideWidth(), behavior: 'smooth' });
    });
    prevBtn.addEventListener('click', function () {
      track.scrollBy({ left: -getSlideWidth(), behavior: 'smooth' });
    });
  }

  /* ---- Intersection Observer fade-in ---- */
  var prefersReduced = window.matchMedia &&
    window.matchMedia('(prefers-reduced-motion: reduce)').matches;

  var fadeTargets = document.querySelectorAll(
    '.feature-card, .step, .panel-card, .today-card, .mini-card, .reminder-card, ' +
    '.pandit-card, .festival-card, .testimonial-card, .item-card, .cal-cell, .stat-card'
  );

  // Reveal content that is already in (or above) the viewport immediately,
  // and skip all animation for users who prefer reduced motion.
  function reveal(el) {
    el.style.animation = prefersReduced ? 'none' : 'fadeUp 0.65s ease forwards';
    el.style.opacity = '1';
  }

  if (!prefersReduced && 'IntersectionObserver' in window) {
    var observer = new IntersectionObserver(function (entries) {
      entries.forEach(function (entry) {
        if (entry.isIntersecting) {
          reveal(entry.target);
          observer.unobserve(entry.target);
        }
      });
    }, { threshold: 0.08 });

    fadeTargets.forEach(function (el) {
      var rect = el.getBoundingClientRect();
      if (rect.top < window.innerHeight) {
        // Within reachable viewport: reveal right away (no dependency on observer).
        reveal(el);
        return;
      }
      el.style.opacity = '0';
      observer.observe(el);
    });
  } else {
    fadeTargets.forEach(reveal);
  }

  // Safety net: never leave content hidden (e.g. if lazy-loading image feedback
  // or an observer edge case prevents the reveal).
  setTimeout(function () {
    fadeTargets.forEach(function (el) {
      if (getComputedStyle(el).opacity === '0') reveal(el);
    });
  }, 2500);
});
