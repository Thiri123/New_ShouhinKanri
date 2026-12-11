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
    const toggleButton = document.getElementById("sidebarToggle");

    const sidebar = document.getElementById("sidebar");

    if (toggleButton && sidebar) {

        toggleButton.addEventListener("click", function () {

            if (sidebar.style.width === "65px") {
                sidebar.style.width = "190px";
            } else {
                sidebar.style.width = "65px";
            }

        });

    }

});