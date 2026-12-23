(function ($) {
    "use strict";

    // 1. Automatically clear validation message whenever any input, textarea, or select gets a value
    $(document).on("input change", "input, textarea, select", function () {
        const $field = $(this);
        const fieldName = $field.attr("name") || this.id;

        if (!fieldName) {
            return;
        }

        if ($field.val() !== null && $field.val().toString().trim() !== "") {
            window.clearFieldError(fieldName);
        }
    });

    // 2. Helper: Show validation error message on a specific field
    window.showFieldError = function (fieldName, message) {
        const $errorSpan = $(`span[data-valmsg-for="${fieldName}"]`);
        $errorSpan
            .text(message)
            .removeClass("field-validation-valid")
            .addClass("field-validation-error");
    };

    // 3. Helper: Clear validation error message on a specific field
    window.clearFieldError = function (fieldName) {
        const $errorSpan = $(`span[data-valmsg-for="${fieldName}"]`);
        $errorSpan
            .text("")
            .removeClass("field-validation-error")
            .addClass("field-validation-valid");
    };

    // 4. Helper: Validate a list of required fields at once
    // Usage: validateRequiredFields([{ selector: "#BrandCD", message: "Brand Code is required." }])
    window.validateRequiredFields = function (rules) {
        let isValid = true;

        rules.forEach(function (rule) {
            const $field = $(rule.selector);
            const fieldName = rule.fieldName || $field.attr("name") || $field.attr("id");
            const value = ($field.val() || "").toString().trim();

            window.clearFieldError(fieldName);

            if (!value) {
                window.showFieldError(fieldName, rule.message);
                isValid = false;
            }
        });

        return isValid;
    };
})(jQuery);
