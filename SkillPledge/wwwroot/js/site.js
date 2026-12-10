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
