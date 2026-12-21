// ==================================
// BYTE LIMIT for text boxes: <input data-max-bytes="40">
//
// The database columns are varchar, which count bytes, not characters
// (Shift_JIS: half-width = 1 byte, full-width / Japanese = 2 bytes).
// maxlength only counts characters, so "100" would still let 100 Japanese
// characters (200 bytes) through. This stops typing, pasting and IME input
// at the column's real size. The server checks the same limit again.
//
// Loaded on every page (Views/Shared/_Layout.cshtml).
// ==================================
(() => {
    // Bytes one character takes in a varchar (Shift_JIS) column
    function charBytes(ch) {
        const code = ch.codePointAt(0);
        if (code <= 0x7f) return 1;                       // ASCII
        if (code >= 0xff61 && code <= 0xff9f) return 1;   // half-width katakana (ｱｲｳ)
        return 2;                                         // full-width, kanji, etc.
    }

    function byteLength(text) {
        let total = 0;
        for (const ch of text) total += charBytes(ch);
        return total;
    }

    function maxBytes(el) {
        return parseInt(el.dataset.maxBytes, 10);
    }

    // Keep the text that was there, and only as much of the new text as fits.
    // (Cutting the end instead would delete existing text when pasting in the middle.)
    function enforce(el) {
        const max = maxBytes(el);
        if (!(max > 0)) return;

        const now = el.value;
        if (byteLength(now) <= max) {
            el.dataset.lastValue = now;
            return;
        }

        const before = el.dataset.lastValue ?? "";

        // Same start and end as before -> the part in between was just typed / pasted
        let start = 0;
        while (start < before.length && start < now.length && before[start] === now[start]) start++;
        let end = 0;
        while (end < before.length - start && end < now.length - start &&
               before[before.length - 1 - end] === now[now.length - 1 - end]) end++;

        const head = now.slice(0, start);
        const tail = now.slice(now.length - end);
        const inserted = now.slice(start, now.length - end);

        let room = max - byteLength(head + tail);
        let kept = "";
        for (const ch of inserted) {
            const size = charBytes(ch);
            if (size > room) break;
            kept += ch;
            room -= size;
        }

        let value = head + kept + tail;
        // The old text alone was already too long (e.g. loaded from the database): cut the end
        while (byteLength(value) > max) value = [...value].slice(0, -1).join("");

        el.value = value;
        el.dataset.lastValue = value;

        const caret = Math.min(head.length + kept.length, value.length);
        try { el.setSelectionRange(caret, caret); } catch { /* not supported by this input type */ }
    }

    const selector = "input[data-max-bytes], textarea[data-max-bytes]";

    // Remember the value before each change
    document.addEventListener("focusin", event => {
        const el = event.target;
        if (el.matches && el.matches(selector)) el.dataset.lastValue = el.value;
    });

    document.addEventListener("input", event => {
        const el = event.target;
        if (!el.matches || !el.matches(selector)) return;
        // Japanese IME: wait until the text is confirmed (compositionend)
        if (event.isComposing) return;
        enforce(el);
    });

    document.addEventListener("compositionend", event => {
        const el = event.target;
        if (el.matches && el.matches(selector)) enforce(el);
    });
})();
