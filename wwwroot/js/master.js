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

    // ---------- Delete confirm ----------
    // Listening on the document also covers rows added by live search
    document.addEventListener("submit", event => {
        const message = event.target.dataset ? event.target.dataset.confirm : null;
        if (message && !window.confirm(message)) {
            event.preventDefault();
        }
    });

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
