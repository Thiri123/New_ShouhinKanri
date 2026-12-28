// 初期データ取込 popup (Views/ItemImport/_InitialImportModal.cshtml), Catalog Item Check
//  - Opened by the "Import Initial Data" button (#btnInitialImport)
//  - 取込: checks the file, then sets 年度 / シーズン / 競技 / 分類 on every row of the
//    result table (#tblMakerItem). Blank items are not changed.
//  - Every item is chosen in a search popup (brand / lookup / supplier), which opens on
//    top of this one (stacking handled below); × clears an item
//  - A value in a row that is not in the list (e.g. a deleted season) is left as it is
(() => {
    const modalEl = document.getElementById("initialImportModal");
    const openBtn = document.getElementById("btnInitialImport");
    if (!modalEl || !openBtn || !window.bootstrap) return;

    const modal = bootstrap.Modal.getOrCreateInstance(modalEl);
    const $ = id => document.getElementById(id);
    const fileInput = $("iimFile");
    const fileName = $("iimFileName");
    const fileError = $("iimFileError");

    // ---------- Open ----------
    openBtn.addEventListener("click",async () => {

        const response = await fetch("/api/ItemImportApi/IsExistImportItem?BrandCD=" + ($("BrandCD")?.value || "").trim() + "&CatalogNo=" + ($("CatalogNo")?.value || "").trim(), {
            method: "GET",
        });

        if (!response.ok) {
            const errText = await response.text();
            throw new Error(errText || `Check Import Item failed (${response.status})`);
        }

        // Expected JSON: { rows: [ ... ] } or [ ... ]
        const data = await response.json();
        if (data == false) {
            //ブランド: starts as the brand of the search conditions (🔍 changes it)
            $("iimBrandCd").value = ($("BrandCD")?.value || "").trim();
            $("iimBrand").value = ($("BrandName")?.value || "").trim();
            $("iimBrand").removeAttribute("title");
            $("iimBrand").dispatchEvent(new Event("change"));   // shows / hides its × button
            showFileError("");
            modal.show();
        }
        else {

        }

       
    });

    // data-bs-focus="false" (see the partial), so move focus in ourselves
    modalEl.addEventListener("shown.bs.modal", () => $("iimBrowse").focus());

    // ---------- File ----------
    $("iimBrowse").addEventListener("click", () => fileInput.click());
    fileName.addEventListener("click", () => fileInput.click());

    fileInput.addEventListener("change", () => {
        const file = fileInput.files[0];
        fileName.value = file ? file.name : "";
        fileName.removeAttribute("title");   // ellipsis-title.js sets a fresh tooltip if it is cut
        showFileError(file && !isExcel(file) ? modalEl.dataset.textBadFile : "");
    });

    function isExcel(file) {
        return /\.(xlsx|xls)$/i.test(file.name);
    }

    function showFileError(message) {
        fileError.textContent = message;
        fileError.classList.toggle("d-none", !message);
    }

    // ---------- 取込 ----------
    $("iimOk").addEventListener("click", async () => {        
        const file = fileInput.files[0];
        if (!file) {
            showFileError(modalEl.dataset.textNoFile);
            return;
        }
        if (!isExcel(file)) {
            showFileError(modalEl.dataset.textBadFile);
            return;
        }
       
        // TODO: send the file (and the codes #iimBrandCd / #iimSupplierCCd / #iimSupplierTCd)
        // to the server and fill the table from it. For now only the bulk values are applied.
        applyToRows({
            year: $("iimYearCd").value,
            season: $("iimSeasonCd").value,
            sport: $("iimSportCd").value,
            segment: $("iimSegmentCd").value
        });

        const btn = $("iimOk");
        btn.disabled = true;

        try {
            const formData = new FormData();
            formData.append("file", file);
            formData.append("brandCd", document.getElementById("iimBrandCd").value);
            formData.append("supplierCCd", document.getElementById("iimSupplierCCd").value);
            formData.append("supplierTCd", document.getElementById("iimSupplierTCd").value);
            formData.append("catalogNo", document.getElementById("CatalogNo").value);
            const response = await fetch("/api/ItemImportApi/ImportMakerItems", {
                method: "POST",
                body: formData,
                headers: {
                    // If using MVC anti-forgery token on POST:
                    // "RequestVerificationToken": document.querySelector('input[name="__RequestVerificationToken"]')?.value ?? ""
                }
            });

            if (!response.ok) {
                const errText = await response.text();
                throw new Error(errText || `Import failed (${response.status})`);
            }

            // Expected JSON: { rows: [ ... ] } or [ ... ]
            const data = await response.json();
            const rows = Array.isArray(data) ? data : (data.rows ?? []);

            fillTableFromImport(rows);

            applyToRows({
                year: $("iimYearCd").value,
                season: $("iimSeasonCd").value,
                sport: $("iimSportCd").value,
                segment: $("iimSegmentCd").value
            });

            modal.hide();
        } catch (err) {
            console.error(err);
            showFileError(err.message || modalEl.dataset.textBadFile);
        } finally {
            btn.disabled = false;
        }

        modal.hide();
    });

    // Sets the values on every row; the cells are found by their aria-label
    // (the row template in CatalogItemCheck.cshtml). change is fired so that
    // 競技名 / 分類名 are looked up as if the user had typed the code.
    function applyToRows(values) {
        const rows = document.querySelectorAll("#tblMakerItem tbody tr");
        rows.forEach(tr => {
            setCell(tr, '[aria-label="年度区分"]', values.year);
            setCell(tr, '[aria-label="シーズン区分"]', values.season);
            setCell(tr, '[aria-label="競技コード"]', values.sport);
            setCell(tr, '[aria-label="分類コード"]', values.segment);
        });
    }

    function setCell(tr, selector, value) {
        if (!value) return;   // blank = not changed
        const el = tr.querySelector(selector);
        if (!el || el.value === value) return;
        // A <select> without that choice would end up blank: leave it as it is
        if (el instanceof HTMLSelectElement && !Array.from(el.options).some(o => o.value === value)) return;
        el.value = value;
        el.dispatchEvent(new Event("change", { bubbles: true }));
    }

    // ---------- × (clear) buttons: shown only while the item has a value ----------
    modalEl.querySelectorAll(".iim-clear").forEach(btn => {
        const [code, name] = btn.dataset.clear.split(",").map(sel => modalEl.querySelector(sel));
        const refresh = () => btn.classList.toggle("d-none", !name.value);

        name.addEventListener("change", refresh);   // the search popups fire change on apply
        btn.addEventListener("click", () => {
            code.value = "";
            name.value = "";
            name.removeAttribute("title");
            refresh();
        });
    });

    // ---------- Brand / supplier popups on top of this one ----------
    ["brandSearchModal", "lookupSearchModal", "supplierSearchModal"].forEach(id => {
        const innerEl = document.getElementById(id);
        if (!innerEl) return;
        let stacked = false;

        innerEl.addEventListener("show.bs.modal", () => {
            stacked = modalEl.classList.contains("show");
            innerEl.style.zIndex = stacked ? "1065" : "";
        });

        innerEl.addEventListener("shown.bs.modal", () => {
            if (!stacked) return;
            const backdrops = document.querySelectorAll(".modal-backdrop");
            const top = backdrops[backdrops.length - 1];
            if (top) top.style.zIndex = "1060";   // dims this popup too
        });

        // Closing the inner popup must not unlock the page while this one is still open
        innerEl.addEventListener("hidden.bs.modal", () => {
            if (!stacked) return;
            stacked = false;
            document.body.classList.add("modal-open");
            document.body.style.overflow = "hidden";
        });
    });
})();
