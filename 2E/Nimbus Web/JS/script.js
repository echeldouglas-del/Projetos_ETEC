// Theme Management
class ThemeManager {
    constructor() {
        this.theme = 'light';
        this.init();
    }

    init() {
        // Check for saved theme preference or default to system preference
        const savedTheme = localStorage.getItem('theme');
        if (savedTheme) {
            this.theme = savedTheme;
        } else {
            // Check system preference
            const systemTheme = window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light';
            this.theme = systemTheme;
        }

        this.applyTheme();
        this.setupEventListeners();
    }

    applyTheme() {
        document.documentElement.className = this.theme === 'dark' ? 'dark' : '';
        localStorage.setItem('theme', this.theme);
    }

    toggleTheme() {
        this.theme = this.theme === 'light' ? 'dark' : 'light';
        this.applyTheme();
    }

    setupEventListeners() {
        // Desktop theme toggle
        const themeToggle = document.getElementById('theme-toggle');
        if (themeToggle) {
            themeToggle.addEventListener('click', () => this.toggleTheme());
        }

        // Mobile theme toggle
        const mobileThemeToggle = document.getElementById('mobile-theme-toggle');
        if (mobileThemeToggle) {
            mobileThemeToggle.addEventListener('click', () => this.toggleTheme());
        }

        // Listen for system theme changes
        window.matchMedia('(prefers-color-scheme: dark)').addEventListener('change', (e) => {
            if (!localStorage.getItem('theme')) {
                this.theme = e.matches ? 'dark' : 'light';
                this.applyTheme();
            }
        });
    }
}

// Language Management
class LanguageManager {
    constructor() {
        this.lang = 'pt';
        this.dictionary = {
            pt: {
                'nav.home': 'Início',
                'nav.how': 'Como Funciona',
                'nav.download': 'Download',
                'nav.crystal': 'Crystal',
                'nav.login': 'Entrar',
                'nav.language': 'Trocar idioma',
                'hero.title': 'Bem-vindo ao Nimbus',
                'hero.saiba': 'Saiba Mais',
                'hero.baixar': 'Baixar Agora',
                'drawer.close': 'Fechar',
                // Dashboard i18n
                'dash.sidebar.overview': 'Visão Geral',
                'dash.sidebar.agenda': 'Agenda',
                'dash.sidebar.teams': 'Equipes',
                'dash.sidebar.gamification': 'Gamificação',
                'dash.sidebar.projects': 'Projetos',
                'dash.sidebar.library': 'Biblioteca',
                'dash.sidebar.settings': 'Configurações',
                'dash.sidebar.logout': 'Sair',
                'dash.widget.projects.title': 'Projetos',
                'dash.widget.projects.sub': 'Resumo rápido',
                'dash.widget.streak.title': 'Ofensiva',
                'dash.widget.streak.sub': 'Mantenha o hábito diário',
                'dash.widget.teams.title': 'Equipes',
                'dash.widget.teams.sub': 'Recentes',
                'dash.widget.profile.title': 'Perfil',
                'dash.widget.profile.sub': 'Resumo de progresso'
            },
            en: {
                'nav.home': 'Home',
                'nav.how': 'How It Works',
                'nav.download': 'Download',
                'nav.crystal': 'Crystal',
                'nav.login': 'Sign In',
                'nav.language': 'Change language',
                'hero.title': 'Welcome to Nimbus',
                'hero.saiba': 'Learn More',
                'hero.baixar': 'Download Now',
                'drawer.close': 'Close',
                // Dashboard i18n
                'dash.sidebar.overview': 'Overview',
                'dash.sidebar.agenda': 'Schedule',
                'dash.sidebar.teams': 'Teams',
                'dash.sidebar.gamification': 'Gamification',
                'dash.sidebar.projects': 'Projects',
                'dash.sidebar.library': 'Library',
                'dash.sidebar.settings': 'Settings',
                'dash.sidebar.logout': 'Log out',
                'dash.widget.projects.title': 'Projects',
                'dash.widget.projects.sub': 'Quick summary',
                'dash.widget.streak.title': 'Streak',
                'dash.widget.streak.sub': 'Keep your daily habit',
                'dash.widget.teams.title': 'Teams',
                'dash.widget.teams.sub': 'Recent',
                'dash.widget.profile.title': 'Profile',
                'dash.widget.profile.sub': 'Progress summary'
            }
        };
        this.init();
    }

    init() {
        const saved = localStorage.getItem('lang');
        if (saved && (saved === 'pt' || saved === 'en')) this.lang = saved;
        this.apply();
        this.setupEvents();
    }

    t(key) { return (this.dictionary[this.lang] || {})[key] || null; }

    apply() {
        document.querySelectorAll('[data-i18n]').forEach(el => {
            const key = el.getAttribute('data-i18n');
            const value = this.t(key);
            if (value) el.textContent = value;
        });
        localStorage.setItem('lang', this.lang);
    }

    toggle() {
        this.lang = this.lang === 'pt' ? 'en' : 'pt';
        this.apply();
    }

    setupEvents() {
        const setupCombo = (rootId) => {
            const root = document.getElementById(rootId);
            if (!root) return;
            const trigger = root.querySelector('.lang-trigger');
            const label = root.querySelector('.lang-trigger .label');
            const flag = root.querySelector('.lang-trigger .flag');
            const menu = root.querySelector('.lang-menu');
            const options = root.querySelectorAll('.lang-option');
            const setVisual = () => {
                if (this.lang === 'en') { flag.textContent = '🇺🇸'; label.textContent = 'English'; }
                else { flag.textContent = '🇧🇷'; label.textContent = 'Português'; }
            };
            setVisual();
            trigger.addEventListener('click', (e) => {
                e.preventDefault();
                const willOpen = !root.classList.contains('open');
                root.classList.toggle('open');
                trigger.setAttribute('aria-expanded', String(willOpen));
            });
            options.forEach(opt => opt.addEventListener('click', () => {
                const lang = opt.getAttribute('data-lang');
                if (lang && (lang === 'pt' || lang === 'en')) { this.lang = lang; this.apply(); setVisual(); }
                root.classList.remove('open');
                trigger.setAttribute('aria-expanded', 'false');
            }));
            document.addEventListener('click', (e) => { if (!root.contains(e.target)) root.classList.remove('open'); });
        };
        setupCombo('lang-select-drawer');
        setupCombo('lang-select-dash');
    }
}

// Modal Management
class ModalManager {
    constructor() {
        this.modal = document.getElementById('login-modal');
        this.setupEventListeners();
    }

    setupEventListeners() {
        // Login button
        const loginBtn = document.getElementById('login-btn');
        if (loginBtn) {
            loginBtn.addEventListener('click', () => this.openModal());
        }

        // Close button
        const closeBtn = document.getElementById('close-modal');
        if (closeBtn) {
            closeBtn.addEventListener('click', () => this.closeModal());
        }

        // Click outside modal to close
        if (this.modal) {
            this.modal.addEventListener('click', (e) => {
                if (e.target === this.modal) {
                    this.closeModal();
                }
            });
        }

        // Global key handlers when modal is open
        document.addEventListener('keydown', (e) => {
            if (!this.modal || !this.modal.classList.contains('show')) return;
            if (e.key === 'Escape') {
                this.closeModal();
            } else if (e.key === 'Enter') {
                const primary = this.modal.querySelector('.btn-primary');
                if (primary) primary.click();
            }
        });
    }

    openModal() {
        if (this.modal) {
            this.modal.classList.add('show');
            document.body.style.overflow = 'hidden';
            
            // Focus on first input
            const firstInput = this.modal.querySelector('input');
            if (firstInput) {
                setTimeout(() => firstInput.focus(), 100);
            }
        }
    }

    closeModal() {
        if (this.modal) {
            this.modal.classList.remove('show');
            document.body.style.overflow = '';
        }
    }
}

// Smooth Scrolling
class SmoothScroll {
    constructor() {
        this.setupEventListeners();
    }

    setupEventListeners() {
        // Handle anchor links
        document.addEventListener('click', (e) => {
            const target = e.target.closest('a[href^="#"]');
            if (target) {
                e.preventDefault();
                const href = target.getAttribute('href');
                const element = document.querySelector(href);
                
                if (element) {
                    element.scrollIntoView({
                        behavior: 'smooth',
                        block: 'start'
                    });
                }
            }
        });
    }
}

// Navigation Interactions
class NavigationManager {
    constructor() {
        this.setupEventListeners();
    }

    setupEventListeners() {
        // Download button in hero
        const heroDownloadBtn = document.querySelector('.hero-buttons .btn-primary');
        if (heroDownloadBtn) {
            heroDownloadBtn.addEventListener('click', () => {
                document.getElementById('download').scrollIntoView({
                    behavior: 'smooth',
                    block: 'start'
                });
            });
        }

        const heroSaibaMaisBtn = document.querySelector('.hero-buttons .btn-outline');
        if (heroSaibaMaisBtn) {
            heroSaibaMaisBtn.addEventListener('click', () => {
                document.getElementById('how-it-works').scrollIntoView({
                    behavior: 'smooth',
                    block: 'start'
                });
            });
        }

        // Navigation buttons
        const navButtons = document.querySelectorAll('.nav-btn');
        navButtons.forEach(btn => {
            btn.addEventListener('click', (e) => {
                const text = btn.textContent.toLowerCase();
                let targetId = '';
                
                switch(text) {
                    case 'como funciona':
                        targetId = 'how-it-works';
                        break;
                    case 'download':
                        targetId = 'download';
                        break;
                    case 'crystal':
                        targetId = 'crystal';
                        break;
                    case 'início':
                        window.scrollTo({ top: 0, behavior: 'smooth' });
                        return;
                }
                
                if (targetId) {
                    const element = document.getElementById(targetId);
                    if (element) {
                        element.scrollIntoView({
                            behavior: 'smooth',
                            block: 'start'
                        });
                    }
                }
            });
        });

        // Mobile drawer controls
        const drawer = document.getElementById('mobile-drawer');
        const openBtn = document.getElementById('mobile-menu-btn');
        const closeBtn = document.getElementById('drawer-close');
        const backdrop = document.getElementById('drawer-backdrop');
        const drawerLogin = document.getElementById('drawer-login');
        const openDrawer = () => {
            if (!drawer) return;
            drawer.classList.add('show');
            if (window.languageManager && typeof window.languageManager.apply === 'function') {
                window.languageManager.apply();
                // ensure listeners exist and visuals are synced when drawer opens
                if (typeof window.languageManager.setupEvents === 'function') {
                    window.languageManager.setupEvents();
                }
            }
        };
        const closeDrawer = () => drawer && drawer.classList.remove('show');
        if (openBtn) openBtn.addEventListener('click', openDrawer);
        if (closeBtn) closeBtn.addEventListener('click', closeDrawer);
        if (backdrop) backdrop.addEventListener('click', closeDrawer);
        if (drawerLogin) drawerLogin.addEventListener('click', () => {
            const loginBtn = document.getElementById('login-btn');
            if (loginBtn) loginBtn.click();
            closeDrawer();
        });
    }
}

// Download Buttons
class DownloadManager {
    constructor() {
        this.setupEventListeners();
    }

    setupEventListeners() {
        const downloadButtons = document.querySelectorAll('.download-card .btn-primary');
        
        downloadButtons.forEach(btn => {
            btn.addEventListener('click', (e) => {
                const platform = btn.textContent.toLowerCase();
                let message = '';
                
                if (platform.includes('windows')) {
                    message = 'Download iniciado para Windows!';
                } else if (platform.includes('mac')) {
                    message = 'Download iniciado para macOS!';
                } else if (platform.includes('linux')) {
                    message = 'Download iniciado para Linux!';
                }
                
                // Simple notification (you can replace with a toast library)
                this.showNotification(message);
            });
        });
    }

    showNotification(message) {
        // Create a simple notification
        const notification = document.createElement('div');
        notification.style.cssText = `
            position: fixed;
            top: 20px;
            right: 20px;
            background: var(--primary);
            color: var(--primary-foreground);
            padding: 1rem 1.5rem;
            border-radius: var(--radius);
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
            z-index: 3000;
            animation: slideIn 0.3s ease;
        `;
        
        notification.textContent = message;
        document.body.appendChild(notification);
        
        // Add animation styles
        const style = document.createElement('style');
        style.textContent = `
            @keyframes slideIn {
                from {
                    transform: translateX(100%);
                    opacity: 0;
                }
                to {
                    transform: translateX(0);
                    opacity: 1;
                }
            }
        `;
        document.head.appendChild(style);
        
        // Remove notification after 3 seconds
        setTimeout(() => {
            notification.style.animation = 'slideIn 0.3s ease reverse';
            setTimeout(() => {
                document.body.removeChild(notification);
                document.head.removeChild(style);
            }, 300);
        }, 3000);
    }
}

// Form Handling
class FormManager {
    constructor() {
        this.setupEventListeners();
    }

    setupEventListeners() {
        // Login form
        const loginForm = document.querySelector('#login-modal .modal-body');
        if (loginForm) {
            const signInBtn = loginForm.querySelector('.btn-primary');
            const createAccountBtn = loginForm.querySelector('.btn-outline');
            
            if (signInBtn) {
                signInBtn.addEventListener('click', (e) => {
                    e.preventDefault();
                    window.location.href = 'dashboard.html';
                });
            }
            
            if (createAccountBtn) {
                createAccountBtn.addEventListener('click', (e) => {
                    e.preventDefault();
                    window.location.href = 'sign-in.page.html';
                });
            }
        }

        // Pricing buttons
        const pricingButtons = document.querySelectorAll('.pricing-card .btn');
        pricingButtons.forEach(btn => {
            btn.addEventListener('click', (e) => {
                const text = btn.textContent.toLowerCase();
                
                if (text.includes('upgrade') || text.includes('crystal')) {
                    this.handleUpgrade();
                } else if (text.includes('contact') || text.includes('sales')) {
                    this.handleContactSales();
                }
            });
        });
    }

    handleLogin() {
        const email = document.getElementById('email').value;
        const password = document.getElementById('password').value;
        
        if (!email || !password) {
            alert('Por favor, preencha todos os campos.');
            return;
        }
        
        // Simulate login
        alert('Login realizado com sucesso! (Simulação)');
        
        // Close modal
        const modalManager = new ModalManager();
        modalManager.closeModal();
        
        // Clear form
        document.getElementById('email').value = '';
        document.getElementById('password').value = '';
    }

    handleCreateAccount() {
        alert('Redirecionando para criação de conta... (Simulação)');
    }

    handleUpgrade() {
        alert('Redirecionando para pagamento do Crystal... (Simulação)');
    }

    handleContactSales() {
        alert('Redirecionando para contato com vendas... (Simulação)');
    }
}

// Animation on Scroll
class ScrollAnimations {
    constructor() {
        this.observerOptions = {
            threshold: 0.1,
            rootMargin: '0px 0px -50px 0px'
        };
        this.init();
    }

    init() {
        if ('IntersectionObserver' in window) {
            this.observer = new IntersectionObserver(
                this.handleIntersection.bind(this),
                this.observerOptions
            );
            
            this.observeElements();
        }
    }

    observeElements() {
        const elements = document.querySelectorAll(
            '.download-card, .pricing-card, .hero-image, .section-header, .feature-card, .gamification-card'
        );
        
        elements.forEach(el => {
            el.style.opacity = '0';
            el.style.transform = 'translateY(20px)';
            el.style.transition = 'opacity 0.6s ease, transform 0.6s ease';
            this.observer.observe(el);
        });
    }

    handleIntersection(entries) {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.style.opacity = '1';
                entry.target.style.transform = 'translateY(0)';
                this.observer.unobserve(entry.target);
            }
        });
    }
}

// How It Works Section Interactions
class HowItWorksManager {
    constructor() {
        this.init();
    }

    init() {
        this.setupFeatureCards();
        this.setupProgressBars();
        this.setupToggleSwitches();
        this.setupGamificationAnimations();
    }

    setupFeatureCards() {
        const featureCards = document.querySelectorAll('.feature-card');
        
        featureCards.forEach(card => {
            // Add staggered animation delay
            const index = Array.from(featureCards).indexOf(card);
            card.style.animationDelay = `${index * 0.1}s`;
            
            // Add hover effects for demo elements
            const demo = card.querySelector('.feature-demo');
            if (demo) {
                card.addEventListener('mouseenter', () => {
                    this.animateDemoElements(demo);
                });
            }
        });
    }

    animateDemoElements(demo) {
        // Animate progress bars
        const progressBars = demo.querySelectorAll('.progress-fill');
        progressBars.forEach(bar => {
            const width = bar.style.width;
            bar.style.width = '0%';
            setTimeout(() => {
                bar.style.width = width;
            }, 200);
        });

        // Animate calendar days
        const calendarDays = demo.querySelectorAll('.calendar-day');
        calendarDays.forEach((day, index) => {
            day.style.transform = 'scale(0)';
            setTimeout(() => {
                day.style.transform = 'scale(1)';
            }, 300 + (index * 100));
        });

        // Animate chat messages
        const messages = demo.querySelectorAll('.message');
        messages.forEach((message, index) => {
            message.style.opacity = '0';
            message.style.transform = 'translateX(-20px)';
            setTimeout(() => {
                message.style.opacity = '1';
                message.style.transform = 'translateX(0)';
            }, 400 + (index * 150));
        });
    }

    setupProgressBars() {
        const progressBars = document.querySelectorAll('.progress-fill');
        
        // Animate progress bars on scroll
        const progressObserver = new IntersectionObserver((entries) => {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    const bar = entry.target;
                    const width = bar.style.width;
                    bar.style.width = '0%';
                    setTimeout(() => {
                        bar.style.width = width;
                    }, 300);
                    progressObserver.unobserve(bar);
                }
            });
        }, { threshold: 0.5 });

        progressBars.forEach(bar => {
            progressObserver.observe(bar);
        });
    }

    setupToggleSwitches() {
        const toggleSwitches = document.querySelectorAll('.toggle-switch');
        
        toggleSwitches.forEach(toggle => {
            toggle.addEventListener('click', () => {
                toggle.classList.toggle('active');
                
                // Add click animation
                toggle.style.transform = 'scale(0.95)';
                setTimeout(() => {
                    toggle.style.transform = 'scale(1)';
                }, 150);

                // Handle specific toggle functionality
                const toggleId = toggle.id;
                if (toggleId === 'dark-theme-toggle') {
                    // Toggle theme when dark theme switch is clicked
                    const themeManager = window.themeManager;
                    if (themeManager) {
                        themeManager.toggleTheme();
                        // Update the toggle state to match current theme
                        setTimeout(() => {
                            this.updateToggleStates();
                        }, 100);
                    }
                } else if (toggleId === 'notifications-toggle') {
                    // Handle notifications toggle
                    console.log('Notifications toggle:', toggle.classList.contains('active'));
                } else if (toggleId === 'gamification-toggle') {
                    // Handle gamification toggle
                    console.log('Gamification toggle:', toggle.classList.contains('active'));
                }
            });
        });

        // Initialize toggle states based on current theme
        this.updateToggleStates();
    }

    setupGamificationAnimations() {
        const gamificationCards = document.querySelectorAll('.gamification-card');
        
        // Stagger animation for gamification cards
        gamificationCards.forEach((card, index) => {
            card.style.animationDelay = `${index * 0.2}s`;
            
            // Add hover effect for icons
            const icon = card.querySelector('.gamification-icon');
            if (icon) {
                card.addEventListener('mouseenter', () => {
                    icon.style.animation = 'none';
                    icon.style.transform = 'scale(1.2) rotate(10deg)';
                });
                
                card.addEventListener('mouseleave', () => {
                    icon.style.animation = 'bounce 2s infinite';
                    icon.style.transform = 'scale(1) rotate(0deg)';
                });
            }
        });

        // Animate coming soon badge
        const comingSoonBadge = document.querySelector('.coming-soon-badge');
        if (comingSoonBadge) {
            setInterval(() => {
                comingSoonBadge.style.transform = 'scale(1.05)';
                setTimeout(() => {
                    comingSoonBadge.style.transform = 'scale(1)';
                }, 200);
            }, 3000);
        }
    }
}


// Initialize everything when DOM is loaded
document.addEventListener('DOMContentLoaded', () => {
    window.themeManager = new ThemeManager();
    window.languageManager = new LanguageManager();
    new ModalManager();
    new SmoothScroll();
    new NavigationManager();
    new DownloadManager();
    new FormManager();
    new ScrollAnimations();
    new HowItWorksManager();
    
    console.log('🚀 Nimbus website loaded successfully!');
});

// Handle page visibility for performance
document.addEventListener('visibilitychange', () => {
    if (document.hidden) {
        // Page is hidden, pause any intensive operations
        console.log('Page hidden - pausing operations');
    } else {
        // Page is visible, resume operations
        console.log('Page visible - resuming operations');
    }
});

// Service worker registration (optional, for PWA features)
if ('serviceWorker' in navigator) {
    window.addEventListener('load', () => {
        navigator.serviceWorker.register('/sw.js')
            .then(registration => {
                console.log('SW registered: ', registration);
            })
            .catch(registrationError => {
                console.log('SW registration failed: ', registrationError);
            });
    });
}