// ==================================
// TOOLTIP FOR CUT-OFF TEXT ("…")
//
// Text that does not fit is cut with "…" by CSS (text-overflow: ellipsis), e.g. the
// cells of the Form List / User Management / Master lists, the popup tiles, and the
// Item Import text boxes (ブランド名 etc.; for a text box its value is shown).
// When the mouse is over such text and it really is cut off, its full text is shown
// as a tooltip (title). Text that fits gets no tooltip, and a title written in the
// page by hand is never replaced.
//
// Works for every page and for lists replaced by live search, because it runs
// when the mouse moves over the text. Loaded in Views/Shared/_Layout.cshtml.
// ==================================
(() => {
    const MAX_LEVELS = 4;   // how far up from the element under the mouse to look

    // The element (itself or a parent) that cuts its text with "…"
    function ellipsisElement(start) {
        let el = start;
        for (let i = 0; el && el !== document.body && i < MAX_LEVELS; i++, el = el.parentElement) {
            if (el.nodeType === 1 && getComputedStyle(el).textOverflow === "ellipsis") return el;
        }
        return null;
    }

    document.addEventListener("mouseover", event => {
        const el = ellipsisElement(event.target);
        if (!el) return;

        // A tooltip written by hand: keep it
        if (el.hasAttribute("title") && !el.dataset.autoTitle) return;

        const isCut = el.scrollWidth > el.clientWidth + 1;
        // A text box: its value (it can change, e.g. ブランド名 filled in by the brand search)
        const isBox = el.tagName === "INPUT" || el.tagName === "TEXTAREA";
        const text = ((isBox ? el.value : el.innerText) || "").trim();

        if (isCut && text) {
            el.title = text;
            el.dataset.autoTitle = "1";
        } else if (el.dataset.autoTitle) {
            // Fits now (e.g. the window got wider): no tooltip
            el.removeAttribute("title");
            delete el.dataset.autoTitle;
        }
    });
})();
