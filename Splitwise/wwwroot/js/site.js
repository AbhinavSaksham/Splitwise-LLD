
/* ============================================================
   SPLITWISE - MAIN SITE JAVASCRIPT
   wwwroot/js/site.js
============================================================ */


/* ============================================================
   1. API REQUEST HELPER
============================================================ */

async function request(url, options = {}) {

    try {

        const response = await fetch(url, {
            headers: {
                "Content-Type": "application/json",
                ...options.headers
            },
            ...options
        });

        const text = await response.text();

        let data;

        try {
            data = JSON.parse(text);
        }
        catch {
            data = text;
        }

        if (!response.ok) {
            throw new Error(
                typeof data === "string"
                    ? data
                    : data.message || "Something went wrong."
            );
        }

        return data;

    } catch (error) {

        console.error("API Error:", error);

        throw error;
    }
}


/* ============================================================
   2. COMMON UI MESSAGES
============================================================ */

function showSuccess(elementId, message) {

    const element = document.getElementById(elementId);

    if (!element) return;

    element.textContent = message;
    element.className = "alert alert-success";
}


function showError(elementId, message) {

    const element = document.getElementById(elementId);

    if (!element) return;

    element.textContent = message;
    element.className = "alert alert-danger";
}


/* ============================================================
   3. USER MANAGEMENT
============================================================ */

async function addUser() {

    const input = document.getElementById("userName");

    if (!input) return;

    const name = input.value.trim();

    if (!name) {
        showError("usersResult", "Enter user name.");
        return;
    }

    try {

        const user = await request("/api/users", {
            method: "POST",
            body: JSON.stringify({
                name: name
            })
        });

        showSuccess(
            "usersResult",
            `User ${user.name} added with ID: ${user.id}`
        );

        input.value = "";

    } catch (error) {

        showError("usersResult", error.message);

    }
}


/* ============================================================
   4. MACOS WINDOW CONTROLS
============================================================ */

document.addEventListener("DOMContentLoaded", function () {

    const macWindow = document.querySelector(".mac-window");

    const closeBtn = document.querySelector(".traffic-lights .close");
    const minimizeBtn = document.querySelector(".traffic-lights .minimize");
    const maximizeBtn = document.querySelector(".traffic-lights .maximize");


    // Close Window
    closeBtn?.addEventListener("click", function () {

        if (macWindow) {
            macWindow.style.display = "none";
        }

    });


    // Minimize Window
    minimizeBtn?.addEventListener("click", function () {

        macWindow?.classList.toggle("minimized");

    });


    // Maximize / Restore Window
    maximizeBtn?.addEventListener("click", function () {

        if (!macWindow) return;

        const isMaximized = macWindow.classList.toggle("maximized");

        if (isMaximized) {

            macWindow.style.maxWidth = "100%";
            macWindow.style.margin = "0";
            macWindow.style.minHeight = "100vh";

        } else {

            macWindow.style.maxWidth = "1200px";
            macWindow.style.margin = "40px auto";
            macWindow.style.minHeight = "85vh";

        }

    });


    /* ========================================================
       5. SIDEBAR NAVIGATION
    ======================================================== */

    const sidebarItems = document.querySelectorAll(".sidebar-item");

    const currentPath = window.location.pathname.toLowerCase();

    sidebarItems.forEach(item => {

        const href = item.getAttribute("href");

        if (!href || href === "#") return;

        const linkPath = new URL(
            href,
            window.location.origin
        ).pathname.toLowerCase();

        if (linkPath === currentPath) {

            item.classList.add("active");

        } else {

            item.classList.remove("active");

        }

    });


    /* ========================================================
       6. PREFERENCE PANELS
    ======================================================== */

    const preferencePanes = document.querySelectorAll(
        ".mac-preference-pane"
    );

    preferencePanes.forEach(pane => {

        pane.addEventListener("click", function () {

            preferencePanes.forEach(item => {
                item.classList.remove("selected");
            });

            this.classList.add("selected");

        });

    });


    /* ========================================================
       7. DASHBOARD CARD INTERACTIONS
    ======================================================== */

    const statCards = document.querySelectorAll(".stat-card");

    statCards.forEach(card => {

        card.addEventListener("mouseenter", function () {

            this.style.transform = "translateY(-2px)";

        });

        card.addEventListener("mouseleave", function () {

            this.style.transform = "translateY(0)";

        });

    });


    /* ========================================================
       8. BUTTON INTERACTIONS
    ======================================================== */

    const buttons = document.querySelectorAll(".mac-button");

    buttons.forEach(button => {

        button.addEventListener("click", function () {

            this.classList.add("button-clicked");

            setTimeout(() => {

                this.classList.remove("button-clicked");

            }, 150);

        });

    });


    /* ========================================================
       9. KEYBOARD SHORTCUTS
    ======================================================== */

    document.addEventListener("keydown", function (event) {

        if (event.key === "Escape") {

            preferencePanes.forEach(pane => {
                pane.classList.remove("selected");
            });

        }

    });

});


/* ============================================================
   END OF SITE.JS
============================================================ */
