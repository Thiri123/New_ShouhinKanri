// Supplier search popup (Views/Shared/_SupplierSearchModal.cshtml)
//  - A button with data-supplier-search="C" (Capital) or "T" (Tennic) opens it;
//    data-target-code / data-target-name say which inputs to fill
//  - Live search on supplier code or name
//  - Choose a row (radio) and click 確定, or double-click a row
(() => {
    const modalEl = document.getElementById("supplierSearchModal");
    if (!modalEl || !window.bootstrap) return;

    const modal = bootstrap.Modal.getOrCreateInstance(modalEl);
    const titleEl = document.getElementById("supplierSearchTitle");
    const keywordInput = document.getElementById("supplierSearchKeyword");
    const tbody = document.getElementById("supplierSearchResults");
    const countEl = document.getElementById("supplierSearchCount");
    const okBtn = document.getElementById("supplierSearchOk");
    const url = modalEl.dataset.url;
    const text = {
        empty: modalEl.dataset.textEmpty,
        error: modalEl.dataset.textError,
        loading: modalEl.dataset.textLoading
    };

    let type = "C";       // C = Capital (M_Supplier_C), T = Tennic (M_Supplier_T)
    let targets = null;   // { code, name } inputs of the page that opened the popup
    let selected = null;  // { supplierCd, supplierName }
    let timer;
    let request;

    // ---------- Open ----------
    document.addEventListener("click", event => {
        const btn = event.target.closest("[data-supplier-search]");
        if (!btn) return;

        type = btn.dataset.supplierSearch === "T" ? "T" : "C";
        titleEl.textContent = type === "T" ? modalEl.dataset.titleT : modalEl.dataset.titleC;
        targets = {
            code: btn.dataset.targetCode ? document.querySelector(btn.dataset.targetCode) : null,
            name: btn.dataset.targetName ? document.querySelector(btn.dataset.targetName) : null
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
            const query = `type=${type}&keyword=${encodeURIComponent(keywordInput.value.trim())}`;
            const res = await fetch(`${url}?${query}`,
                { signal: request.signal, headers: { "Accept": "application/json" } });
            if (!res.ok) throw new Error(res.status);
            render(await res.json());
        } catch (err) {
            if (err.name === "AbortError") return;
            showMessage(text.error, true);
        }
    }

    function render(suppliers) {
        tbody.innerHTML = "";
        countEl.textContent = suppliers.length ? `${suppliers.length}` : "";

        if (!suppliers.length) {
            showMessage(text.empty);
            return;
        }

        suppliers.forEach((s, i) => {
            const tr = document.createElement("tr");
            const id = `supplierPick${i}`;

            const tdRadio = document.createElement("td");
            tdRadio.className = "brand-col-radio";
            const radio = document.createElement("input");
            radio.type = "radio";
            radio.name = "supplierPick";
            radio.id = id;
            radio.className = "form-check-input";
            tdRadio.appendChild(radio);

            const tdCode = document.createElement("td");
            tdCode.className = "brand-col-code";
            const label = document.createElement("label");
            label.htmlFor = id;
            label.textContent = s.supplierCd;
            tdCode.appendChild(label);

            const tdName = document.createElement("td");
            tdName.textContent = s.supplierName ?? "";

            tr.append(tdRadio, tdCode, tdName);

            // Click anywhere on the row selects it; double-click selects and applies
            tr.addEventListener("click", () => {
                radio.checked = true;
                select(tr, s);
            });
            tr.addEventListener("dblclick", () => {
                radio.checked = true;
                select(tr, s);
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
    function select(tr, supplier) {
        tbody.querySelectorAll("tr.is-selected").forEach(r => r.classList.remove("is-selected"));
        tr.classList.add("is-selected");
        selected = supplier;
        okBtn.disabled = false;
    }

    function apply() {
        if (!selected || !targets) return;

        setValue(targets.code, selected.supplierCd);
        setValue(targets.name, selected.supplierName ?? "");
        modal.hide();
    }

    function setValue(el, value) {
        if (!el) return;
        el.value = value;
        el.removeAttribute("title");   // a new value: ellipsis-title.js sets a fresh tooltip if it is cut
        el.dispatchEvent(new Event("change", { bubbles: true }));
    }

    okBtn.addEventListener("click", apply);
})();
