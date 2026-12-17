// GymFlow · Gym Management — small UI helpers (no framework needed)
(function () {
    "use strict";

    // ---------- Sidebar toggle on small screens ----------
    document.querySelectorAll("[data-nav-toggle]").forEach(btn =>
        btn.addEventListener("click", () => document.body.classList.toggle("nav-open")));

    // ---------- Toasts: close button + auto hide ----------
    document.querySelectorAll(".toast-r").forEach(toast => {
        const hide = () => { toast.classList.add("hide"); setTimeout(() => toast.remove(), 300); };
        toast.querySelector("button")?.addEventListener("click", hide);
        setTimeout(hide, toast.classList.contains("error") ? 7000 : 4500);
    });

    // ---------- Confirm dialog: <form data-confirm="Are you sure?"> ----------
    let dialog = null;

    function getDialog() {
        if (dialog) return dialog;
        dialog = document.createElement("dialog");
        dialog.className = "dialog-r";
        dialog.innerHTML =
            '<div class="dialog-body">' +
            '  <div class="dialog-icon"><i class="bi bi-question-lg"></i></div>' +
            '  <div><h3>Are you sure?</h3><p></p></div>' +
            '</div>' +
            '<div class="dialog-actions">' +
            '  <button type="button" class="btn-r btn-outline-r" data-dialog-cancel>Cancel</button>' +
            '  <button type="button" class="btn-r btn-primary-r" data-dialog-ok>Confirm</button>' +
            '</div>';
        document.body.appendChild(dialog);
        dialog.querySelector("[data-dialog-cancel]").addEventListener("click", () => dialog.close());
        return dialog;
    }

    function askConfirm(message, danger, onYes) {
        // very old browsers without <dialog>: fall back to the native confirm
        if (typeof HTMLDialogElement === "undefined") {
            if (confirm(message)) onYes();
            return;
        }
        const d = getDialog();
        d.querySelector("p").textContent = message;
        const icon = d.querySelector(".dialog-icon");
        icon.classList.toggle("danger", danger);
        icon.firstElementChild.className = danger ? "bi bi-exclamation-triangle" : "bi bi-question-lg";
        const ok = d.querySelector("[data-dialog-ok]");
        ok.className = "btn-r " + (danger ? "btn-danger-r" : "btn-primary-r");
        ok.onclick = () => { d.close(); onYes(); };
        d.showModal();
    }

    document.querySelectorAll("form[data-confirm]").forEach(form =>
        form.addEventListener("submit", e => {
            if (form.dataset.confirmed === "1") return;
            e.preventDefault();
            const danger = !!form.querySelector(".btn-soft-danger, .btn-danger-r");
            askConfirm(form.dataset.confirm, danger, () => {
                form.dataset.confirmed = "1";
                form.submit();
            });
        }));

    // ---------- Live search + status tabs (they work together) ----------
    // <input data-search="#target">         filters children marked [data-search-item]
    // <div class="tabs" data-tabs="#target"> buttons with data-filter match [data-status]
    function applyFilters(container) {
        const q = (container.dataset.query || "").trim().toLowerCase();
        const f = container.dataset.filter || "All";
        let visible = 0;

        container.querySelectorAll("[data-search-item]").forEach(item => {
            const textOk = !q || item.textContent.toLowerCase().includes(q);
            const statusOk = f === "All" || !item.dataset.status || item.dataset.status === f;
            const show = textOk && statusOk;
            item.classList.toggle("hidden", !show);
            if (show) visible++;
        });

        // "nothing found" message (only when the user is actually filtering)
        const anchor = container.tagName === "TBODY"
            ? (container.closest(".table-wrap") || container.closest("table"))
            : container;
        let msg = anchor.nextElementSibling;
        if (!msg || !msg.classList.contains("no-results")) {
            msg = document.createElement("div");
            msg.className = "no-results hidden";
            msg.innerHTML = '<i class="bi bi-search"></i>Nothing matches your search.';
            anchor.insertAdjacentElement("afterend", msg);
        }
        const filtering = q !== "" || f !== "All";
        msg.classList.toggle("hidden", !(filtering && visible === 0));
    }

    document.querySelectorAll("[data-search]").forEach(input => {
        const target = document.querySelector(input.dataset.search);
        if (!target) return;
        input.addEventListener("input", () => {
            target.dataset.query = input.value;
            applyFilters(target);
        });
    });

    document.querySelectorAll("[data-tabs]").forEach(tabs => {
        const target = document.querySelector(tabs.dataset.tabs);
        if (!target) return;
        tabs.querySelectorAll("button").forEach(btn => btn.addEventListener("click", () => {
            tabs.querySelectorAll("button").forEach(b => b.classList.toggle("active", b === btn));
            target.dataset.filter = btn.dataset.filter;
            applyFilters(target);
        }));
    });

    // ---------- Photo preview (kept for forms that use data-photo-input) ----------
    document.querySelectorAll("[data-photo-input]").forEach(input => {
        const preview = document.querySelector(input.dataset.photoInput);
        input.addEventListener("change", () => {
            const file = input.files && input.files[0];
            if (!file || !preview) return;
            const img = document.createElement("img");
            img.className = preview.className;
            img.alt = "Selected photo";
            img.src = URL.createObjectURL(file);
            preview.replaceWith(img);
        });
    });
})();
