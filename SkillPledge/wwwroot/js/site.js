// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

// "Copy link" buttons: copy data-url to the clipboard and show a short confirmation
document.addEventListener('click', async (event) => {
    const button = event.target.closest('.js-copy-link');
    if (!button) {
        return;
    }

    const url = button.dataset.url;
    try {
        await navigator.clipboard.writeText(url);
    } catch {
        // Fallback for browsers without the clipboard API
        const field = document.createElement('textarea');
        field.value = url;
        document.body.appendChild(field);
        field.select();
        document.execCommand('copy');
        field.remove();
    }

    const original = button.textContent;
    button.textContent = 'Link copied ✓';
    setTimeout(() => { button.textContent = original; }, 2000);
});

// Character counter: every textarea/input with data-counter and maxlength shows "12 / 500"
document.querySelectorAll('[data-counter][maxlength]').forEach((field) => {
    const counter = document.createElement('div');
    counter.className = 'sp-counter';
    field.insertAdjacentElement('afterend', counter);

    const update = () => {
        const max = Number(field.getAttribute('maxlength'));
        const length = field.value.length;
        counter.textContent = `${length} / ${max}`;
        counter.classList.toggle('sp-counter-near', length >= max * 0.9);
    };

    field.addEventListener('input', update);
    update();
});

// Light / dark mode toggle, remembered in this browser
(() => {
    const toggle = document.getElementById('sp-theme-toggle');
    if (!toggle) {
        return;
    }

    const root = document.documentElement;
    const showIcon = () => {
        toggle.textContent = root.getAttribute('data-bs-theme') === 'dark' ? '☀️' : '🌙';
    };

    toggle.addEventListener('click', () => {
        const dark = root.getAttribute('data-bs-theme') !== 'dark';
        if (dark) {
            root.setAttribute('data-bs-theme', 'dark');
        } else {
            root.removeAttribute('data-bs-theme');
        }
        try {
            localStorage.setItem('sp-theme', dark ? 'dark' : 'light');
        } catch (e) { }
        showIcon();
    });

    showIcon();
})();
