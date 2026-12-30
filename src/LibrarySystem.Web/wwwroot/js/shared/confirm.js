document.addEventListener("submit", function (event) {
    const form = event.target.closest("form.js-confirm");

    if (!form) {
        return;
    }

    const message = form.dataset.confirmMessage;

    if (!message) {
        event.preventDefault();
        return;
    }

    if (!window.confirm(message)) {
        event.preventDefault();
    }
});