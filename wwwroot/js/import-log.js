// ==================================
// IMPORT LOG POPUP (Dashboard: 取込履歴 -> log button of a row)
//
//   <button data-import-log="ImportID" data-catalog="CAT0001" data-brand="ヨネックス">
//
// Loads T_ImportLog of that job when the popup opens (GET /Dashboard/ImportLog?importId=)
// and lists it newest first. Read only.
// Popup: Views/Dashboard/_ImportLogModal.cshtml   Texts: <script id="importLogText">
// ==================================
(() => {
    const modalEl = document.getElementById("importLogModal");
    if (!modalEl || !window.bootstrap) return;

    const modal = bootstrap.Modal.getOrCreateInstance(modalEl);
    const tbody = document.getElementById("importLogRows");
    const countEl = document.getElementById("importLogCount");
    const subtitleEl = document.getElementById("importLogSubtitle");
    const url = modalEl.dataset.url;
    const text = (() => {
        try { return JSON.parse(document.getElementById("importLogText")?.textContent || "{}"); }
        catch { return {}; }
    })();

    // Action -> badge colour
    const ACTION_CLASS = {
        START: "is-start", EXPORT: "is-file", IMPORT: "is-file",
        NEXT_STEP: "is-step", BACK: "is-step",
        TAKEOVER: "is-takeover", CANCEL: "is-cancel", COMPLETE: "is-complete"
    };
    // T_ImportLog.Result (LogResult in DashboardViewModel.cs)
    const RESULTS = {
        0: { icon: "bi-check-circle-fill", cls: "is-ok", label: () => text.ok },
        1: { icon: "bi-exclamation-triangle-fill", cls: "is-warning", label: () => text.warning },
        9: { icon: "bi-x-circle-fill", cls: "is-rejected", label: () => text.rejected }
    };

    let request;

    const fill = (template, value) => (template || "{0}").replace("{0}", value);
    const pad = n => String(n).padStart(2, "0");

    function formatDate(value) {
        const d = new Date(value);
        if (isNaN(d)) return value ?? "";
        return `${d.getFullYear()}/${pad(d.getMonth() + 1)}/${pad(d.getDate())} ${pad(d.getHours())}:${pad(d.getMinutes())}:${pad(d.getSeconds())}`;
    }

    function cell(tr, content, className) {
        const td = document.createElement("td");
        if (className) td.className = className;
        if (content instanceof Node) td.appendChild(content); else td.textContent = content ?? "";
        tr.appendChild(td);
        return td;
    }

    function showMessage(message, isError) {
        tbody.innerHTML = "";
        countEl.textContent = "";
        const tr = document.createElement("tr");
        const td = cell(tr, message, "brand-search-message" + (isError ? " is-error" : ""));
        td.colSpan = 6;
        tbody.appendChild(tr);
    }

    // 内容: takeover / file / rows / errors / free text, joined with " / "
    function detailText(log) {
        const parts = [];
        if (log.action === "TAKEOVER" && log.fromUserName) parts.push(`${log.fromUserName} → ${log.userName}`);
        if (log.fileName) parts.push(log.fileName);
        if (log.fileVersion != null) parts.push(fill(text.version, log.fileVersion));
        if (log.rowCount != null) parts.push(fill(text.rows, log.rowCount.toLocaleString()));
        if (log.errorCount) parts.push(fill(text.errors, log.errorCount.toLocaleString()));
        if (log.detail) parts.push(log.detail);
        return parts.join(" / ");
    }

    function render(logs) {
        tbody.innerHTML = "";
        if (!logs.length) {
            showMessage(text.empty);
            return;
        }
        countEl.textContent = fill(text.count, logs.length);

        logs.forEach(log => {
            const tr = document.createElement("tr");

            cell(tr, formatDate(log.logDateTime), "import-log-col-date");

            const badge = document.createElement("span");
            badge.className = `import-log-action ${ACTION_CLASS[log.action] || ""}`;
            badge.textContent = text[log.action] || log.action;
            cell(tr, badge);

            cell(tr, log.toStep != null && log.toStep !== log.step ? `${log.step} → ${log.toStep}` : log.step, "text-center");
            cell(tr, log.userName);

            const result = RESULTS[log.result];
            if (result) {
                const icon = document.createElement("i");
                icon.className = `bi ${result.icon} import-log-result ${result.cls}`;
                icon.title = result.label();
                icon.setAttribute("aria-label", result.label());
                cell(tr, icon, "text-center");
            } else {
                cell(tr, String(log.result), "text-center");
            }

            // Long text is cut with "…"; ellipsis-title.js shows the full text as a tooltip
            const detail = document.createElement("div");
            detail.className = "import-log-detail";
            detail.textContent = detailText(log);
            cell(tr, detail);

            tbody.appendChild(tr);
        });
    }

    async function load(importId) {
        if (request) request.abort();
        request = new AbortController();
        showMessage(text.loading);

        try {
            const res = await fetch(`${url}?importId=${encodeURIComponent(importId)}`,
                { signal: request.signal, headers: { "Accept": "application/json" } });
            if (!res.ok) throw new Error(res.status);
            render(await res.json());
        } catch (err) {
            if (err.name === "AbortError") return;
            showMessage(text.error, true);
        }
    }

    document.addEventListener("click", event => {
        const btn = event.target.closest("[data-import-log]");
        if (!btn) return;

        subtitleEl.textContent = [btn.dataset.catalog, btn.dataset.brand].filter(Boolean).join(" / ");
        load(btn.dataset.importLog);
        modal.show();
    });

    modalEl.addEventListener("hidden.bs.modal", () => {
        if (request) request.abort();
    });
})();
