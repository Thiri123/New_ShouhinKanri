// Lookup popup (Views/Shared/_LookupSearchModal.cshtml): 年度 / シーズン / 競技 / 分類
//  - A button with data-lookup-search="year" | "season" | "sport" | "segment" opens it;
//    data-target-code / data-target-name say which inputs to fill
//  - Live search on code or name (deleted rows are not listed)
//  - Choose a row (radio) and click 確定, or double-click a row
(() => {
    const modalEl = document.getElementById("lookupSearchModal");
    if (!modalEl || !window.bootstrap) return;

    const modal = bootstrap.Modal.getOrCreateInstance(modalEl);
    const titleEl = document.getElementById("lookupSearchTitle");
    const keywordInput = document.getElementById("lookupSearchKeyword");
    const tbody = document.getElementById("lookupSearchResults");
    const countEl = document.getElementById("lookupSearchCount");
    const okBtn = document.getElementById("lookupSearchOk");
    const url = modalEl.dataset.url;
    const text = {
        empty: modalEl.dataset.textEmpty,
        error: modalEl.dataset.textError,
        loading: modalEl.dataset.textLoading
    };

    const titles = {
        year: modalEl.dataset.titleYear,
        season: modalEl.dataset.titleSeason,
        sport: modalEl.dataset.titleSport,
        segment: modalEl.dataset.titleSegment
    };

    let type = "year";    // year | season | sport | segment
    let targets = null;   // { code, name } inputs of the page that opened the popup
    let selected = null;  // { code, name }
    let timer;
    let request;

    // ---------- Open ----------
    document.addEventListener("click", event => {
        const btn = event.target.closest("[data-lookup-search]");
        if (!btn) return;

        type = titles[btn.dataset.lookupSearch] !== undefined ? btn.dataset.lookupSearch : "year";
        titleEl.textContent = titles[type];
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

    function render(items) {
        tbody.innerHTML = "";
        countEl.textContent = items.length ? `${items.length}` : "";

        if (!items.length) {
            showMessage(text.empty);
            return;
        }

        items.forEach((s, i) => {
            const tr = document.createElement("tr");
            const id = `lookupPick${i}`;

            const tdRadio = document.createElement("td");
            tdRadio.className = "brand-col-radio";
            const radio = document.createElement("input");
            radio.type = "radio";
            radio.name = "lookupPick";
            radio.id = id;
            radio.className = "form-check-input";
            tdRadio.appendChild(radio);

            const tdCode = document.createElement("td");
            tdCode.className = "brand-col-code";
            const label = document.createElement("label");
            label.htmlFor = id;
            label.textContent = s.code;
            tdCode.appendChild(label);

            const tdName = document.createElement("td");
            tdName.textContent = s.name ?? "";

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
    function select(tr, item) {
        tbody.querySelectorAll("tr.is-selected").forEach(r => r.classList.remove("is-selected"));
        tr.classList.add("is-selected");
        selected = item;
        okBtn.disabled = false;
    }

    function apply() {
        if (!selected || !targets) return;

        setValue(targets.code, selected.code);
        setValue(targets.name, selected.name ?? "");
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
