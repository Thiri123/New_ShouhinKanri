// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
document.addEventListener("DOMContentLoaded", function () {

    // Language switch (日本語 | EN, Views/Shared/_LanguageSwitch.cshtml)
    // ASP.NET Core reads the ".AspNetCore.Culture" cookie (Program.cs, UseRequestLocalization).
    document.querySelectorAll("[data-set-culture]").forEach(button => {

        button.addEventListener("click", function () {

            const culture = this.dataset.setCulture;

            if (this.classList.contains("active")) return;

            document.cookie = ".AspNetCore.Culture=" +
                encodeURIComponent("c=" + culture + "|uic=" + culture) +
                "; path=/; max-age=31536000; samesite=lax";

            // Load the page again with GET (reload() would re-send a form, e.g. after a login error).
            // After a form post (e.g. /Admin/FormList/Save) the server gives the page to go back to.
            const group = this.closest("[data-reload-url]");
            const reloadUrl = group && group.dataset.reloadUrl;
            window.location.assign(reloadUrl || window.location.href);
        });

    });

    // Password Show / Hide
    document.querySelectorAll(".password-toggle").forEach(button => {

        button.addEventListener("click", function () {

            const input = this.parentElement.querySelector("input");

            const icon = this.querySelector("i");

            if (input.type === "password") {

                input.type = "text";

                icon.classList.remove("bi-eye-slash");
                icon.classList.add("bi-eye");

            } else {

                input.type = "password";

                icon.classList.remove("bi-eye");
                icon.classList.add("bi-eye-slash");

            }

        });

    });

    // Sidebar Toggle
    // Desktop (>= 992px): collapse the sidebar to icons only. The choice is kept across pages.
    // Mobile / tablet (< 992px): open and close the sidebar as a drawer over the page.
    const toggleButton = document.getElementById("sidebarToggle");

    const sidebar = document.getElementById("appSidebar");

    const backdrop = document.getElementById("sidebarBackdrop");

    if (toggleButton && sidebar && backdrop) {

        const LG_BREAKPOINT = 992;
        const COLLAPSED_KEY = "sidebarCollapsed";

        const isDesktop = () => window.innerWidth >= LG_BREAKPOINT;

        const setMobileDrawer = (open) => {
            sidebar.classList.toggle("mobile-open", open);
            backdrop.classList.toggle("show", open);
            toggleButton.setAttribute("aria-expanded", String(open));
        };

        const setDesktopCollapsed = (collapsed) => {
            document.body.classList.toggle("sidebar-collapsed", collapsed);
            toggleButton.setAttribute("aria-expanded", String(!collapsed));
            localStorage.setItem(COLLAPSED_KEY, String(collapsed));
        };

        // The saved collapsed state is already applied by the inline script at the top of
        // <body> in _Layout.cshtml (before the sidebar is drawn). Only sync the button here.
        toggleButton.setAttribute("aria-expanded",
            String(isDesktop() && !document.body.classList.contains("sidebar-collapsed")));

        toggleButton.addEventListener("click", function () {

            if (isDesktop()) {
                setDesktopCollapsed(!document.body.classList.contains("sidebar-collapsed"));
            } else {
                setMobileDrawer(!sidebar.classList.contains("mobile-open"));
            }

        });

        backdrop.addEventListener("click", () => setMobileDrawer(false));

        // Expand the collapsed sidebar when a menu group (Items / Users) is clicked
        sidebar.querySelectorAll('[data-bs-toggle="collapse"]').forEach(button => {

            button.addEventListener("click", function () {

                if (isDesktop() && document.body.classList.contains("sidebar-collapsed")) {
                    setDesktopCollapsed(false);
                }

            });

        });

        // Remember which menu groups (e.g. Admin) are open, so they stay open on the next page.
        // _Layout.cshtml reads the "menu_{id}" cookie and renders the group already open.
        sidebar.querySelectorAll(".collapse[id]").forEach(group => {

            const saveState = (state) => {
                document.cookie = "menu_" + group.id + "=" + state + "; path=/; max-age=31536000; samesite=lax";
            };

            group.addEventListener("shown.bs.collapse", () => saveState("open"));
            group.addEventListener("hidden.bs.collapse", () => saveState("closed"));

        });

        // Keep the state correct when the window is resized across the breakpoint
        window.addEventListener("resize", function () {

            if (isDesktop()) {
                setMobileDrawer(false);
                const collapsed = localStorage.getItem(COLLAPSED_KEY) === "true";
                document.body.classList.toggle("sidebar-collapsed", collapsed);
                toggleButton.setAttribute("aria-expanded", String(!collapsed));
            } else {
                document.body.classList.remove("sidebar-collapsed");
                toggleButton.setAttribute("aria-expanded", String(sidebar.classList.contains("mobile-open")));
            }

        });

    }

});

// Entry forms (<form data-no-enter-submit>): Enter in a text box does not save.
// The user has to click the Save button. Textareas still get new lines; buttons still work with Enter.
document.addEventListener("keydown", event => {
    if (event.key !== "Enter" || event.isComposing) return;

    const field = event.target;
    if (!field.closest || !field.closest("form[data-no-enter-submit]")) return;
    if (field.tagName === "TEXTAREA" || field.tagName === "BUTTON") return;
    if (field.type === "submit" || field.type === "button") return;

    event.preventDefault();
});
