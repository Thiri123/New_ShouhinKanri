// ==================================
// INPUT CHECKS FOR THE ITEM IMPORT TABLE CELLS
// (ItemImport/CatalogItemCheck, ProductSkuDetails, SkuPricingDetails)
//
// The table needs the attribute data-sku-check. Put data-check on a text box in it:
//   data-check="jan"      JANCD: half-width digits only, 8 or 13 digits
//   data-check="code"     競技コード / 分類コード: half-width letters and digits only
//   data-check="hankaku"  社内品番: half-width characters only
//   data-check="date"     a real date from 1900-01-01 to 9999-12-31
//   data-check="price"    yen amount: digits only, shown with commas (1,000,000)
//   data-check="rate"     %: 0 to 100, up to 1 decimal place
// Byte limits (data-max-bytes) are stopped while typing by byte-limit.js;
// here they are checked again for values that were already too long when loaded.
//
// Full-width digits / letters typed with the Japanese IME are changed to half-width.
// A box with an error gets a red frame; its message is shown under the box on
// hover / focus. The messages come from <script id="skuCellMessages"> (_SkuCellMessages.cshtml).
//
// Rows added by script (e.g. CatalogItemCheck after 検索): call
//   SkuCellCheck.markAll(table)      -> marks values that are already wrong, adds commas to prices
// Before saving / importing, call:
//   SkuCellCheck.validateAll(table)  -> true if there are no errors (focuses the first error)
//   SkuCellCheck.number(input)       -> the value without commas as a number (or null)
// ==================================
(() => {
    const SELECTOR = "input[data-check], input[data-max-bytes]";
    const CELLS = "[data-sku-check] input[data-check], [data-sku-check] input[data-max-bytes]";
    const PRICE_MAX_DIGITS = 10;   // 9,999,999,999 yen
    const msgs = (() => {
        try { return JSON.parse(document.getElementById("skuCellMessages")?.textContent || "{}"); }
        catch { return {}; }
    })();

    // ---------- helpers ----------

    // Full-width ASCII (０-９, Ａ-Ｚ, ．, －...) -> half-width; full-width space -> space
    function toHalfWidth(text) {
        return text
            .replace(/[\uff01-\uff5e]/g, ch => String.fromCharCode(ch.charCodeAt(0) - 0xfee0))
            .replace(/\u3000/g, " ");
    }

    function charBytes(ch) {
        const code = ch.codePointAt(0);
        if (code <= 0x7f) return 1;
        if (code >= 0xff61 && code <= 0xff9f) return 1;
        return 2;
    }

    function byteLength(text) {
        let total = 0;
        for (const ch of text) total += charBytes(ch);
        return total;
    }

    function withCommas(digits) {
        return digits.replace(/\B(?=(\d{3})+(?!\d))/g, ",");
    }

    function format(template, value) {
        return (template || "").replace("{0}", value);
    }

    // Change the value and keep the caret after the same number of "kept" characters
    function replaceValue(el, newValue, keep) {
        if (el.value === newValue) return;
        const caret = el.selectionStart ?? el.value.length;
        const keptBefore = [...el.value.slice(0, caret)].filter(keep).length;
        el.value = newValue;

        let pos = 0, count = 0;
        while (pos < newValue.length && count < keptBefore) {
            if (keep(newValue[pos])) count++;
            pos++;
        }
        try { el.setSelectionRange(pos, pos); } catch { /* not a text box */ }
    }

    // ---------- clean up while typing ----------

    const cleaners = {
        price(el) {
            let digits = toHalfWidth(el.value).replace(/\D/g, "").replace(/^0+(?=\d)/, "");
            digits = digits.slice(0, PRICE_MAX_DIGITS);
            replaceValue(el, withCommas(digits), ch => /\d/.test(ch));
        },
        rate(el) {
            let text = toHalfWidth(el.value).replace(/[^\d.]/g, "");
            const dot = text.indexOf(".");
            if (dot >= 0) text = text.slice(0, dot + 1) + text.slice(dot + 1).replace(/\./g, "");
            let [whole, decimal] = text.split(".");
            whole = whole.slice(0, 3);
            text = decimal === undefined ? whole : `${whole}.${decimal.slice(0, 1)}`;
            replaceValue(el, text, ch => /[\d.]/.test(ch));
        },
        jan(el) {
            replaceValue(el, toHalfWidth(el.value).replace(/\D/g, "").slice(0, 13), ch => /\d/.test(ch));
        },
        code(el) {
            replaceValue(el, toHalfWidth(el.value).replace(/[^0-9A-Za-z]/g, ""), ch => /[0-9A-Za-z]/.test(ch));
        },
        hankaku(el) {
            // Change full-width ASCII only; other characters stay so the error can be shown
            replaceValue(el, toHalfWidth(el.value), () => true);
        }
    };

    function clean(el) {
        const fn = cleaners[el.dataset.check];
        if (fn) fn(el);
    }

    // ---------- checks (an error message, or "" when fine) ----------

    function errorOf(el) {
        const value = el.value.trim();
        const type = el.dataset.check;

        if (type === "date") {
            if (el.validity.badInput) return msgs.date;
            if (value && (value < "1900-01-01" || value > "9999-12-31")) return msgs.date;
            return "";
        }

        if (!value) return "";

        const max = parseInt(el.dataset.maxBytes, 10);
        if (max > 0 && byteLength(el.value) > max) return format(msgs.bytes, max);

        switch (type) {
            case "jan":
                if (!/^\d+$/.test(value)) return msgs.digits;
                if (value.length !== 8 && value.length !== 13) return msgs.jan;
                break;
            case "code": {
                if (!/^[0-9A-Za-z]+$/.test(value)) return msgs.alnum;
                const len = parseInt(el.getAttribute("maxlength"), 10);
                if (len > 0 && value.length > len) return format(msgs.length, len);
                break;
            }
            case "hankaku":
                if (!/^[\x20-\x7e]+$/.test(value)) return msgs.hankaku;
                break;
            case "price":
                if (!/^\d{1,3}(,\d{3})*$/.test(value)) return msgs.price;
                break;
            case "rate": {
                if (!/^\d+(\.\d)?$/.test(value)) return msgs.rate;
                if (parseFloat(value) > 100) return msgs.rate;
                break;
            }
        }
        return "";
    }

    // ---------- show the error ----------

    let tip = null;

    function showTip(el) {
        const text = el.dataset.error;
        if (!text) return hideTip();
        if (!tip) {
            tip = document.createElement("div");
            tip.className = "sku-cell-tip";
            tip.id = "skuCellTip";
            tip.setAttribute("role", "alert");
            document.body.appendChild(tip);
        }
        tip.textContent = text;
        tip.hidden = false;

        const box = el.getBoundingClientRect();
        const left = Math.max(4, Math.min(box.left, window.innerWidth - tip.offsetWidth - 4));
        let top = box.bottom + 6;
        // No room under the box: show it above
        if (top + tip.offsetHeight > window.innerHeight - 4) top = box.top - tip.offsetHeight - 6;
        tip.style.left = `${left}px`;
        tip.style.top = `${top}px`;
        tip.classList.toggle("sku-cell-tip-above", top < box.top);
    }

    function hideTip() {
        if (tip) tip.hidden = true;
    }

    function check(el) {
        const message = errorOf(el) || "";
        el.classList.toggle("sku-cell-invalid", !!message);
        if (message) {
            el.dataset.error = message;
            el.setAttribute("aria-invalid", "true");
            el.setAttribute("aria-errormessage", "skuCellTip");
        } else {
            delete el.dataset.error;
            el.removeAttribute("aria-invalid");
            el.removeAttribute("aria-errormessage");
        }
        if (document.activeElement === el) showTip(el);
        return !message;
    }

    // ---------- events ----------

    const inTable = el => el.matches && el.matches(SELECTOR) && el.closest("[data-sku-check]");

    document.addEventListener("input", event => {
        const el = event.target;
        if (!inTable(el) || event.isComposing) return;
        clean(el);
        // Already marked: clear the error as soon as it is fixed
        if (el.dataset.error) check(el);
    });

    document.addEventListener("compositionend", event => {
        const el = event.target;
        if (!inTable(el)) return;
        clean(el);
        if (el.dataset.error) check(el);
    });

    document.addEventListener("change", event => {
        if (inTable(event.target)) check(event.target);
    });

    document.addEventListener("focusout", event => {
        if (!inTable(event.target)) return;
        const el = event.target;
        // "12." -> "12"
        if (el.dataset.check === "rate" && el.value.endsWith(".")) el.value = el.value.slice(0, -1);
        check(el);
        hideTip();
    });

    document.addEventListener("focusin", event => {
        if (inTable(event.target)) showTip(event.target);
    });

    document.addEventListener("mouseover", event => {
        const el = event.target;
        if (inTable(el) && el.dataset.error) showTip(el);
    });

    document.addEventListener("mouseout", event => {
        const el = event.target;
        if (inTable(el) && document.activeElement !== el) hideTip();
    });

    // The table scrolls: move the message with the focused box
    document.addEventListener("scroll", () => {
        const el = document.activeElement;
        if (el && inTable(el) && el.dataset.error) showTip(el); else hideTip();
    }, true);

    // ---------- public ----------

    function validateAll(root) {
        let first = null;
        (root || document).querySelectorAll(CELLS)
            .forEach(el => {
                if (!check(el) && !first) first = el;
            });
        if (first) first.focus();
        return !first;
    }

    // Mark values that are already wrong (no focus change)
    function markAll(root) {
        const scope = root || document;
        scope.querySelectorAll(CELLS).forEach(el => {
            if (el.dataset.check === "price") clean(el);
            if (el.value) check(el);
        });
    }

    function number(el) {
        const text = (el.value || "").replace(/,/g, "").trim();
        return text === "" ? null : Number(text);
    }

    window.SkuCellCheck = { validateAll, markAll, number };

    // Values loaded from the database: add commas, and mark anything already wrong
    document.addEventListener("DOMContentLoaded", () => markAll(document));
})();
