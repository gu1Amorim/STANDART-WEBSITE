// Utilitários de animação e scroll da landing page.
window.landing = (function () {
    let scrollHandler = null;
    let observer = null;

    // Observa elementos .reveal e adiciona .is-visible quando entram na viewport.
    function initReveal() {
        if (observer) observer.disconnect();

        const prefersReduced = window.matchMedia('(prefers-reduced-motion: reduce)').matches;

        observer = new IntersectionObserver((entries) => {
            entries.forEach((entry) => {
                if (entry.isIntersecting) {
                    entry.target.classList.add('is-visible');
                    observer.unobserve(entry.target);
                }
            });
        }, { threshold: 0.12, rootMargin: '0px 0px -40px 0px' });

        document.querySelectorAll('.reveal:not(.is-visible)').forEach((el, i) => {
            if (prefersReduced) {
                el.classList.add('is-visible');
            } else {
                // pequeno stagger entre irmãos
                el.style.transitionDelay = (Math.min(i % 6, 5) * 60) + 'ms';
                observer.observe(el);
            }
        });
    }

    // Registra o listener de scroll que avisa o Blazor quando a navbar deve mudar.
    function registerScroll(dotNetRef) {
        unregisterScroll();
        let lastState = null;
        scrollHandler = () => {
            const scrolled = window.scrollY > 40;
            if (scrolled !== lastState) {
                lastState = scrolled;
                dotNetRef.invokeMethodAsync('OnScroll', scrolled);
            }
        };
        window.addEventListener('scroll', scrollHandler, { passive: true });
        scrollHandler();
    }

    function unregisterScroll() {
        if (scrollHandler) {
            window.removeEventListener('scroll', scrollHandler);
            scrollHandler = null;
        }
    }

    return {
        registerScroll: registerScroll,
        unregisterScroll: unregisterScroll,
        initReveal: initReveal
    };
})();

// O Blazor dispara este evento após o primeiro render; re-inicializa o reveal.
document.addEventListener('DOMContentLoaded', function () {
    // Reobserva após a renderização do Blazor, com debounce.
    let t = null;
    const mo = new MutationObserver(() => {
        clearTimeout(t);
        t = setTimeout(() => window.landing.initReveal(), 150);
    });
    mo.observe(document.body, { childList: true, subtree: true });
    setTimeout(() => window.landing.initReveal(), 300);
});
