// Master Data pages (Views/Master/_MasterPage.cshtml)
//  - Live search: the list updates while the user types
//  - Delete: asks first (text from the form's data-confirm)

// ---------- Required fields (Code, Name) ----------
// jquery.validate.unobtrusive shows the red message under the field (same as User Management).
// Trim first so a value of only spaces counts as empty, like the server check.
// Must run before document ready, when unobtrusive sets up the form.
if (window.jQuery && jQuery.validator) {
    jQuery.validator.setDefaults({
        normalizer: value => jQuery.trim(value)
    });
}

(() => {
    const form = document.getElementById("masterSearchForm");
    const input = document.getElementById("masterSearch");
    const results = document.getElementById("masterListResults");
    const errorBox = document.getElementById("masterSearchError");
    const entrySearch = document.getElementById("entrySearch");
    const entryPage = document.getElementById("entryPage");

    // Delete confirm: shared dialog, wwwroot/js/confirm-dialog.js

    if (!form || !input || !results) return;

    // ---------- Live search ----------
    let timer;
    let request;

    async function search() {
        if (request) request.abort();

        const current = new AbortController();
        request = current;

        const keyword = input.value.trim();
        const url = new URL(form.action, window.location.origin);
        url.searchParams.set("search", keyword);
        url.searchParams.set("page", "1");

        try {
            const response = await fetch(url, { signal: current.signal });
            if (!response.ok) throw new Error("Search failed");

            const html = await response.text();
            const doc = new DOMParser().parseFromString(html, "text/html");
            const newResults = doc.getElementById("masterListResults");
            if (!newResults) throw new Error("List not found");

            if (!current.signal.aborted) {
                results.innerHTML = newResults.innerHTML;
                if (errorBox) errorBox.textContent = "";

                // Saving returns to the list the user is looking at
                if (entrySearch) entrySearch.value = keyword;
                if (entryPage) entryPage.value = "1";
            }
        } catch (error) {
            if (error.name !== "AbortError" && !current.signal.aborted && errorBox) {
                errorBox.textContent = errorBox.dataset.textFailed || "Search failed. Please try again.";
            }
        }
    }

    // Search as the user types or clears the search box
    input.addEventListener("input", () => {
        clearTimeout(timer);
        if (request) request.abort();
        timer = setTimeout(search, 300);
    });

    // Search at once on Enter or the search button
    form.addEventListener("submit", event => {
        event.preventDefault();
        clearTimeout(timer);
        search();
    });
})();


document.addEventListener("DOMContentLoaded", function () {

    const form = document.querySelector(
        "form[data-no-enter-submit]"
    );

    if (!form) return;

    // Required fields: whitespace only is not accepted
    const requiredFields = form.querySelectorAll(
        "#entryCode[required], #entryName[required]"
    );

    requiredFields.forEach(function (input) {

        function validateWhitespace() {
            if (input.value.length > 0 && input.value.trim() === "") {
                input.setCustomValidity("Please enter a valid value.");
            } else {
                input.setCustomValidity("");
            }
        }

        input.addEventListener("input", validateWhitespace);
        input.addEventListener("blur", validateWhitespace);

        validateWhitespace();
    });

    // Enter key navigation
    form.addEventListener("keydown", function (e) {

        if (e.key !== "Enter") return;

        // Do not interfere with buttons or links
        if (e.target.matches("button, a")) return;

        const elements = Array.from(
            form.querySelectorAll(
                "input:not([type='hidden']):not([readonly]):not([disabled]), select, textarea, button[type='submit'], a.btn"
            )
        ).filter(function (el) {
            return el.offsetParent !== null && el.tabIndex >= 0;
        });

        const currentIndex = elements.indexOf(e.target);

        if (currentIndex === -1) return;

        e.preventDefault();

        const nextElement = elements[currentIndex + 1];

        if (nextElement) {
            nextElement.focus();
        }
    });

});
