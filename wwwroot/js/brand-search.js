// Brand search popup (Views/Shared/_BrandSearchModal.cshtml)
//  - A button with data-brand-search opens it; data-target-code / -name / -prefix say which inputs to fill
//  - Live search on brand code or name
//  - Choose a row (radio) and click 確定, or double-click a row
(() => {
    const modalEl = document.getElementById("brandSearchModal");
    if (!modalEl || !window.bootstrap) return;

    const modal = bootstrap.Modal.getOrCreateInstance(modalEl);
    const keywordInput = document.getElementById("brandSearchKeyword");
    const tbody = document.getElementById("brandSearchResults");
    const countEl = document.getElementById("brandSearchCount");
    const okBtn = document.getElementById("brandSearchOk");
    const url = modalEl.dataset.url;
    const text = {
        empty: modalEl.dataset.textEmpty,
        error: modalEl.dataset.textError,
        loading: modalEl.dataset.textLoading
    };

    let targets = null;   // { code, name, prefix } inputs of the page that opened the popup
    let selected = null;  // { brandCd, brandName, brandPrefix }
    let timer;
    let request;

    // ---------- Open ----------
    document.addEventListener("click", event => {
        const btn = event.target.closest("[data-brand-search]");
        if (!btn) return;

        targets = {
            code: document.querySelector(btn.dataset.targetCode),
            name: document.querySelector(btn.dataset.targetName),
            prefix: btn.dataset.targetPrefix ? document.querySelector(btn.dataset.targetPrefix) : null
        };
        keywordInput.value = "";
        selected = null;
        okBtn.disabled = true;
        modal.show();
        search();
    });

    modalEl.addEventListener("shown.bs.modal", () => keywordInput.focus());

    // ---------- Search ----------
    keywordInput.addEventListener("input", () => {
        clearTimeout(timer);
        timer = setTimeout(search, 300);
    });

    keywordInput.addEventListener("keydown", event => {
        if (event.key === "Enter") {
            event.preventDefault();
            clearTimeout(timer);
            search();
        }
    });

    async function search() {
        if (request) request.abort();
        request = new AbortController();

        selected = null;
        okBtn.disabled = true;
        showMessage(text.loading);

        try {
            const res = await fetch(`${url}?keyword=${encodeURIComponent(keywordInput.value.trim())}`,
                { signal: request.signal, headers: { "Accept": "application/json" } });
            if (!res.ok) throw new Error(res.status);
            render(await res.json());
        } catch (err) {
            if (err.name === "AbortError") return;
            showMessage(text.error, true);
        }
    }

    function render(brands) {
        tbody.innerHTML = "";
        countEl.textContent = brands.length ? `${brands.length}` : "";

        if (!brands.length) {
            showMessage(text.empty);
            return;
        }

        brands.forEach((b, i) => {
            const tr = document.createElement("tr");
            const id = `brandPick${i}`;

            const tdRadio = document.createElement("td");
            tdRadio.className = "brand-col-radio";
            const radio = document.createElement("input");
            radio.type = "radio";
            radio.name = "brandPick";
            radio.id = id;
            radio.className = "form-check-input";
            tdRadio.appendChild(radio);

            const tdCode = document.createElement("td");
            tdCode.className = "brand-col-code";
            const label = document.createElement("label");
            label.htmlFor = id;
            label.textContent = b.brandCd;
            tdCode.appendChild(label);

            const tdName = document.createElement("td");
            tdName.textContent = b.brandName ?? "";

            tr.append(tdRadio, tdCode, tdName);

            // Click anywhere on the row selects it; double-click selects and applies
            tr.addEventListener("click", () => {
                radio.checked = true;
                select(tr, b);
            });
            tr.addEventListener("dblclick", () => {
                radio.checked = true;
                select(tr, b);
                apply();
            });

            tbody.appendChild(tr);
        });
    }

    function showMessage(message, isError) {
        tbody.innerHTML = "";
        const tr = document.createElement("tr");
        const td = document.createElement("td");
        td.colSpan = 3;
        td.className = "brand-search-message" + (isError ? " is-error" : "");
        td.textContent = message;
        tr.appendChild(td);
        tbody.appendChild(tr);
        if (isError || message !== text.loading) countEl.textContent = "";
    }

    // ---------- Select / apply ----------
    function select(tr, brand) {
        tbody.querySelectorAll("tr.is-selected").forEach(r => r.classList.remove("is-selected"));
        tr.classList.add("is-selected");
        selected = brand;
        okBtn.disabled = false;
    }

    function apply() {
        if (!selected || !targets) return;

        setValue(targets.code, selected.brandCd);
        setValue(targets.name, selected.brandName ?? "");
        setValue(targets.prefix, selected.brandPrefix ?? "");
        modal.hide();
    }

    // Works for inputs and for a <label>/<span> (CatalogItemCheck keeps BrandPrefix in a label)
    function setValue(el, value) {
        if (!el) return;
        el.value = value;
        if (!(el instanceof HTMLInputElement || el instanceof HTMLTextAreaElement)) {
            el.textContent = value;
        }
        el.dispatchEvent(new Event("change", { bubbles: true }));
    }

    okBtn.addEventListener("click", apply);
})();
