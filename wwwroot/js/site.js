// Modern UI Enhancements
document.addEventListener('DOMContentLoaded', function() {
    // Theme Toggle functionality
    const themeToggle = document.getElementById('themeToggle');
    const themeIcon = document.getElementById('themeIcon');
    const html = document.documentElement;
    
    // Get current theme (should already be set by inline script, but double-check)
    const currentTheme = html.getAttribute('data-bs-theme') || localStorage.getItem('theme') || 'dark';
    html.setAttribute('data-bs-theme', currentTheme);
    localStorage.setItem('theme', currentTheme);
    updateThemeIcon(currentTheme);
    
    if (themeToggle) {
        themeToggle.addEventListener('click', function() {
            const currentTheme = html.getAttribute('data-bs-theme');
            const newTheme = currentTheme === 'dark' ? 'light' : 'dark';
            
            // Update theme
            html.setAttribute('data-bs-theme', newTheme);
            localStorage.setItem('theme', newTheme);
            
            // Update icon
            updateThemeIcon(newTheme);
            
            // Add smooth transition effect
            document.body.style.transition = 'background-color 0.3s ease, color 0.3s ease';
            setTimeout(() => {
                document.body.style.transition = '';
            }, 300);
            
            // Show toast notification
            if (window.showToast) {
                window.showToast(`Switched to ${newTheme} theme`, 'info');
            }
        });
    }
    
    function updateThemeIcon(theme) {
        if (themeIcon) {
            if (theme === 'dark') {
                themeIcon.className = 'fas fa-sun';
                themeToggle.title = 'Switch to Light Mode';
            } else {
                themeIcon.className = 'fas fa-moon';
                themeToggle.title = 'Switch to Dark Mode';
            }
        }
    }
    // Navbar scroll effect
    const navbar = document.getElementById('mainNavbar');
    if (navbar) {
        window.addEventListener('scroll', function() {
            if (window.scrollY > 50) {
                navbar.classList.add('scrolled');
            } else {
                navbar.classList.remove('scrolled');
            }
        });
    }

    // Quick Sidebar Toggle
    const sidebarToggle = document.getElementById('sidebarToggle');
    const quickSidebar = document.getElementById('quickSidebar');
    
    if (sidebarToggle && quickSidebar) {
        sidebarToggle.addEventListener('click', function() {
            quickSidebar.classList.toggle('active');
            
            // Update toggle icon
            const icon = this.querySelector('i');
            if (quickSidebar.classList.contains('active')) {
                icon.classList.remove('fa-bars');
                icon.classList.add('fa-times');
            } else {
                icon.classList.remove('fa-times');
                icon.classList.add('fa-bars');
            }
        });
        
        // Close sidebar when clicking outside
        document.addEventListener('click', function(event) {
            if (!quickSidebar.contains(event.target)) {
                quickSidebar.classList.remove('active');
                const icon = sidebarToggle.querySelector('i');
                icon.classList.remove('fa-times');
                icon.classList.add('fa-bars');
            }
        });
    }

    // Counter animation
    const counters = document.querySelectorAll('.counter');
    const animateCounter = (counter) => {
        const target = parseInt(counter.getAttribute('data-target'));
        const increment = target / 100;
        let current = 0;
        
        const updateCounter = () => {
            if (current < target) {
                current += increment;
                counter.textContent = Math.ceil(current);
                setTimeout(updateCounter, 20);
            } else {
                counter.textContent = target;
            }
        };
        
        updateCounter();
    };

    // Intersection Observer for animations
    const observerOptions = {
        threshold: 0.1,
        rootMargin: '0px 0px -50px 0px'
    };

    const observer = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                // Trigger counter animations
                if (entry.target.classList.contains('counter')) {
                    animateCounter(entry.target);
                }
                
                // Add visible class for animations
                entry.target.classList.add('animate-visible');
            }
        });
    }, observerOptions);

    // Observe counters and animated elements
    counters.forEach(counter => observer.observe(counter));
    
    const animatedElements = document.querySelectorAll(
        '.animate-fade-in-up, .animate-fade-in-left, .animate-fade-in-right'
    );
    animatedElements.forEach(element => observer.observe(element));

    // Mood card interactions
    const moodCards = document.querySelectorAll('.mood-card');
    moodCards.forEach(card => {
        card.addEventListener('mouseenter', function() {
            this.style.transform = 'translateY(-8px) scale(1.02)';
        });
        
        card.addEventListener('mouseleave', function() {
            this.style.transform = 'translateY(0) scale(1)';
        });
    });

    // Enhanced mobile navigation
    const navbarToggler = document.querySelector('.navbar-toggler');
    const navbarCollapse = document.querySelector('.navbar-collapse');
    
    if (navbarToggler && navbarCollapse) {
        navbarToggler.addEventListener('click', function() {
            // Add smooth animation class
            navbarCollapse.classList.add('collapsing');
            
            setTimeout(() => {
                navbarCollapse.classList.remove('collapsing');
            }, 350);
        });
        
        // Close mobile menu when clicking nav links
        const navLinks = document.querySelectorAll('.navbar-nav .nav-link');
        navLinks.forEach(link => {
            link.addEventListener('click', () => {
                if (window.innerWidth < 992) {
                    const bsCollapse = new bootstrap.Collapse(navbarCollapse, {
                        toggle: false
                    });
                    bsCollapse.hide();
                }
            });
        });
    }

    // Enhanced loading states for buttons
    const buttons = document.querySelectorAll('.btn');
    buttons.forEach(button => {
        button.addEventListener('click', function(e) {
            // Skip if it's a dropdown toggle or has no href/action
            if (this.hasAttribute('data-bs-toggle') || this.type === 'button') {
                return;
            }
            
            if (this.classList.contains('btn-primary') || this.classList.contains('btn-success')) {
                const originalText = this.innerHTML;
                const originalClasses = this.className;
                
                this.innerHTML = '<span class="loading-spinner me-2"></span>Loading...';
                this.disabled = true;
                this.classList.add('loading');
                
                // Add visual feedback
                this.style.pointerEvents = 'none';
                
                // Restore after navigation (reduced time for better UX)
                setTimeout(() => {
                    this.innerHTML = originalText;
                    this.disabled = false;
                    this.className = originalClasses;
                    this.style.pointerEvents = 'auto';
                }, 800);
            }
        });
        
        // Add hover feedback for all buttons
        button.addEventListener('mouseenter', function() {
            if (!this.disabled) {
                this.style.transform = 'translateY(-1px)';
            }
        });
        
        button.addEventListener('mouseleave', function() {
            if (!this.disabled) {
                this.style.transform = 'translateY(0)';
            }
        });
    });

    // Smooth scroll for anchor links
    const anchorLinks = document.querySelectorAll('a[href^="#"]');
    anchorLinks.forEach(link => {
        link.addEventListener('click', function(e) {
            e.preventDefault();
            const targetId = this.getAttribute('href').substring(1);
            const targetElement = document.getElementById(targetId);
            
            if (targetElement) {
                targetElement.scrollIntoView({
                    behavior: 'smooth',
                    block: 'start'
                });
            }
        });
    });

    // Dynamic theme colors (optional enhancement)
    const setThemeColor = (color) => {
        document.documentElement.style.setProperty('--primary-color', color);
    };

    // Add hover effects to cards
    const cards = document.querySelectorAll('.card');
    cards.forEach(card => {
        card.addEventListener('mouseenter', function() {
            if (!this.classList.contains('no-hover')) {
                this.style.transform = 'translateY(-2px)';
            }
        });
        
        card.addEventListener('mouseleave', function() {
            if (!this.classList.contains('no-hover')) {
                this.style.transform = 'translateY(0)';
            }
        });
    });

    // Toast notifications (utility function)
    window.showToast = function(message, type = 'info') {
        const toastContainer = document.getElementById('toast-container') || createToastContainer();
        const toast = document.createElement('div');
        toast.className = `toast align-items-center text-white bg-${type} border-0`;
        toast.setAttribute('role', 'alert');
        toast.innerHTML = `
            <div class="d-flex">
                <div class="toast-body">${message}</div>
                <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>
            </div>
        `;
        
        toastContainer.appendChild(toast);
        const bsToast = new bootstrap.Toast(toast);
        bsToast.show();
        
        setTimeout(() => {
            toast.remove();
        }, 5000);
    };

    function createToastContainer() {
        const container = document.createElement('div');
        container.id = 'toast-container';
        container.className = 'toast-container position-fixed top-0 end-0 p-3';
        container.style.zIndex = '1080';
        document.body.appendChild(container);
        return container;
    }
    
    // Page transition effects
    const main = document.querySelector('main');
    if (main) {
        main.classList.add('page-transition');
        setTimeout(() => {
            main.classList.add('loaded');
        }, 100);
    }
    
    // Enhanced accessibility - keyboard navigation
    document.addEventListener('keydown', function(e) {
        // ESC to close sidebar
        if (e.key === 'Escape') {
            const quickSidebar = document.getElementById('quickSidebar');
            const sidebarToggle = document.getElementById('sidebarToggle');
            
            if (quickSidebar && quickSidebar.classList.contains('active')) {
                quickSidebar.classList.remove('active');
                if (sidebarToggle) {
                    const icon = sidebarToggle.querySelector('i');
                    icon.classList.remove('fa-times');
                    icon.classList.add('fa-bars');
                }
            }
        }
        
        // Alt + M for mobile menu toggle
        if (e.altKey && e.key === 'm') {
            e.preventDefault();
            const navbarToggler = document.querySelector('.navbar-toggler');
            if (navbarToggler && window.innerWidth < 992) {
                navbarToggler.click();
            }
        }
    });
    
    // Performance optimization - lazy load animations
    const observerOptions = {
        threshold: 0.1,
        rootMargin: '0px 0px -20px 0px'
    };
    
    const animationObserver = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.classList.add('animate-visible');
                // Stop observing after animation is triggered
                animationObserver.unobserve(entry.target);
            }
        });
    }, observerOptions);
    
    // Observe all elements with animation classes
    const animatedElements = document.querySelectorAll(
        '[class*="animate-"]'
    );
    animatedElements.forEach(element => {
        // Add initial state
        if (!element.classList.contains('animate-visible')) {
            element.style.opacity = '0';
            element.style.transform = 'translateY(20px)';
        }
        animationObserver.observe(element);
    });
    
    // Network status indicator
    window.addEventListener('online', () => {
        if (window.showToast) {
            window.showToast('You are back online!', 'success');
        }
    });
    
    window.addEventListener('offline', () => {
        if (window.showToast) {
            window.showToast('You are currently offline', 'warning');
        }
    });
});

// Utility functions
function debounce(func, wait) {
    let timeout;
    return function executedFunction(...args) {
        const later = () => {
            clearTimeout(timeout);
            func(...args);
        };
        clearTimeout(timeout);
        timeout = setTimeout(later, wait);
    };
}
