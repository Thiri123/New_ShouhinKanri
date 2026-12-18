// Delete confirm dialog (Views/Shared/_ConfirmModal.cshtml)
// Any <form data-confirm="message"> asks first; the form is sent only after "Delete" is clicked.
// Listening on the document also covers rows added later by live search.
(() => {
    const modalEl = document.getElementById("confirmModal");
    if (!modalEl || !window.bootstrap) return;

    const modal = bootstrap.Modal.getOrCreateInstance(modalEl);
    const messageEl = document.getElementById("confirmModalMessage");
    const okBtn = document.getElementById("confirmModalOk");
    let pendingForm = null;

    document.addEventListener("submit", event => {
        const form = event.target;
        const message = form.dataset ? form.dataset.confirm : null;
        if (!message) return;

        event.preventDefault();
        pendingForm = form;
        messageEl.textContent = message;
        modal.show();
    });

    okBtn.addEventListener("click", () => {
        const form = pendingForm;
        pendingForm = null;
        modal.hide();
        // form.submit() does not fire the submit event, so the dialog does not open again
        if (form) form.submit();
    });

    modalEl.addEventListener("shown.bs.modal", () => okBtn.focus());
    modalEl.addEventListener("hidden.bs.modal", () => { pendingForm = null; });
})();
