document.addEventListener('DOMContentLoaded', () => {
  // Auth guard placeholder: redirect to sign-in if not flagged as registered
  try {
    const registered = localStorage.getItem('nimbus_registered');
    if (!registered) {
      // do nothing for now, but this is where auth would gate
    }
  } catch (e) {}

  // Theme toggle synced with existing scheme in styles.css
  const toggle = document.getElementById('theme-toggle');
  if (toggle) {
    toggle.addEventListener('click', () => {
      const html = document.documentElement;
      const isDark = html.classList.toggle('dark');
      try { localStorage.setItem('theme', isDark ? 'dark' : 'light'); } catch (e) {}
    });
  }

  // Language combo (rely on global manager to wire up)
  if (window.languageManager && typeof window.languageManager.setupEvents === 'function') {
    window.languageManager.setupEvents();
  }

  // Toggle language on dashboard language button
  const dashLangBtn = document.getElementById('lang-toggle-dash');
  if (dashLangBtn) {
    dashLangBtn.addEventListener('click', (e) => {
      e.preventDefault();
      // Determine current language
      let current = 'pt';
      try {
        current = (window.languageManager && window.languageManager.lang) || localStorage.getItem('lang') || 'pt';
      } catch (err) {}
      const next = current === 'pt' ? 'en' : 'pt';
      if (window.languageManager) {
        window.languageManager.lang = next;
        window.languageManager.apply();
      }
      try { localStorage.setItem('lang', next); } catch (err) {}
    });
  }

  // Logout returns to landing
  const logoutBtn = document.getElementById('logout');
  if (logoutBtn) {
    logoutBtn.addEventListener('click', () => {
      try { localStorage.removeItem('nimbus_registered'); } catch (e) {}
      window.location.href = 'index.html';
    });
  }
});


