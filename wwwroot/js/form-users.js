// ==================================
// USER ACCESS POPUP (Form List): one form -> the users who can open it
// Markup: Admin/Views/FormList/Index.cshtml (#formUsersModal)
// Texts:  window.FormUsersTexts (set in the same view, current language)
//
// GET  /Admin/FormAccess/Form/{formId}  -> { users: [{ userId, userName, role, hasAccess }] }
// POST /Admin/FormAccess/Form/{formId}  -> { userIds: [...] } save
//
// Admins (role 1) open every form, so they are shown ticked and cannot be changed,
// and they are not sent on Save. The same table (UserAccessProgram) is edited by the
// Form Access popup in User Management (one user -> their forms).
// ==================================
(() => {
    const modalEl = document.getElementById("formUsersModal");
    if (!modalEl) return;

    const T = window.FormUsersTexts || {};
    const ADMIN_ROLE = 1;

    const modal = new bootstrap.Modal(modalEl);
    const formUrl = modalEl.dataset.formUrl;

    const $ = id => document.getElementById(id);
    const formIdEl = $("fuFormId");
    const formNameEl = $("fuFormName");
    const formPathEl = $("fuFormPath");
    const filter = $("fuFilter");
    const segmentButtons = [...modalEl.querySelectorAll("[data-fu-show]")];
    const noMatch = $("fuNoMatch");
    const loading = $("fuLoading");
    const selectAll = $("fuSelectAll");
    const rows = $("fuRows");
    const dirty = $("fuDirty");
    const dirtyText = $("fuDirtyText");
    const message = $("fuMessage");
    const saveBtn = $("fuSave");

    let currentFormId = null;
    let request = null;
    let saved = new Set();     // ticked user IDs as loaded from the database (not admins)
    let show = "all";          // all | on | off

    // ---------- Helpers ----------
    function token() {
        const input = document.querySelector('input[name="__RequestVerificationToken"]');
        return input ? input.value : "";
    }

    function showMessage(text, isError) {
        message.textContent = text || "";
        message.classList.toggle("is-error", !!isError);
    }

    function infoRow(text) {
        const info = document.createElement("div");
        info.className = "fa-info";
        info.textContent = text;
        rows.replaceChildren(info);
    }

    function checkboxes() {
        return [...rows.querySelectorAll("input.fa-row-check")];
    }

    // Users whose tick can be changed (not admins)
    function editableBoxes() {
        return checkboxes().filter(c => !c.dataset.admin);
    }

    function visibleEditableBoxes() {
        return editableBoxes().filter(c => !c.closest(".fa-item").hidden);
    }

    function isLoading() {
        return !loading.hidden;
    }

    function markTile(box) {
        box.closest(".fa-item").classList.toggle("fa-granted", box.checked);
    }

    // Counts on the filter buttons, Select all, and "n unsaved changes"
    function updateState() {
        const all = checkboxes();
        const on = all.filter(c => c.checked).length;

        $("fuCountAll").textContent = all.length;
        $("fuCountOn").textContent = on;
        $("fuCountOff").textContent = all.length - on;

        const visible = visibleEditableBoxes();
        const visibleOn = visible.filter(c => c.checked).length;
        selectAll.disabled = visible.length === 0 || isLoading();
        selectAll.checked = visible.length > 0 && visibleOn === visible.length;
        selectAll.indeterminate = visibleOn > 0 && visibleOn < visible.length;

        const changes = isLoading()
            ? 0
            : editableBoxes().filter(c => c.checked !== saved.has(c.value)).length;
        dirty.hidden = changes === 0;
        dirtyText.textContent = (changes === 1 ? T.unsavedOne : T.unsavedMany).replace("{0}", changes);
        if (changes > 0) showMessage("");
    }

    // Search text + All / Allowed / Not allowed
    function applyFilter() {
        const keyword = filter.value.trim().toLowerCase();
        const items = [...rows.querySelectorAll(".fa-item")];

        for (const item of items) {
            const checked = item.querySelector("input").checked;
            const byText = keyword === "" || item.dataset.search.includes(keyword);
            const byState = show === "all" || (show === "on") === checked;
            item.hidden = !(byText && byState);
        }

        noMatch.hidden = items.length === 0 || items.some(item => !item.hidden);
        updateState();
    }

    function setShow(value) {
        show = value;
        for (const button of segmentButtons) {
            const active = button.dataset.fuShow === value;
            button.classList.toggle("active", active);
            button.setAttribute("aria-pressed", active);
        }
        applyFilter();
    }

    // One tile = [icon | User Name + User ID | checkbox]; the whole tile is clickable.
    // Text is set with textContent so names cannot inject HTML.
    function renderUsers(users) {
        rows.replaceChildren();
        saved = new Set();

        if (!users.length) {
            infoRow(T.noUsers);
            updateState();
            return;
        }

        for (const user of users) {
            const isAdmin = user.role === ADMIN_ROLE;

            const item = document.createElement("label");
            item.className = "fa-item";

            const icon = document.createElement("span");
            icon.className = "fa-item-icon";
            icon.setAttribute("aria-hidden", "true");
            icon.innerHTML = isAdmin ? '<i class="bi bi-person-gear"></i>' : '<i class="bi bi-person"></i>';

            const text = document.createElement("span");
            text.className = "fa-item-text";

            const name = document.createElement("span");
            name.className = "fa-name";
            name.textContent = user.userName || user.userId;
            name.title = name.textContent;

            const sub = document.createElement("span");
            sub.className = "fa-sub";
            sub.textContent = isAdmin ? `${user.userId} · ${T.adminAllForms}` : user.userId;

            text.append(name, sub);

            const box = document.createElement("input");
            box.type = "checkbox";
            box.className = "form-check-input fa-check fa-row-check";
            box.value = user.userId;

            if (isAdmin) {
                box.checked = true;
                box.disabled = true;
                box.dataset.admin = "1";
                item.classList.add("fa-locked");
                item.title = T.adminAllForms;
            } else {
                box.checked = !!user.hasAccess;
                if (box.checked) saved.add(user.userId);
            }

            item.dataset.search = `${user.userId} ${user.userName || ""}`.toLowerCase();
            item.append(icon, text, box);
            markTile(box);
            rows.appendChild(item);
        }

        applyFilter();
    }

    function setBusy(isBusy) {
        loading.hidden = !isBusy;
        saveBtn.disabled = isBusy || editableBoxes().length === 0;
        for (const box of editableBoxes()) box.disabled = isBusy;
        applyFilter();
    }

    // ---------- Open ----------
    async function open(formId, formName, formPath) {
        if (request) request.abort();
        const current = new AbortController();
        request = current;

        currentFormId = formId;
        formIdEl.textContent = formId;
        formNameEl.textContent = formName || "";
        formPathEl.textContent = formPath || "";
        formPathEl.hidden = !formPath;
        filter.value = "";
        noMatch.hidden = true;
        showMessage("");
        infoRow(T.loadingUsers);
        loading.hidden = false;
        saveBtn.disabled = true;
        setShow("all");

        modal.show();

        try {
            const response = await fetch(formUrl + encodeURIComponent(formId), {
                signal: current.signal,
                headers: { "Accept": "application/json" }
            });
            const data = await response.json().catch(() => ({}));
            if (!response.ok) throw new Error(data.message || T.couldNotLoadUsers);

            if (!current.signal.aborted) {
                loading.hidden = true;
                renderUsers(data.users || []);
                setBusy(false);
            }
        } catch (error) {
            if (error.name !== "AbortError" && !current.signal.aborted) {
                infoRow(T.couldNotLoadUsers);
                loading.hidden = true;
                saveBtn.disabled = true;
                showMessage(error.message, true);
            }
        }
    }

    // ---------- Save ----------
    async function save() {
        const userIds = editableBoxes().filter(c => c.checked).map(c => c.value);

        saveBtn.disabled = true;
        dirty.hidden = true;
        showMessage(T.saving);

        try {
            const response = await fetch(formUrl + encodeURIComponent(currentFormId), {
                method: "POST",
                headers: {
                    "Content-Type": "application/json",
                    "Accept": "application/json",
                    "RequestVerificationToken": token()
                },
                body: JSON.stringify({ userIds })
            });
            const data = await response.json().catch(() => ({}));

            if (!response.ok) throw new Error(data.message || T.couldNotSaveAccess);

            saved = new Set(userIds);
            modal.hide();
            // Same success popup the page shows after saving a form (wwwroot/js/message-dialog.js)
            if (window.showSuccessMessage) window.showSuccessMessage(data.message || T.accessSaved);
        } catch (error) {
            updateState();
            showMessage(error.message, true);
        } finally {
            saveBtn.disabled = false;
        }
    }

    // ---------- Events ----------
    // The form list is replaced by live search, so listen on the document
    document.addEventListener("click", event => {
        const button = event.target.closest("[data-users-form-id]");
        if (!button || button.disabled) return;
        open(button.dataset.usersFormId,
             button.dataset.usersFormName,
             button.dataset.usersFormPath);
    });

    // A tick changes the counts; the tile stays put even under
    // "Allowed" / "Not allowed" until the filter is changed again
    rows.addEventListener("change", event => {
        if (event.target.matches("input.fa-row-check")) {
            markTile(event.target);
            updateState();
        }
    });

    // Select all ticks / unticks only the users shown (admins are never changed)
    selectAll.addEventListener("change", () => {
        for (const box of visibleEditableBoxes()) {
            box.checked = selectAll.checked;
            markTile(box);
        }
        updateState();
    });

    for (const button of segmentButtons) {
        button.addEventListener("click", () => setShow(button.dataset.fuShow));
    }

    filter.addEventListener("input", applyFilter);
    saveBtn.addEventListener("click", save);

    modalEl.addEventListener("shown.bs.modal", () => filter.focus());
    modalEl.addEventListener("hidden.bs.modal", () => {
        if (request) request.abort();
    });
})();
