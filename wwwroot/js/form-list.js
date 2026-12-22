
// ==================================
// FORM LIST - ENTRY FORM
// File: wwwroot/js/form-list.js
// ==================================

document.addEventListener("DOMContentLoaded", function () {

    // Only Form List entry form
    const form = document.querySelector(
        "form[data-form-list-entry]"
    );

    if (!form) return;

    // ---------- Input elements ----------
    const formIdInput = document.getElementById("Entry_FormId");
    const formNameInput = document.getElementById("Entry_FormName");
    const displayNameInput = document.getElementById("Entry_DisplayName");
    const pathInput = document.getElementById("Entry_Path");

    if (
        !formIdInput ||
        !formNameInput ||
        !displayNameInput ||
        !pathInput
    ) {
        return;
    }

    const formIdMessage = form.querySelector(
        '[data-valmsg-for="Entry.FormId"]'
    );

    const checkUrl = form.dataset.checkFormIdUrl;

    const duplicateMessage =
        form.dataset.textDuplicate ||
        "This Form ID already exists. Please enter a different Form ID.";

    const failedMessage =
        form.dataset.textCheckFailed ||
        "Unable to verify Form ID. Please try again.";

    let allowSubmitOnce = false;
    let isProcessing = false;

    // ---------- Edit: Focus at end of Form Name ----------
    if (formNameInput.value) {
        formNameInput.focus();

        const endPosition = formNameInput.value.length;
        formNameInput.setSelectionRange(endPosition, endPosition);
    }

    // ---------- Form ID error ----------
    function showFormIdError(message) {

        formIdInput.setCustomValidity(message);

        if (formIdMessage) {
            formIdMessage.textContent = message;
            formIdMessage.classList.add("field-validation-error");
            formIdMessage.classList.remove("field-validation-valid");
        }
    }

    function clearFormIdError() {

        formIdInput.setCustomValidity("");

        if (formIdMessage) {
            formIdMessage.textContent = "";
            formIdMessage.classList.remove("field-validation-error");
            formIdMessage.classList.add("field-validation-valid");
        }
    }

    // Clear old error when Form ID changes.
    // Duplicate checking is NOT performed while typing.
    if (!formIdInput.readOnly) {
        formIdInput.addEventListener("input", clearFormIdError);
    }

    // ---------- Duplicate Form ID validation ----------
    async function checkDuplicateFormId() {

        const formId = formIdInput.value.trim();

        if (!formId) {
            clearFormIdError();
            return false;
        }

        if (!checkUrl) {
            showFormIdError(failedMessage);
            return false;
        }

        clearFormIdError();

        try {

            const url = new URL(checkUrl, window.location.origin);
            url.searchParams.set("formId", formId);

            const response = await fetch(url, {
                headers: {
                    "Accept": "application/json"
                }
            });

            if (!response.ok) {
                throw new Error("Form ID check failed");
            }

            const data = await response.json();

            if (data.exists) {
                showFormIdError(duplicateMessage);
                return false;
            }

            clearFormIdError();
            return true;

        } catch (error) {

            showFormIdError(failedMessage);
            return false;
        }
    }

    // ---------- Field validation ----------
    function validateCurrentField(element) {

        if (window.jQuery && jQuery.fn.validate) {

            const validator = jQuery(form).validate();

            return validator.element(element);
        }

        if (!element.checkValidity()) {
            element.reportValidity();
            return false;
        }

        return true;
    }

    // ---------- Enter key navigation ----------
    form.addEventListener("keydown", async function (e) {

        if (e.key !== "Enter") return;

        if (e.target.matches("button, a")) return;

        // Only handle the four entry fields
        const elements = [
            formIdInput,
            formNameInput,
            displayNameInput,
            pathInput
        ].filter(function (element) {
            return element &&
                !element.readOnly &&
                !element.disabled &&
                element.offsetParent !== null;
        });

        const currentIndex = elements.indexOf(e.target);

        if (currentIndex === -1) return;

        // Stop normal Enter submission
        e.preventDefault();

        if (isProcessing) return;

        isProcessing = true;

        try {

            // Validate current field first
            if (!validateCurrentField(e.target)) {
                return;
            }

            // Check duplicate only when Enter is pressed on Form ID
            if (
                e.target === formIdInput &&
                !formIdInput.readOnly
            ) {

                const isValid = await checkDuplicateFormId();

                if (!isValid) {
                    formIdInput.focus();
                    return;
                }
            }

            // Move to next field
            const nextElement = elements[currentIndex + 1];

            if (nextElement) {
                nextElement.focus();
                return;
            }

            // Last field: validate the entire form
            if (window.jQuery && jQuery.fn.validate) {

                if (!jQuery(form).valid()) {

                    const firstInvalid = form.querySelector(
                        ".input-validation-error"
                    );

                    if (firstInvalid) {
                        firstInvalid.focus();
                    }

                    return;
                }

            } else if (!form.checkValidity()) {

                form.reportValidity();
                return;
            }

            // Save after all validations pass
            allowSubmitOnce = true;
            form.requestSubmit();

        } finally {

            isProcessing = false;
        }

    }, true);

    // ---------- Prevent invalid submission ----------
    form.addEventListener("submit", function (e) {

        if (allowSubmitOnce) {
            allowSubmitOnce = false;
            return;
        }

        // Mouse-click Save: keep normal client validation.
        if (window.jQuery && jQuery.fn.validate) {

            if (!jQuery(form).valid()) {
                e.preventDefault();
            }

        } else if (!form.checkValidity()) {

            e.preventDefault();
            form.reportValidity();
        }
    });

});
