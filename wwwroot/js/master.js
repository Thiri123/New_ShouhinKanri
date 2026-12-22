
// ---------- Entry form ----------
document.addEventListener("DOMContentLoaded", function () {

    const form = document.querySelector(
        "form[data-no-enter-submit]"
    );

    if (!form) return;

    const codeInput = document.getElementById("entryCode");  

    const codeMessage = form.querySelector(
        '[data-valmsg-for="Entry.Code"]'
    );

    const nameInput = document.getElementById("entryName");

    if (nameInput && nameInput.value) {
        nameInput.focus();

        const endPosition = nameInput.value.length;
        nameInput.setSelectionRange(endPosition, endPosition);
    }

    // ---------- Duplicate Code validation ----------
    let checkTimer;
    let checkRequest;
    let allowSubmitOnce = false;

    const checkUrl = form.dataset.checkCodeUrl;
    const masterKey = form.dataset.masterKey;
    const currentCode = form.dataset.currentCode || "";

    const duplicateMessage =
        form.dataset.textDuplicate ||
        "This Code already exists.";

    const failedMessage =
        form.dataset.textCheckFailed ||
        "Unable to verify Code. Please try again.";

    function showCodeError(message) {

        codeInput.setCustomValidity(message);

        if (codeMessage) {
            codeMessage.textContent = message;
            codeMessage.classList.add("field-validation-error");
            codeMessage.classList.remove("field-validation-valid");
        }
    }

    function clearCodeError() {

        codeInput.setCustomValidity("");

        if (codeMessage) {
            codeMessage.textContent = "";
            codeMessage.classList.remove("field-validation-error");
            codeMessage.classList.add("field-validation-valid");
        }
    }

    async function checkDuplicate() {

        const code = codeInput.value.trim();

        if (checkRequest) {
            checkRequest.abort();
            checkRequest = null;
        }

        if (!code) {
            clearCodeError();
            return true;
        }

        const controller = new AbortController();
        checkRequest = controller;

        const url = new URL(checkUrl, window.location.origin);

        url.searchParams.set("key", masterKey);
        url.searchParams.set("code", code);

        if (currentCode) {
            url.searchParams.set("currentCode", currentCode);
        }

        try {

            const response = await fetch(url, {
                signal: controller.signal
            });

            if (!response.ok) {
                throw new Error("Code check failed");
            }

            const data = await response.json();

            if (controller.signal.aborted) return false;

            if (data.exists) {
                showCodeError(duplicateMessage);
                return false;
            }

            clearCodeError();
            return true;

        } catch (error) {

            if (error.name === "AbortError") {
                return false;
            }

            showCodeError(failedMessage);
            return false;

        } finally {

            if (checkRequest === controller) {
                checkRequest = null;
            }
        }
    }

    // Check while typing
    if (codeInput && !codeInput.readOnly) {

        codeInput.addEventListener("input", function () {

            clearTimeout(checkTimer);

            clearCodeError();

            if (checkRequest) {
                checkRequest.abort();
                checkRequest = null;
            }

            if (!codeInput.value.trim()) return;

            checkTimer = setTimeout(function () {
                checkDuplicate();
            }, 300);
        });

        // Check when leaving Code field
        codeInput.addEventListener("blur", function () {

            clearTimeout(checkTimer);

            if (codeInput.value.trim()) {
                checkDuplicate();
            }
        });
    }


    // ---------- Prevent Save if validation fails ----------
    form.addEventListener("submit", async function (event) {

        if (allowSubmitOnce) {
            allowSubmitOnce = false;
            return;
        }

        event.preventDefault();

        clearTimeout(checkTimer);

        // Show jQuery validation labels
        if (window.jQuery && jQuery.fn.validate) {
            if (!jQuery(form).valid()) {
                return;
            }
        }

        // Check Duplicate Code
        if (codeInput && !codeInput.readOnly) {

            const isValid = await checkDuplicate();

            if (!isValid) {
                codeInput.focus();
                return;
            }
        }

        allowSubmitOnce = true;
        form.requestSubmit();
    });



    // ---------- Enter key navigation ----------
    form.addEventListener("keydown", async function (e) {

        if (e.key !== "Enter") return;

        if (e.target.matches("button, a")) return;

        // Stop normal form submission
        e.preventDefault();

        // Get focusable elements
        const elements = Array.from(
            form.querySelectorAll(
                "input:not([type='hidden']):not([readonly]):not([disabled]), select, textarea, button[type='submit'], a.btn"
            )
        ).filter(function (el) {
            return el.offsetParent !== null && el.tabIndex >= 0;
        });

        const currentIndex = elements.indexOf(e.target);

        if (currentIndex === -1) return;

        // Validate only the current field
        if (window.jQuery && jQuery.fn.validate) {

            const validator = jQuery(form).validate();

            if (!validator.element(e.target)) {
                return;
            }

        } else if (!e.target.checkValidity()) {

            return;
        }

        // Check Duplicate Code only when leaving Code field
        if (
            codeInput &&
            e.target === codeInput &&
            !codeInput.readOnly &&
            codeInput.value.trim()
        ) {

            clearTimeout(checkTimer);

            const isValid = await checkDuplicate();

            if (!isValid) {
                codeInput.focus();
                return;
            }
        }

        // Move to next field
        const nextElement = elements[currentIndex + 1];

        if (nextElement) {
            nextElement.focus();
        }

    }, true);

});
