// ==================================
// SORT A TABLE BY CLICKING ITS HEADER
//
//   <th data-sort="text|number">日付</th>
//   <td data-sort-value="2026-12-23">2026/12/23(水)</td>   (optional: value to sort by)
//
// Click (or Enter / Space): ascending -> descending -> ascending ...
// Sorts the rows of the table's tbody in the browser (no reload); tfoot stays at the bottom.
// Empty values always go to the end. Rows with the same value keep their order.
// Styles: wwwroot/css/Itemmanage.css (loaded on every page). Used on the Dashboard.
// ==================================
(() => {
    // Same icons as the User Management sort links (Admin/Views/UserManagement/Index.cshtml)
    const ICONS = { none: "bi-arrow-down-up", asc: "bi-caret-up-fill", desc: "bi-caret-down-fill" };
    const collator = new Intl.Collator(document.documentElement.lang || "ja", { numeric: true, sensitivity: "base" });

    function cellValue(row, index) {
        const cell = row.cells[index];
        if (!cell) return "";
        return (cell.dataset.sortValue ?? cell.textContent).trim();
    }

    function compare(a, b, type) {
        if (type === "number") return parseFloat(a.replace(/,/g, "")) - parseFloat(b.replace(/,/g, ""));
        return collator.compare(a, b);
    }

    function setState(th, state) {
        th.dataset.sortState = state;
        th.setAttribute("aria-sort", state === "asc" ? "ascending" : state === "desc" ? "descending" : "none");
        const icon = th.querySelector(".tbl-sort-icon");
        icon.className = `bi ${ICONS[state]} tbl-sort-icon`;
    }

    function sortBy(th) {
        const table = th.closest("table");
        const tbody = table.tBodies[0];
        if (!tbody) return;

        const rows = [...tbody.rows];
        // "No data" row (one cell over the whole width): nothing to sort
        if (rows.length < 2 || rows.some(r => r.cells.length === 1 && r.cells[0].colSpan > 1)) return;

        const state = th.dataset.sortState === "asc" ? "desc" : "asc";
        const index = th.cellIndex;
        const type = th.dataset.sort;
        const dir = state === "asc" ? 1 : -1;

        rows.sort((ra, rb) => {
            const a = cellValue(ra, index);
            const b = cellValue(rb, index);
            if (a === "" && b === "") return 0;
            if (a === "") return 1;      // empty: always last
            if (b === "") return -1;
            return compare(a, b, type) * dir;
        });
        rows.forEach(r => tbody.appendChild(r));

        table.querySelectorAll("thead th[data-sort]").forEach(other => setState(other, other === th ? state : "none"));
    }

    function init(th) {
        if (th.querySelector(".tbl-sort-icon")) return;
        const icon = document.createElement("i");
        icon.className = "tbl-sort-icon";   // setState() finds the icon by this class
        icon.setAttribute("aria-hidden", "true");
        th.appendChild(icon);
        th.classList.add("tbl-sortable");
        th.tabIndex = 0;
        setState(th, th.dataset.sortState || "none");
    }

    document.querySelectorAll("table thead th[data-sort]").forEach(init);

    document.addEventListener("click", event => {
        const th = event.target.closest("thead th[data-sort]");
        if (th) sortBy(th);
    });

    document.addEventListener("keydown", event => {
        if (event.key !== "Enter" && event.key !== " ") return;
        const th = event.target.closest && event.target.closest("thead th[data-sort]");
        if (!th) return;
        event.preventDefault();
        sortBy(th);
    });
})();
