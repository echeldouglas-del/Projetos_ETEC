document.addEventListener('DOMContentLoaded', () => {
  const backBtn = document.getElementById('voltar');
  if (backBtn) {
    backBtn.addEventListener('click', (e) => {
      e.preventDefault();
      if (history.length > 1) {
        history.back();
      } else {
        window.location.href = 'index.html';
      }
    });
  }

  // Submit/redirect to dashboard after cadastro
  const primaryBtn = document.querySelector('.btn.btn-primary');
  if (primaryBtn) {
    primaryBtn.addEventListener('click', (e) => {
      e.preventDefault();
      try { localStorage.setItem('nimbus_registered', '1'); } catch (err) {}
      window.location.href = 'dashboard.html';
    });
  }

  // Keyboard shortcuts: Enter submits cadastro, Esc goes back
  document.addEventListener('keydown', (e) => {
    if (e.key === 'Enter') {
      const btn = document.querySelector('.btn.btn-primary');
      if (btn) btn.click();
    } else if (e.key === 'Escape') {
      const back = document.getElementById('voltar');
      if (back) back.click();
    }
  });

  // Create rain drops
  const rainRoot = document.querySelector('.rain');
  const cloudsRoot = document.querySelector('.clouds');
  const lightning = document.querySelector('.lightning');
  
  // Build clouds (visible in both themes, styled via CSS)
  if (cloudsRoot) {
    const cloudCount = Math.min(6, Math.max(3, Math.floor(window.innerWidth / 260)));
    const fragClouds = document.createDocumentFragment();
    for (let i = 0; i < cloudCount; i++) {
      const cloud = document.createElement('div');
      cloud.className = 'cloud';
      cloud.style.marginLeft = (Math.random() * 12) + 'vw';
      cloud.style.transform = `scale(${0.9 + Math.random() * 0.7})`;
      fragClouds.appendChild(cloud);
    }
    cloudsRoot.appendChild(fragClouds);
  }

  function populateRain() {
    if (!rainRoot) return;
    rainRoot.innerHTML = '';
    const numDrops = Math.min(140, Math.max(70, Math.floor(window.innerWidth / 10)));
    const frag = document.createDocumentFragment();
    for (let i = 0; i < numDrops; i++) {
      const drop = document.createElement('div');
      drop.className = 'drop';
      const left = Math.random() * 100;
      const delay = Math.random() * 2.2;
      const duration = 0.9 + Math.random() * 1.1;
      const scale = 0.6 + Math.random() * 0.9;
      drop.style.left = left + 'vw';
      drop.style.animationDelay = delay + 's';
      drop.style.animationDuration = duration + 's';
      drop.style.opacity = String(0.22 + Math.random() * 0.45);
      drop.style.transform = `scaleY(${scale})`;
      frag.appendChild(drop);
    }
    rainRoot.appendChild(frag);
  }

  // Lightning flashes (dark theme only)
  function scheduleLightning() {
    if (!lightning) return;
    if (!document.documentElement.classList.contains('dark')) return;
    const delay = 2000 + Math.random() * 6000; // every 2-8s
    setTimeout(() => {
      if (!document.documentElement.classList.contains('dark')) return;
      lightning.classList.add('is-active');
      setTimeout(() => {
        lightning.classList.remove('is-active');
        scheduleLightning();
      }, 80 + Math.random() * 140);
    }, delay);
  }

  // Initialize rain for both themes; lightning only in dark
  populateRain();
  if (document.documentElement.classList.contains('dark')) {
    scheduleLightning();
  }

  // React to theme changes
  const observer = new MutationObserver(() => {
    const darkNow = document.documentElement.classList.contains('dark');
    // Always keep rain active across theme changes
    populateRain();
    // Lightning only in dark mode
    if (darkNow) {
      scheduleLightning();
    }
  });
  observer.observe(document.documentElement, { attributes: true, attributeFilter: ['class'] });
});

