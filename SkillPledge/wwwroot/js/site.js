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

// Live preview of the project card while posting or editing a project
(() => {
    const form = document.querySelector('[data-project-form]');
    const preview = document.querySelector('[data-project-preview]');
    if (!form || !preview) {
        return;
    }

    const field = (name) => form.querySelector(`[data-preview="${name}"]`);
    const part = (name) => preview.querySelector(`[data-preview-${name}]`);

    const title = field('title');
    const description = field('description');
    const category = field('category');
    const deadline = field('deadline');
    const image = field('image');
    const removeImage = field('remove-image');
    const cover = part('cover');
    const coverImg = part('img');
    const coverEmoji = part('emoji');
    const originalImage = coverImg.getAttribute('src');
    let uploadedImage = null;

    const showImage = (src) => {
        if (src) {
            coverImg.src = src;
            coverImg.hidden = false;
            coverEmoji.hidden = true;
        } else {
            coverImg.hidden = true;
            coverEmoji.hidden = false;
        }
    };

    const updateText = () => {
        part('title').textContent = title.value.trim() || 'Your project title';
        const text = description.value.trim();
        part('description').textContent = text
            ? (text.length > 140 ? text.slice(0, 140) + '…' : text)
            : 'Your description appears here.';
    };

    const updateCategory = () => {
        const option = category.selectedOptions[0];
        if (!option) {
            return;
        }
        cover.className = cover.className.replace(/sp-cat-\S+/g, '').trim() + ' ' + option.dataset.css;
        coverEmoji.textContent = option.dataset.emoji;
        part('category').textContent = option.textContent.replace(option.dataset.emoji, '').trim();
    };

    const updateDeadline = () => {
        const target = part('deadline');
        if (!deadline.value) {
            target.textContent = 'Choose a deadline';
            return;
        }
        const today = new Date();
        today.setHours(0, 0, 0, 0);
        const days = Math.round((new Date(deadline.value + 'T00:00:00') - today) / 86400000);
        target.textContent = days < 0 ? 'Deadline passed' : days === 0 ? 'Last day' : days === 1 ? '1 day left' : `${days} days left`;
        target.classList.toggle('text-deadline-soon', days >= 0 && days <= 7);
        target.classList.toggle('fw-semibold', days >= 0 && days <= 7);
    };

    const updateSkills = () => {
        const checked = [...form.querySelectorAll('input[name="SelectedSkillIds"]:checked')];
        const box = part('skills');
        box.replaceChildren(...checked.map((input) => {
            const chip = document.createElement('span');
            chip.className = 'badge rounded-pill border me-1 mb-1 text-bg-light';
            chip.textContent = input.dataset.skillName;
            return chip;
        }));
        part('skill-count').textContent = checked.length;
    };

    const updateImage = () => {
        const file = image.files && image.files[0];
        if (file && file.type.startsWith('image/')) {
            const reader = new FileReader();
            reader.onload = () => {
                uploadedImage = reader.result;
                showImage(uploadedImage);
            };
            reader.readAsDataURL(file);
            return;
        }
        uploadedImage = null;
        showImage(removeImage && removeImage.checked ? null : originalImage);
    };

    title.addEventListener('input', updateText);
    description.addEventListener('input', updateText);
    category.addEventListener('change', updateCategory);
    deadline.addEventListener('input', updateDeadline);
    deadline.addEventListener('change', updateDeadline);
    image.addEventListener('change', updateImage);
    if (removeImage) {
        removeImage.addEventListener('change', () => showImage(uploadedImage || (removeImage.checked ? null : originalImage)));
    }
    form.querySelectorAll('input[name="SelectedSkillIds"]').forEach((input) => input.addEventListener('change', updateSkills));

    updateText();
    updateCategory();
    updateDeadline();
})();

// Hours slider, number field and quick buttons on the pledge form stay in sync
(() => {
    const range = document.querySelector('[data-hours-range]');
    const input = document.querySelector('[data-hours-input]');
    if (!range || !input) {
        return;
    }

    const set = (value) => {
        const hours = Math.min(200, Math.max(1, Number(value) || 1));
        range.value = hours;
        input.value = hours;
    };

    range.addEventListener('input', () => { input.value = range.value; });
    input.addEventListener('input', () => {
        if (input.value !== '') {
            range.value = Math.min(200, Math.max(1, Number(input.value)));
        }
    });
    input.addEventListener('change', () => set(input.value));
    document.querySelectorAll('[data-hours-preset]').forEach((button) => {
        button.addEventListener('click', () => set(button.dataset.hoursPreset));
    });
})();

// Pop-up messages ("toasts") after an action: show, then hide on their own
document.querySelectorAll('.toast[data-sp-toast]').forEach((element) => {
    if (window.bootstrap) {
        window.bootstrap.Toast.getOrCreateInstance(element, { delay: 4500 }).show();
    }
});
