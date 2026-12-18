// Success popup (Views/Shared/_MessageModal.cshtml)
//  - Opens on page load when the controller set TempData["Message"]
//  - From other scripts: showSuccessMessage("text")
(() => {
    const modalEl = document.getElementById("messageModal");
    if (!modalEl || !window.bootstrap) return;

    const modal = bootstrap.Modal.getOrCreateInstance(modalEl);
    const messageEl = document.getElementById("messageModalMessage");
    const okBtn = document.getElementById("messageModalOk");

    window.showSuccessMessage = text => {
        messageEl.textContent = text;

        // If another popup is still open or closing (e.g. Form Access), wait until it is gone:
        // two Bootstrap modals at once leave the page grey / unscrollable
        const other = [...document.querySelectorAll(".modal.show")].find(m => m !== modalEl);
        if (other) {
            other.addEventListener("hidden.bs.modal", () => modal.show(), { once: true });
        } else {
            modal.show();
        }
    };

    modalEl.addEventListener("shown.bs.modal", () => okBtn.focus());

    const initial = modalEl.dataset.message;
    if (initial) window.showSuccessMessage(initial);
})();
