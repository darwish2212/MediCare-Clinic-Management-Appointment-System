/**
 * MediCare Cloud SaaS – site.js
 * Core client-side behaviors: navbar scroll, auto-dismiss alerts,
 * active nav link detection, print helpers, confirm dialogs.
 */

document.addEventListener('DOMContentLoaded', function () {

    // ── 1. Scroll-aware Navbar ─────────────────────────────────────────
    const navbar = document.querySelector('.navbar-custom');
    if (navbar) {
        const handleScroll = () => {
            if (window.scrollY > 40) {
                navbar.classList.add('navbar-scrolled');
            } else {
                navbar.classList.remove('navbar-scrolled');
            }
        };
        window.addEventListener('scroll', handleScroll, { passive: true });
        handleScroll();
    }

    // ── 2. Auto-dismiss Alert Toasts ──────────────────────────────────
    document.querySelectorAll('.alert.alert-success, .alert.alert-danger').forEach(function (alert) {
        setTimeout(function () {
            if (window.bootstrap && bootstrap.Alert) {
                const bsAlert = bootstrap.Alert.getOrCreateInstance(alert);
                if (bsAlert) bsAlert.close();
            }
        }, 5500);
    });

    // ── 3. Active Nav Link Highlight ──────────────────────────────────
    const currentPath = window.location.pathname.toLowerCase();
    document.querySelectorAll('.navbar-custom .nav-link').forEach(function (link) {
        const href = (link.getAttribute('href') || '').toLowerCase();
        if (href && href !== '/' && currentPath.startsWith(href)) {
            link.classList.add('active-page');
        }
    });

    // ── 4. Confirm Dialogs for Destructive Actions ────────────────────
    document.querySelectorAll('[data-confirm]').forEach(function (el) {
        el.addEventListener('click', function (e) {
            const msg = this.dataset.confirm || 'Are you sure?';
            if (!window.confirm(msg)) {
                e.preventDefault();
                e.stopPropagation();
            }
        });
    });

    document.querySelectorAll('form[data-confirm]').forEach(function (form) {
        form.addEventListener('submit', function (e) {
            const msg = this.dataset.confirm || 'Are you sure you want to proceed?';
            if (!window.confirm(msg)) {
                e.preventDefault();
            }
        });
    });

    // ── 5. Print Prescription Helper ──────────────────────────────────
    const printBtn = document.getElementById('btnPrintPrescription');
    if (printBtn) {
        printBtn.addEventListener('click', function () { window.print(); });
    }

    // ── 6. Date Minimum Enforcement ───────────────────────────────────
    const dateInput = document.getElementById('appointmentDate');
    if (dateInput && !dateInput.min) {
        const today = new Date().toISOString().split('T')[0];
        dateInput.min = today;
    }

    // ── 7. Animate Cards on Scroll (Intersection Observer) ────────────
    if ('IntersectionObserver' in window) {
        const cards = document.querySelectorAll('.card-stat');
        const io = new IntersectionObserver(function (entries) {
            entries.forEach(function (entry) {
                if (entry.isIntersecting) {
                    entry.target.style.opacity = '1';
                    entry.target.style.transform = 'translateY(0)';
                    io.unobserve(entry.target);
                }
            });
        }, { threshold: 0.1 });

        cards.forEach(function (card, idx) {
            card.style.opacity = '0';
            card.style.transform = 'translateY(20px)';
            card.style.transition = 'opacity 0.4s ease ' + (idx * 0.08) + 's, transform 0.4s ease ' + (idx * 0.08) + 's';
            io.observe(card);
        });
    }

    // ── 8. Global Form Submit Loading State ───────────────────────────
    document.querySelectorAll('form').forEach(function (form) {
        form.addEventListener('submit', function () {
            const submitBtn = this.querySelector('[type=submit]');
            if (submitBtn && !submitBtn.dataset.noload) {
                const original = submitBtn.innerHTML;
                submitBtn.innerHTML = '<span class="spinner-border spinner-border-sm me-2" role="status"></span>' + original;
                submitBtn.disabled = true;
                setTimeout(function () {
                    submitBtn.disabled = false;
                    submitBtn.innerHTML = original;
                }, 8000);
            }
        });
    });

});
