document.addEventListener("submit", function (event) {
    const form = event.target.closest("form.js-confirm");

    if (!form) {
        return;
    }

    const message = form.dataset.confirmMessage || "Are you sure?";

    if (!window.confirm(message)) {
        event.preventDefault();
    }
});