// Maker search popup (Views/Shared/_MakerSearchModal.cshtml), multiple choice
//  - A button with data-maker-search opens it; data-target says which textbox to fill
//  - Live search on maker code or name; checks are kept while searching again
//  - 確定 replaces the textbox with the checked MakerName values, comma separated
(() => {
    const modalEl = document.getElementById("makerSearchModal");
    if (!modalEl || !window.bootstrap) return;

    const modal = bootstrap.Modal.getOrCreateInstance(modalEl);
    const keywordInput = document.getElementById("makerSearchKeyword");
    const tbody = document.getElementById("makerSearchResults");
    const countEl = document.getElementById("makerSearchCount");
    const okBtn = document.getElementById("makerSearchOk");
    const checkAll = document.getElementById("makerCheckAll");
    const url = modalEl.dataset.url;
    const text = {
        empty: modalEl.dataset.textEmpty,
        error: modalEl.dataset.textError,
        loading: modalEl.dataset.textLoading,
        selected: modalEl.dataset.textSelected   // "{0} selected"
    };

    let target = null;            // textbox of the page that opened the popup
    const checked = new Map();    // MakerCd -> MakerName, in the order the user checked them
    let timer;
    let request;

    // ---------- Open ----------
    document.addEventListener("click", event => {
        const btn = event.target.closest("[data-maker-search]");
        if (!btn) return;

        target = document.querySelector(btn.dataset.target);
        keywordInput.value = "";
        checked.clear();
        updateFooter();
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

    function render(makers) {
        tbody.innerHTML = "";

        if (!makers.length) {
            showMessage(text.empty);
            return;
        }

        makers.forEach((m, i) => {
            const tr = document.createElement("tr");
            const id = `makerPick${i}`;
            const name = m.makerName ?? "";

            const tdCheck = document.createElement("td");
            tdCheck.className = "brand-col-radio";
            const box = document.createElement("input");
            box.type = "checkbox";
            box.id = id;
            box.className = "form-check-input lookup-check";
            box.checked = checked.has(m.makerCd);
            tdCheck.appendChild(box);

            const tdCode = document.createElement("td");
            tdCode.className = "brand-col-code";
            const label = document.createElement("label");
            label.htmlFor = id;
            label.textContent = m.makerCd;
            tdCode.appendChild(label);

            const tdName = document.createElement("td");
            tdName.textContent = name;

            tr.append(tdCheck, tdCode, tdName);
            tr.classList.toggle("is-selected", box.checked);

            const setChecked = on => {
                box.checked = on;
                tr.classList.toggle("is-selected", on);
                if (on) checked.set(m.makerCd, name);
                else checked.delete(m.makerCd);
                updateFooter();
            };
            tr._setChecked = setChecked;

            // Click anywhere on the row toggles it (the checkbox and its label toggle by themselves)
            box.addEventListener("change", () => setChecked(box.checked));
            tr.addEventListener("click", event => {
                if (event.target === box || event.target === label) return;
                setChecked(!box.checked);
            });

            tbody.appendChild(tr);
        });

        updateFooter();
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
        updateFooter();
    }

    // ---------- Select all (rows shown now) ----------
    checkAll.addEventListener("change", () => {
        // Read once: each row's setChecked updates checkAll (partly checked) while looping
        const on = checkAll.checked;
        rows().forEach(tr => tr._setChecked(on));
    });

    function rows() {
        return [...tbody.querySelectorAll("tr")].filter(tr => tr._setChecked);
    }

    function updateFooter() {
        countEl.textContent = checked.size ? text.selected.replace("{0}", checked.size) : "";
        okBtn.disabled = checked.size === 0;

        const shown = rows();
        const on = shown.filter(tr => tr.classList.contains("is-selected")).length;
        checkAll.checked = shown.length > 0 && on === shown.length;
        checkAll.indeterminate = on > 0 && on < shown.length;
        checkAll.disabled = shown.length === 0;
    }

    // ---------- Apply: replace the textbox with the checked values, comma separated ----------
    okBtn.addEventListener("click", () => {
        if (!target || !checked.size) return;

        const values = [];
        checked.forEach(name => {
            if (name && !values.includes(name)) values.push(name);
        });

        target.value = values.join(",");
        target.dispatchEvent(new Event("change", { bubbles: true }));
        modal.hide();
    });
})();
