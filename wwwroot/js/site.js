// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
document.addEventListener("DOMContentLoaded", function () {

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

        // Restore the collapsed state saved on the previous page
        if (isDesktop() && localStorage.getItem(COLLAPSED_KEY) === "true") {
            setDesktopCollapsed(true);
        }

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
