/* 
   File: site.js
   Project: TaskTracker Web Application
   Author:  Bibi Murwared
   Description: This file contains all client-side JavaScript for controlling UI behavior. It helps the page feel more interactive by 
   managing collapsible sections, auto-growing text areas, remembering what was
   open before refresh, and giving visual feedback to the user.
 */

//Script 1: for rotating arrows when each section opens/closes
//Purpose : Helps users see which sections are expanded or hidden.
document.addEventListener("DOMContentLoaded", () => {
    document.querySelectorAll(".arrow-btn").forEach(button => {
        const target = document.querySelector(button.dataset.bsTarget);

        if (target) {
            target.addEventListener("shown.bs.collapse", () => button.classList.add("rotate"));
            target.addEventListener("hidden.bs.collapse", () => button.classList.remove("rotate"));
        }
    });
});

//Script 2: Clear the Search form after submitting
//Purpose: Avoids confusion by resetting the search fields automatically.
document.addEventListener("DOMContentLoaded", function () {
    const form = document.querySelector("form[asp-page-handler='Search']");
    if (form) {
        form.addEventListener("submit", function () {
            setTimeout(() => {
                form.reset();
            }, 100);
        });
    }
});

//Script 3: Auto-grow Textarea fields
//Purpose: Makes the description box expand as a user types.
document.addEventListener('DOMContentLoaded', function () {
    const textareas = document.querySelectorAll('.auto-grow');

    textareas.forEach(textarea => {
        textarea.setAttribute("style", "height:" + (textarea.scrollHeight) + "px;overflow-y:hidden;");
        textarea.addEventListener("input", function () {
            this.style.height = "auto";
            this.style.height = (this.scrollHeight) + "px";
        });
    });
});

//Script 4: Prevent the Update Task panel from auto-opening
//Purpose: Only open Update Task when the user chooses to.
document.addEventListener("DOMContentLoaded", () => {
    if (!window.location.href.includes("LoadUpdateTask")) {
        const updateForm = document.getElementById("updateTaskForm");
        if (updateForm && updateForm.classList.contains("show")) {
            updateForm.classList.remove("show");
        }
    }
});

//Script 5: Remember which collapsible sections were open before refresh
//Purpose: Provides a better user experience by remembering layout state.
document.addEventListener("DOMContentLoaded", function () {
    const collapses = document.querySelectorAll(".collapse");
    const openSectionsKey = "openSections";

    // check if this is the first visit (fresh run)
    const firstRun = sessionStorage.getItem("firstRunDone") === null;

    if (firstRun) {
        // clear old data from localStorage (fresh start)
        localStorage.removeItem(openSectionsKey);

        // mark session started
        sessionStorage.setItem("firstRunDone", "true");

        // open only Add Task section by default
        const addTask = document.getElementById("addTaskForm");
        if (addTask) {
            new bootstrap.Collapse(addTask, { toggle: true });
        }
    } else {
        // reopen all sections that were open before refresh
        const openSections = JSON.parse(localStorage.getItem(openSectionsKey) || "[]");
        openSections.forEach(id => {
            const element = document.getElementById(id);
            if (element) {
                new bootstrap.Collapse(element, { toggle: true });
            }
        });
    }

    // track open/close for future reloads
    collapses.forEach(collapse => {
        collapse.addEventListener("shown.bs.collapse", () => {
            let openSections = JSON.parse(localStorage.getItem(openSectionsKey) || "[]");
            if (!openSections.includes(collapse.id)) {
                openSections.push(collapse.id);
                localStorage.setItem(openSectionsKey, JSON.stringify(openSections));
            }
        });

        collapse.addEventListener("hidden.bs.collapse", () => {
            let openSections = JSON.parse(localStorage.getItem(openSectionsKey) || "[]");
            openSections = openSections.filter(id => id !== collapse.id);
            localStorage.setItem(openSectionsKey, JSON.stringify(openSections));
        });
    });
});

//Script 6: Fade out feedback messages after 3 seconds
//Purpose: Keeps the page clean by removing old status messages.
document.addEventListener("DOMContentLoaded", function () {
    const messages = document.querySelectorAll("p.feedback-message");
    messages.forEach(msg => {
        setTimeout(() => {
            msg.style.transition = "opacity 0.5s ease";
            msg.style.opacity = "0";
            setTimeout(() => msg.remove(), 500);
        }, 3000); // wait 3 seconds before fading out
    });
});

//Script 7: Keep Update Task panel open when user is editing a task
//Purpose: When user loads a task to edit, the panel should stay open.
document.addEventListener("DOMContentLoaded", function () {
    const keepOpen = '@TempData["KeepUpdateOpen"]' === 'True';
    if (keepOpen) {
        const updateTaskForm = document.getElementById("updateTaskForm");
        if (updateTaskForm && !updateTaskForm.classList.contains("show")) {
            new bootstrap.Collapse(updateTaskForm, { toggle: true });
        }

        const updateArrow = document.querySelector("button[data-bs-target='#updateTaskForm']");
        if (updateArrow) {
            updateArrow.classList.add("rotate");
        }
    }
});

