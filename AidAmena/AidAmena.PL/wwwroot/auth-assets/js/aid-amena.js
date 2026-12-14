/* ============================================================
   Aid Amena — core helpers
   Compiled to assets/js/aid-amena.js (classic script, works offline)
   ============================================================ */
var AA;
(function (AA) {
    AA.LANG_KEY = "aid_amena_lang";
    function $(sel, root) {
        return (root || document).querySelector(sel);
    }
    AA.$ = $;
    function $$(sel, root) {
        return Array.from((root || document).querySelectorAll(sel));
    }
    AA.$$ = $$;
    function escapeHtml(value) {
        const map = {
            "&": "&amp;",
            "<": "&lt;",
            ">": "&gt;",
            '"': "&quot;",
            "'": "&#39;",
        };
        return String(value).replace(/[&<>"']/g, (c) => map[c]);
    }
    AA.escapeHtml = escapeHtml;
    function fmtNum(n) {
        return Math.round(n).toLocaleString("en-US");
    }
    AA.fmtNum = fmtNum;
    /* ------------------------------------------------------------------
       .NET API surface
       Fill window.AID_AMENA_API_BASE (e.g. "https://localhost:7001") and
       call AA.api.get("/api/requests") from any page module.
       Every page currently renders static design data only.
    ------------------------------------------------------------------ */
    AA.api = {
        base: "",
        init(base) {
            this.base = base || window.AID_AMENA_API_BASE || "";
            return this;
        },
        url(path) {
            return (this.base || "") + path;
        },
        async request(path, init) {
            const res = await fetch(this.url(path), {
                headers: { "Content-Type": "application/json", ...((init && init.headers) || {}) },
                ...init,
            });
            if (!res.ok)
                throw new Error(await res.text());
            return await res.json();
        },
        get(path) {
            return this.request(path);
        },
        post(path, body) {
            return this.request(path, { method: "POST", body: JSON.stringify(body) });
        },
        put(path, body) {
            return this.request(path, { method: "PUT", body: JSON.stringify(body) });
        },
        del(path) {
            return this.request(path, { method: "DELETE" });
        },
    };
})(AA || (AA = {}));
/* ============================================================
   Aid Amena — bilingual runtime (EN default, AR + RTL)
   Markup contract: data-ar (text), data-ar-ph (placeholder),
   data-ar-title (tooltip), body[data-title-en|data-title-ar]
   ============================================================ */
var AA;
(function (AA) {
    function lang() {
        return localStorage.getItem(AA.LANG_KEY) === "ar" ? "ar" : "en";
    }
    AA.lang = lang;
    function t(en, ar) {
        return lang() === "ar" ? ar : en;
    }
    AA.t = t;
    function applyLanguage(code) {
        const html = document.documentElement;
        html.lang = code;
        html.dir = code === "ar" ? "rtl" : "ltr";
        AA.$$("[data-ar]").forEach((el) => {
            if (el.dataset.en === undefined)
                el.dataset.en = (el.textContent || "").trim();
            el.textContent = code === "ar" ? el.dataset.ar : el.dataset.en;
        });
        AA.$$("[data-ar-ph]").forEach((el) => {
            if (el.dataset.enPh === undefined)
                el.dataset.enPh = el.placeholder || "";
            el.placeholder = code === "ar" ? el.dataset.arPh : el.dataset.enPh;
        });
        AA.$$("[data-ar-title]").forEach((el) => {
            if (el.dataset.enTitle === undefined)
                el.dataset.enTitle = el.getAttribute("title") || "";
            el.setAttribute("title", code === "ar" ? el.dataset.arTitle : el.dataset.enTitle);
        });
        // Bilingual values on dynamic widgets (status pills, labels…)
        AA.$$("[data-en][data-ar]").forEach((el) => {
            if (el.dataset.skipLang === "1")
                return;
        });
        // Dock tooltips
        AA.$$(".dock a[data-label]").forEach((a) => {
            if (a.dataset.labelEn === undefined)
                a.dataset.labelEn = a.dataset.label;
            a.dataset.label = code === "ar" ? a.dataset.labelAr || a.dataset.labelEn : a.dataset.labelEn;
        });
        AA.$$(".lang button[data-lang]").forEach((b) => {
            b.classList.toggle("active", b.dataset.lang === code);
        });
        if (document.body.dataset.titleAr) {
            document.title = code === "ar" ? document.body.dataset.titleAr : document.body.dataset.titleEn || document.title;
        }
        localStorage.setItem(AA.LANG_KEY, code);
        document.dispatchEvent(new CustomEvent("aa:language", { detail: { lang: code } }));
    }
    AA.applyLanguage = applyLanguage;
    function setLanguage(code) {
        applyLanguage(code === "ar" ? "ar" : "en");
    }
    AA.setLanguage = setLanguage;
})(AA || (AA = {}));
/* ============================================================
   Aid Amena — generic filter areas (tabs + search + counters)
   Markup: [data-filter-area] > [data-filter][data-filter-value]
           items: [data-filter-item][data-filter-value]
  ============================================================ */
var AA;
(function (AA) {
    function refreshCounts(area) {
        AA.$$("[data-count]", area).forEach((el) => {
            const key = el.dataset.count;
            if (key === "all") {
                el.textContent = AA.$$("[data-filter-item]", area).length;
            }
            else {
                el.textContent = AA.$$('[data-filter-item][data-filter-value="' + key + '"]', area).length;
            }
        });
    }
    function applyAreaFilter(area) {
        const search = AA.$("[data-filter-search]", area);
        const q = (search ? search.value : "").trim().toLowerCase();
        const activeBtn = AA.$("[data-filter].active", area);
        const active = (activeBtn && activeBtn.dataset.filter) || "all";
        let visible = 0;
        AA.$$("[data-filter-item]", area).forEach((item) => {
            const val = item.dataset.filterValue || "all";
            const matchTab = active === "all" || val === active || val === "all";
            const matchQuery = !q || (item.textContent || "").toLowerCase().indexOf(q) !== -1;
            const show = matchTab && matchQuery;
            item.classList.toggle("is-filtered-out", !show);
            if (show)
                visible += 1;
        });
        refreshCounts(area);
        const empty = AA.$("[data-empty]", area);
        if (empty)
            empty.classList.toggle("show", visible === 0);
    }
    AA.applyAreaFilter = applyAreaFilter;
    function reapplyFilter(selector) {
        const area = typeof selector === "string" ? AA.$(selector) : selector;
        if (area)
            applyAreaFilter(area);
    }
    AA.reapplyFilter = reapplyFilter;
    function initFilterAreas() {
        AA.$$("[data-filter-area]").forEach((area) => {
            const buttons = AA.$$("[data-filter]", area);
            buttons.forEach((btn) => {
                btn.addEventListener("click", () => {
                    buttons.forEach((b) => b.classList.remove("active"));
                    btn.classList.add("active");
                    applyAreaFilter(area);
                });
            });
            const search = AA.$("[data-filter-search]", area);
            if (search)
                search.addEventListener("input", () => applyAreaFilter(area));
            applyAreaFilter(area);
        });
    }
    AA.initFilterAreas = initFilterAreas;
})(AA || (AA = {}));
/* ============================================================
   Aid Amena — shared UI: toast, modal, lightbox, CSV export
   ============================================================ */
var AA;
(function (AA) {
    let toastTimer = 0;
    function toast(message) {
        let el = AA.$("#aa-toast");
        if (!el) {
            el = document.createElement("div");
            el.id = "aa-toast";
            el.className = "toast";
            el.innerHTML = '<span class="ms">check_circle</span><span class="js-msg"></span>';
            document.body.appendChild(el);
        }
        AA.$(".js-msg", el).textContent = message;
        el.classList.add("show");
        clearTimeout(toastTimer);
        toastTimer = setTimeout(() => el.classList.remove("show"), 2800);
    }
    AA.toast = toast;
    function openModal(id) {
        const m = document.getElementById(id);
        if (!m)
            return;
        m.classList.add("open");
        document.body.style.overflow = "hidden";
        const focusable = m.querySelector("input, textarea, select, button");
        if (focusable)
            setTimeout(() => focusable.focus(), 60);
    }
    AA.openModal = openModal;
    function closeModal(el) {
        const m = el && el.classList ? el.closest(".modal-backdrop") : null;
        if (!m)
            return;
        m.classList.remove("open");
        if (!AA.$(".modal-backdrop.open"))
            document.body.style.overflow = "";
    }
    AA.closeModal = closeModal;
    function exportTable(tableId) {
        const table = document.getElementById(tableId);
        if (!table)
            return;
        const rows = AA.$$("tr", table).filter((tr) => !tr.classList.contains("is-filtered-out"));
        const csv = rows
            .map((tr) => AA.$$("th,td", tr)
            .map((cell) => {
            const text = cell.innerText.replace(/\s+/g, " ").trim().replace(/"/g, '""');
            return '"' + text + '"';
        })
            .join(","))
            .join("\r\n");
        const blob = new Blob(["\ufeff" + csv], { type: "text/csv;charset=utf-8;" });
        const url = URL.createObjectURL(blob);
        const a = document.createElement("a");
        a.href = url;
        a.download = "aid-amena-export.csv";
        document.body.appendChild(a);
        a.click();
        a.remove();
        URL.revokeObjectURL(url);
        toast(AA.t("CSV exported", "تم تصدير ملف CSV"));
    }
    AA.exportTable = exportTable;
    function openLightbox(src, alt) {
        const lb = AA.$("#lightbox");
        const img = AA.$("#lightbox-img");
        if (!lb || !img)
            return;
        img.src = src;
        img.alt = alt || "Document";
        lb.classList.add("open");
    }
    AA.openLightbox = openLightbox;
})(AA || (AA = {}));
/* ============================================================
   Aid Amena — admin console behaviour
   (users, artisans, services, orders, payments, reviews,
    complaints, settings)
   ============================================================ */
var AA;
(function (AA) {
    /* ---------------- Order side panel ---------------- */
    function selectOrder(row) {
        AA.$$("tr[data-order]").forEach((r) => r.classList.remove("is-selected"));
        row.classList.add("is-selected");
        const map = {
            id: "#side-order-id",
            title: "#side-order-title",
            sub: "#side-order-sub",
            tech: "#side-tech-name",
            loc: "#side-tech-loc",
            photo: "#side-tech-photo",
            status: "#side-order-status",
        };
        const data = row.dataset;
        const setText = (sel, val) => {
            const el = AA.$(sel);
            if (el && val)
                el.textContent = val;
        };
        setText(map.id, data.order);
        setText(map.title, AA.lang() === "ar" && data.titleAr ? data.titleAr : data.title);
        setText(map.sub, AA.lang() === "ar" && data.subAr ? data.subAr : data.sub);
        setText(map.tech, data.tech);
        setText(map.loc, data.loc);
        const photo = AA.$(map.photo);
        if (photo && data.photo)
            photo.src = data.photo;
        const status = AA.$(map.status);
        if (status && data.statusLabel) {
            const green = /progress|completed/i.test(data.filterValue || "");
            const amber = /pending/i.test(data.filterValue || "");
            status.className = "status " + (green ? "status-green" : amber ? "status-amber" : "status-red");
            status.innerHTML = '<span class="dot"></span>' + data.statusLabel;
        }
    }
    AA.selectOrder = selectOrder;
    /* ---------------- Users: add account ---------------- */
    function initUsers() {
        const form = AA.$("#add-user-form");
        if (!form)
            return;
        form.addEventListener("submit", (e) => {
            e.preventDefault();
            const fd = new FormData(form);
            const name = (fd.get("name") || "").toString().trim();
            const phone = (fd.get("phone") || "").toString().trim();
            const email = (fd.get("email") || "").toString().trim();
            const role = (fd.get("role") || "Customer").toString();
            const zone = (fd.get("zone") || "Cairo").toString();
            if (!name || !phone) {
                AA.toast(AA.t("Name and phone are required", "الاسم ورقم الهاتف مطلوبان"));
                return;
            }
            const tbody = AA.$("#users-body");
            if (tbody) {
                const tr = document.createElement("tr");
                tr.dataset.role = role.toLowerCase();
                tr.dataset.filterValue = role.toLowerCase();
                tr.innerHTML =
                    '<td><div class="cell-user"><span class="initials">' +
                        AA.escapeHtml(name
                            .split(" ")
                            .map((p) => p[0])
                            .slice(0, 2)
                            .join("")
                            .toUpperCase()) +
                        '</span><div><div class="name">' +
                        AA.escapeHtml(name) +
                        ' <span class="verified"><span class="ms">verified</span>' +
                        AA.t("Verified", "موثّق") +
                        '</span></div><div class="sub"><span class="ms">location_on</span>' +
                        AA.escapeHtml(zone) +
                        "</div></div></div></td>" +
                        '<td><div class="name" style="font-size:13px">' +
                        AA.escapeHtml(phone) +
                        '</div><div class="sub">' +
                        AA.escapeHtml(email || "—") +
                        "</div></td>" +
                        '<td><span class="pill pill-outline"><span class="ms">person</span>' +
                        AA.escapeHtml(role) +
                        "</span></td>" +
                        '<td><div class="name" style="font-size:12.5px">30 Nov 2026</div><div class="sub">' +
                        AA.t("Active now", "نشط الآن") +
                        "</div></td>" +
                        '<td class="num">0 <span class="muted" style="font-size:10px">' +
                        AA.t("orders", "طلب") +
                        "</span></td>" +
                        '<td><span class="status status-green" data-user-status><span class="dot"></span>' +
                        AA.t("Active", "نشط") +
                        "</span></td>" +
                        '<td class="num"><div style="display:flex;gap:6px;justify-content:flex-end"><button class="btn btn-sm btn-soft" data-action="view-user">' +
                        AA.t("Details", "التفاصيل") +
                        '</button><button class="btn btn-sm btn-danger" data-action="suspend-user">' +
                        AA.t("Suspend", "إيقاف") +
                        "</button></div></td>";
                tbody.prepend(tr);
            }
            const total = AA.$("#total-users");
            if (total)
                total.textContent = "1,249";
            form.reset();
            AA.closeModal(form);
            AA.toast(AA.t("New account created successfully", "تم إنشاء الحساب الجديد بنجاح"));
            AA.reapplyFilter("#usersArea");
        });
    }
    /* ---------------- Services ---------------- */
    function initServices() {
        const viewButtons = AA.$$("[data-service-view]");
        const grid = AA.$("#serviceGrid");
        const tableWrap = AA.$("#serviceTable");
        if (viewButtons.length) {
            viewButtons.forEach((btn) => {
                btn.addEventListener("click", () => {
                    viewButtons.forEach((b) => b.classList.remove("active"));
                    btn.classList.add("active");
                    const gridView = btn.dataset.serviceView === "grid";
                    if (grid)
                        grid.classList.toggle("hide", !gridView);
                    if (tableWrap)
                        tableWrap.classList.toggle("hide", gridView);
                });
            });
        }
        const form = AA.$("#service-form");
        if (form) {
            form.addEventListener("submit", (e) => {
                e.preventDefault();
                const fd = new FormData(form);
                const name = (fd.get("name") || "").toString().trim();
                const price = (fd.get("price") || "0").toString();
                if (!name) {
                    AA.toast(AA.t("Service name is required", "اسم الخدمة مطلوب"));
                    return;
                }
                const editing = form.dataset.editing;
                if (editing) {
                    const card = document.getElementById(editing);
                    if (card) {
                        AA.$(".service-name", card).textContent = name;
                        AA.$(".price-val", card).innerHTML = price + " <small>EGP</small>";
                        AA.$(".service-desc", card).textContent = (fd.get("desc") || "").toString() || AA.$(".service-desc", card).textContent;
                    }
                    AA.toast(AA.t("Service updated", "تم تحديث الخدمة"));
                }
                else {
                    const gridEl = AA.$("#serviceGrid");
                    if (gridEl) {
                        const cat = (fd.get("category") || "Sanitary & Wet").toString();
                        const desc = (fd.get("desc") || "").toString();
                        const card = document.createElement("article");
                        card.className = "card service-card";
                        card.id = "svc-" + Date.now();
                        card.setAttribute("data-filter-item", "");
                        card.dataset.filterValue = "all";
                        card.innerHTML =
                            '<div class="service-head">' +
                                '<span class="service-icon"><span class="ms">handyman</span></span>' +
                                '<span class="toggle-wrap"><span data-service-state>' +
                                AA.t("Active", "مفعّلة") +
                                '</span><button class="switch on" type="button" role="switch" aria-checked="true" data-action="toggle-service"></button></span>' +
                                "</div>" +
                                '<div class="service-name-line"><h3 class="service-name">' +
                                AA.escapeHtml(name) +
                                "</h3>" +
                                '<span class="service-code">NEW</span></div>' +
                                '<p class="service-desc">' +
                                AA.escapeHtml(desc || AA.t("Pending description.", "الوصف قيد الإضافة.")) +
                                "</p>" +
                                '<div class="service-tags"><span class="pill">' +
                                AA.escapeHtml(cat) +
                                '</span><span class="pill more">+0 ' +
                                AA.t("sub-tasks", "مهام فرعية") +
                                "</span></div>" +
                                '<div class="service-price"><div><div class="price-label">' +
                                AA.t("Base Tariff", "سعر الأساس") +
                                '</div><div class="price-val">' +
                                AA.escapeHtml(price) +
                                " <small>EGP</small></div></div>" +
                                '<div class="sub-count"><span>' +
                                AA.t("Sub-services", "الخدمات الفرعية") +
                                "</span><b>0 Services</b></div></div>" +
                                '<button class="service-edit" type="button" data-edit-service><span class="ms">tune</span>' +
                                AA.t("Edit Prices & Sub-services", "تعديل الأسعار والخدمات الفرعية") +
                                "</button>";
                        gridEl.appendChild(card);
                    }
                    AA.toast(AA.t("Service submitted for catalog review", "تم إرسال الخدمة لمراجعة الكتالوج"));
                }
                AA.reapplyFilter("#servicesArea");
                AA.closeModal(form);
            });
        }
        document.addEventListener("click", (e) => {
            const btn = e.target.closest("[data-edit-service]");
            if (!btn)
                return;
            const card = btn.closest(".service-card");
            if (!card)
                return;
            const name = AA.$(".service-name", card).textContent.trim();
            const price = AA.$(".price-val", card).textContent.replace(/[^\d.]/g, "");
            const desc = AA.$(".service-desc", card).textContent.trim();
            if (form) {
                form.dataset.editing = card.id;
                form.elements.name.value = name;
                form.elements.price.value = price;
                form.elements.desc.value = desc;
            }
            AA.openModal("serviceModal");
        });
        const addBtn = AA.$('[data-open-modal="serviceModal"]');
        if (addBtn && form) {
            addBtn.addEventListener("click", () => {
                form.dataset.editing = "";
                form.reset();
            });
        }
    }
    /* ---------------- Settings ---------------- */
    function initSettings() {
        const range = AA.$("#commissionRange");
        if (range) {
            const rateOut = AA.$("#commissionRate");
            const commissionOut = AA.$("#calcCommission");
            const netOut = AA.$("#calcNet");
            const barA = AA.$("#calcBarA");
            const barB = AA.$("#calcBarB");
            const update = () => {
                const rate = Number(range.value);
                range.style.setProperty("--fill", Math.min(100, (rate / 50) * 100) + "%");
                if (rateOut)
                    rateOut.textContent = rate;
                if (commissionOut)
                    commissionOut.textContent = "EGP " + AA.fmtNum((1000 * rate) / 100);
                if (netOut)
                    netOut.textContent = "EGP " + AA.fmtNum(1000 - (1000 * rate) / 100);
                if (barA)
                    barA.style.width = rate + "%";
                if (barB)
                    barB.style.width = Math.max(0, 100 - rate) + "%";
            };
            range.addEventListener("input", update);
            update();
        }
        const banner = AA.$("#bannerText");
        const preview = AA.$("#bannerPreview");
        const count = AA.$("#bannerCount");
        if (banner) {
            const updateBanner = () => {
                const val = banner.value;
                if (preview)
                    preview.textContent = val.trim() || AA.t("Your announcement preview appears here…", "معاينة إعلانك تظهر هنا…");
                if (count)
                    count.textContent = val.length + "/160 " + AA.t("chars", "حرفًا");
            };
            banner.addEventListener("input", updateBanner);
            updateBanner();
        }
        const bannerToggle = AA.$("#bannerToggle");
        if (bannerToggle) {
            bannerToggle.addEventListener("click", () => {
                const on = bannerToggle.classList.toggle("on");
                const label = AA.$("#bannerToggleLabel");
                if (label)
                    label.textContent = on ? AA.t("Broadcast Live", "بث مباشر") : AA.t("Broadcast Off", "البث متوقف");
                const status = AA.$("#bannerStatus");
                if (status) {
                    status.textContent = on ? AA.t("Broadcasting Live", "بث مباشر") : AA.t("Paused", "متوقف");
                    status.className = "pill " + (on ? "pill-mint" : "pill-soft");
                }
            });
        }
    }
    function initAdmin() {
        if (!AA.$(".admin-page") && !AA.$(".dock") && !AA.$("body[data-role='admin']"))
            return;
        initUsers();
        initServices();
        initSettings();
    }
    AA.initAdmin = initAdmin;
    /* ---------------- Admin action handlers ---------------- */
    function handleAdminAction(el) {
        const action = el.dataset.action;
        if (action === "toast") {
            AA.toast(AA.t(el.dataset.toastEn || "Action completed", el.dataset.toastAr || "تم تنفيذ الإجراء"));
            return true;
        }
        if (action === "focus-search") {
            const area = el.closest("main") || document;
            const input = AA.$("[data-filter-search]", area);
            if (input) {
                input.focus();
                input.scrollIntoView({ behavior: "smooth", block: "center" });
            }
            return true;
        }
        if (action === "open-doc") {
            AA.openLightbox(el.dataset.doc || "", el.dataset.docAlt || "Document");
            return true;
        }
        if (action === "close-lightbox") {
            const lb = AA.$("#lightbox");
            if (lb)
                lb.classList.remove("open");
            return true;
        }
        if (action === "suspend-user" || action === "reactivate-user") {
            const row = el.closest("tr");
            const status = AA.$("[data-user-status]", row);
            const suspend = action === "suspend-user";
            if (status) {
                status.className = "status " + (suspend ? "status-red" : "status-green");
                status.innerHTML = '<span class="dot"></span>' + (suspend ? AA.t("Suspended", "موقوف") : AA.t("Active", "نشط"));
            }
            el.dataset.action = suspend ? "reactivate-user" : "suspend-user";
            el.textContent = suspend ? AA.t("Reactivate", "إعادة تفعيل") : AA.t("Suspend", "إيقاف");
            el.className = suspend ? "btn btn-sm btn-accent" : "btn btn-sm btn-danger";
            AA.toast(suspend ? AA.t("Account suspended", "تم إيقاف الحساب") : AA.t("Account reactivated", "تمت إعادة تفعيل الحساب"));
            return true;
        }
        if (action === "view-user") {
            AA.toast(AA.t("Opening account file…", "جارٍ فتح ملف الحساب…"));
            return true;
        }
        if (action === "toggle-service") {
            const card = el.closest(".service-card");
            if (!card)
                return true;
            const on = el.classList.toggle("on");
            card.classList.toggle("paused", !on);
            const label = AA.$("[data-service-state]", card);
            if (label)
                label.textContent = on ? AA.t("Active", "نشط") : AA.t("Paused", "متوقف");
            AA.toast(on ? AA.t("Service activated", "تم تفعيل الخدمة") : AA.t("Service paused", "تم إيقاف الخدمة"));
            return true;
        }
        if (action === "toggle-switch") {
            el.classList.toggle("on");
            const label = el.dataset.labelTarget ? AA.$(el.dataset.labelTarget) : null;
            if (label)
                label.textContent = el.classList.contains("on") ? AA.t("Enabled", "مُفعّل") : AA.t("Disabled", "معطّل");
            return true;
        }
        if (action === "approve-artisan" || action === "reject-artisan") {
            const card = el.closest(".artisan-card");
            if (!card)
                return true;
            const approve = action === "approve-artisan";
            card.dataset.filterValue = approve ? "approved" : "rejected";
            card.classList.add(approve ? "is-approved" : "is-rejected");
            AA.$$(".card-actions .btn", card).forEach((b) => {
                b.disabled = true;
            });
            const actions = AA.$(".card-actions", card);
            if (actions) {
                actions.innerHTML =
                    '<span class="status ' +
                        (approve ? "status-green" : "status-red") +
                        '"><span class="dot"></span>' +
                        (approve ? AA.t("Approved", "تمت الموافقة") : AA.t("Rejected", "مرفوض")) +
                        "</span>";
                actions.style.justifyContent = "center";
            }
            AA.reapplyFilter("#artisanArea");
            AA.toast(approve
                ? AA.t("Artisan approved and notified", "تمت الموافقة على الحرفي وإشعاره")
                : AA.t("Artisan rejected — reason requested", "تم رفض الحرفي — طُلب بيان السبب"));
            return true;
        }
        if (action === "hide-review" || action === "restore-review") {
            const card = el.closest(".review-card");
            if (!card)
                return true;
            const hide = action === "hide-review";
            card.dataset.filterValue = hide ? "hidden" : "published";
            const state = AA.$("[data-review-state]", card);
            if (state) {
                state.className = "status " + (hide ? "status-grey" : "status-green");
                state.innerHTML = '<span class="dot"></span>' + (hide ? AA.t("Hidden", "مخفي") : AA.t("Live", "منشور"));
            }
            el.dataset.action = hide ? "restore-review" : "hide-review";
            el.innerHTML =
                '<span class="ms">' + (hide ? "undo" : "visibility_off") + "</span>" + (hide ? AA.t("Restore Review", "إظهار التقييم") : AA.t("Hide Review", "إخفاء التقييم"));
            AA.reapplyFilter("#reviewArea");
            AA.toast(hide ? AA.t("Review hidden from public profile", "تم إخفاء التقييم من الملف العام") : AA.t("Review restored", "تم إظهار التقييم"));
            return true;
        }
        if (action === "select-outcome") {
            const group = el.closest(".outcomes");
            if (!group)
                return true;
            AA.$$(".outcome", group).forEach((b) => b.classList.remove("active"));
            el.classList.add("active");
            return true;
        }
        if (action === "submit-decision") {
            const decision = el.closest(".decision");
            const card = el.closest(".dispute");
            const note = AA.$(".decision-form input", decision);
            if (!note || note.value.trim().length < 5) {
                if (note) {
                    note.focus();
                    note.style.borderColor = "#f25c5c";
                    setTimeout(() => (note.style.borderColor = ""), 1600);
                }
                AA.toast(AA.t("Add a short explanation before submitting", "أضف توضيحًا مختصرًا قبل الإرسال"));
                return true;
            }
            const outcome = AA.$(".outcome.active", decision);
            const outcomeText = outcome ? outcome.textContent.trim() : AA.t("Resolved", "تم الحل");
            card.classList.add("resolved");
            card.dataset.filterValue = "resolved";
            const banner = AA.$(".resolved-banner", card);
            if (banner) {
                banner.classList.remove("hide");
                const title = AA.$(".t", banner);
                if (title)
                    title.textContent = AA.t("Settled: " + outcomeText, "تمت التسوية: " + outcomeText);
            }
            const status = AA.$(".dispute-top .status", card);
            if (status) {
                status.className = "status status-green";
                status.innerHTML = '<span class="dot"></span>' + AA.t("Resolved", "تم الحل");
            }
            AA.reapplyFilter("#complaintArea");
            AA.toast(AA.t("Decision issued — both parties notified", "تم إصدار القرار وإشعار الطرفين"));
            return true;
        }
        if (action === "close-case") {
            AA.toast(AA.t("Case file archived", "تم أرشفة ملف الشكوى"));
            return true;
        }
        if (action === "call-tech") {
            AA.toast(AA.t("Connecting secure dispatch line…", "جارٍ الاتصال بخط التشغيل الآمن…"));
            return true;
        }
        if (action === "manage-dispatch") {
            AA.toast(AA.t("Dispatch console opened for #ORD-4821", "تم فتح وحدة إدارة الطلب #ORD-4821"));
            return true;
        }
        if (action === "add-service") {
            AA.toast(AA.t("Service draft saved", "تم حفظ مسودة الخدمة"));
            return true;
        }
        if (action === "save-settings") {
            AA.toast(AA.t("Platform settings saved to Cairo ledger", "تم حفظ إعدادات المنصة في سجل القاهرة"));
            const log = AA.$("#audit-id");
            if (log) {
                const id = "#EG-" + Math.floor(100000 + Math.random() * 899999);
                log.textContent = AA.t("All changes logged to Cairo Admin Ledger • Audit Trail ID " + id, "كل التغييرات مسجلة في سجل إدارة القاهرة • رقم التتبع " + id);
            }
            return true;
        }
        if (action === "discard-settings") {
            location.reload();
            return true;
        }
        return false;
    }
    AA.handleAdminAction = handleAdminAction;
})(AA || (AA = {}));
/* ============================================================
   Aid Amena — customer / artisan / auth / public behaviour
   All data on the pages is static design content; wire each
   submit handler to your .NET endpoints (see README).
   ============================================================ */
var AA;
(function (AA) {
    let pendingOffer = null;
    /* ---------------- Auth forms ---------------- */
    function initAuthForms() {
        AA.$$("[data-auth-form]").forEach((form) => {
            form.addEventListener("submit", (e) => {
                e.preventDefault();
                const missing = AA.$$("[required]", form).filter((f) => !String(f.value || "").trim());
                if (missing.length) {
                    missing[0].focus();
                    AA.toast(AA.t("Please complete the required fields", "من فضلك أكمل الحقول المطلوبة"));
                    return;
                }
                const redirect = form.dataset.redirect;
                if (redirect) {
                    const msg = form.dataset.redirectToast;
                    if (msg)
                        AA.toast(msg);
                    window.location.href = redirect;
                }
                else {
                    AA.toast(AA.t("Design preview — connect this form to your .NET endpoint", "معاينة تصميم — اربط النموذج بنقطة النهاية في .NET"));
                }
            });
        });
        AA.$$("[data-reveal]").forEach((btn) => {
            btn.addEventListener("click", () => {
                const input = document.getElementById(btn.dataset.reveal);
                if (!input)
                    return;
                const show = input.type === "password";
                input.type = show ? "text" : "password";
                const icon = btn.querySelector(".ms");
                if (icon)
                    icon.textContent = show ? "visibility_off" : "visibility";
                btn.setAttribute("aria-label", show ? "Hide password" : "Show password");
            });
        });
    }
    /* ---------------- OTP ---------------- */
    function initOtp() {
        AA.$$("[data-otp]").forEach((wrap) => {
            if (wrap.hasAttribute("data-otp-custom")) return;
            const inputs = AA.$$("input", wrap);
            inputs.forEach((input, i) => {
                input.addEventListener("input", () => {
                    input.value = input.value.replace(/\D/g, "").slice(-1);
                    if (input.value && inputs[i + 1])
                        inputs[i + 1].focus();
                    if (inputs.every((x) => x.value)) {
                        const done = wrap.dataset.onComplete;
                        if (done) {
                            const el = AA.$(done);
                            if (el)
                                el.focus();
                        }
                    }
                });
                input.addEventListener("keydown", (e) => {
                    if (e.key === "Backspace" && !input.value && inputs[i - 1])
                        inputs[i - 1].focus();
                });
                input.addEventListener("paste", (e) => {
                    const text = ((e.clipboardData || window.clipboardData).getData("text") || "").replace(/\D/g, "");
                    if (!text)
                        return;
                    e.preventDefault();
                    text.split("").forEach((d, idx) => {
                        if (inputs[idx])
                            inputs[idx].value = d;
                    });
                    const last = Math.min(text.length, inputs.length) - 1;
                    if (inputs[last])
                        inputs[last].focus();
                });
            });
        });
    }
    /* ---------------- Wizard (multi-step forms) ---------------- */
    function initWizards() {
        AA.$$("[data-wizard]").forEach((wizard) => {
            const panes = AA.$$("[data-wpane]", wizard);
            const steps = AA.$$("[data-wstep]", wizard);
            const bar = AA.$("[data-wizard-progress]", wizard);
            const nextBtns = AA.$$("[data-wizard-next]", wizard);
            const backBtns = AA.$$("[data-wizard-back]", wizard);
            const submitBtns = AA.$$("[data-wizard-submit]", wizard);
            let current = Number(wizard.dataset.currentStep) || 1;
            const render = () => {
                panes.forEach((p) => p.classList.toggle("hide", Number(p.dataset.wpane) !== current));
                steps.forEach((s) => {
                    const idx = Number(s.dataset.wstep);
                    s.classList.toggle("active", idx === current);
                    s.classList.toggle("done", idx < current);
                });
                if (bar)
                    bar.style.width = (current - 1) / (panes.length - 1) * 100 + "%";
                nextBtns.forEach((b) => b.classList.toggle("hide", current === panes.length));
                submitBtns.forEach((b) => b.classList.toggle("hide", current !== panes.length));
                backBtns.forEach((b) => b.classList.toggle("hide", current === 1));
                window.scrollTo({ top: 0, behavior: "smooth" });
            };
            nextBtns.forEach((b) => b.addEventListener("click", () => {
                const pane = panes[current - 1];
                const missing = AA.$$("[required]", pane).filter((f) => !String(f.value || "").trim());
                if (missing.length) {
                    missing[0].focus();
                    AA.toast(AA.t("Please complete this step first", "أكمل هذه الخطوة أولًا"));
                    return;
                }
                current = Math.min(panes.length, current + 1);
                render();
            }));
            backBtns.forEach((b) => b.addEventListener("click", () => {
                current = Math.max(1, current - 1);
                render();
            }));
            render();
        });
    }
    /* ---------------- Photo uploader ---------------- */
    function initUploaders() {
        AA.$$("[data-upload]").forEach((tile) => {
            const input = AA.$("input[type=file]", tile);
            if (!input)
                return;
            input.addEventListener("change", () => {
                const file = input.files && input.files[0];
                let preview = AA.$(".upload-preview", tile);
                if (!file) return;
                if (!/^image\//.test(file.type)) { input.value = ""; return; }
                if (!preview) {
                    preview = document.createElement("div");
                    preview.className = "upload-preview";
                    tile.appendChild(preview);
                }
                preview.innerHTML = "";
                const img = document.createElement("img");
                img.alt = file.name;
                img.src = URL.createObjectURL(file);
                const remove = document.createElement("button");
                remove.type = "button";
                remove.className = "upload-remove";
                remove.setAttribute("aria-label", "Remove selected file");
                remove.innerHTML = '<span class="ms">close</span>';
                remove.addEventListener("click", (ev) => {
                    ev.preventDefault();
                    ev.stopPropagation();
                    URL.revokeObjectURL(img.src);
                    input.value = "";
                    preview.remove();
                    tile.classList.remove("has-file");
                });
                preview.append(img, remove);
                tile.classList.add("has-file");
            });
        });
    }
    /* ---------------- Chat composer (no auto replies) ---------------- */
    function initChat() {
        AA.$$("[data-chat-form]").forEach((form) => {
            const list = AA.$(form.dataset.chatForm);
            const input = AA.$("input, textarea", form);
            form.addEventListener("submit", (e) => {
                e.preventDefault();
                const text = String(input.value || "").trim();
                if (!text || !list)
                    return;
                const bubble = document.createElement("div");
                bubble.className = "bubble me";
                bubble.textContent = text;
                list.appendChild(bubble);
                input.value = "";
                list.scrollTop = list.scrollHeight;
            });
        });
    }
    /* ---------------- Star rating input ---------------- */
    function initStars() {
        AA.$$("[data-rate]").forEach((wrap) => {
            const buttons = AA.$$("button", wrap);
            const out = wrap.dataset.rateOut ? AA.$(wrap.dataset.rateOut) : null;
            buttons.forEach((b, i) => {
                b.addEventListener("click", () => {
                    buttons.forEach((x, j) => x.classList.toggle("on", j <= i));
                    if (out)
                        out.textContent = String(i + 1) + ".0";
                });
            });
        });
    }
    /* ---------------- Simple tab groups ---------------- */
    function initTabs() {
        AA.$$("[data-tabs]").forEach((group) => {
            const buttons = AA.$$("[data-tab]", group);
            buttons.forEach((btn) => {
                btn.addEventListener("click", () => {
                    buttons.forEach((b) => b.classList.remove("active"));
                    btn.classList.add("active");
                    AA.$$("[data-panel]", group).forEach((p) => p.classList.toggle("hide", p.dataset.panel !== btn.dataset.tab));
                });
            });
        });
    }
    /* ---------------- Misc ---------------- */
    function initCopy() {
        document.addEventListener("click", (e) => {
            const btn = e.target.closest("[data-copy]");
            if (!btn)
                return;
            const text = btn.dataset.copy || "";
            if (navigator.clipboard)
                navigator.clipboard.writeText(text);
            AA.toast(AA.t("Copied to clipboard", "تم النسخ"));
        });
    }
    function initTopbarShadow() {
        const nav = AA.$(".pubnav");
        if (!nav)
            return;
        const onScroll = () => nav.classList.toggle("scrolled", window.scrollY > 8);
        window.addEventListener("scroll", onScroll, { passive: true });
        onScroll();
    }
    function initMaterials() {
        const root = AA.$("[data-materials]");
        if (!root)
            return;
        const total = () => {
            let sum = 0;
            AA.$$(".material-row", root).forEach((row) => {
                const qty = AA.$('input[name="qty"]', row);
                const cost = AA.$('input[name="cost"]', row);
                sum += Number((qty && qty.value) || 0) * Number((cost && cost.value) || 0);
            });
            const out = AA.$("#materialsTotal");
            if (out)
                out.textContent = "EGP " + sum.toLocaleString("en-US");
        };
        root.addEventListener("input", total);
        total();
    }
    function initPortal() {
        initAuthForms();
        initOtp();
        initWizards();
        initUploaders();
        initChat();
        initStars();
        initTabs();
        initCopy();
        initTopbarShadow();
        initMaterials();
    }
    AA.initPortal = initPortal;
    /* ---------------- Portal action handlers ---------------- */
    function handlePortalAction(el) {
        const action = el.dataset.action;
        if (action === "go") {
            if (el.dataset.href)
                window.location.href = el.dataset.href;
            return true;
        }
        if (action === "demo") {
            AA.toast(AA.t(el.dataset.toastEn || "Design preview — connect this action to your .NET API", el.dataset.toastAr || "معاينة تصميم — اربط هذا الإجراء بواجهة .NET"));
            return true;
        }
        if (action === "accept-offer") {
            const card = el.closest(".offer-card");
            if (!card)
                return true;
            pendingOffer = card;
            const fill = (sel, val) => {
                const node = AA.$(sel);
                if (node)
                    node.textContent = val;
            };
            fill("#acceptName", card.dataset.offerName || "");
            fill("#acceptPrice", card.dataset.offerPrice || "");
            fill("#acceptEta", AA.t(card.dataset.offerEta || "", card.dataset.offerEtaAr || card.dataset.offerEta || ""));
            const avatar = AA.$("#acceptAvatar");
            const thumb = AA.$("img.thumb", card);
            if (avatar && thumb)
                avatar.src = thumb.src;
            AA.openModal("acceptModal");
            return true;
        }
        if (action === "confirm-offer") {
            const card = pendingOffer;
            AA.closeModal(el);
            pendingOffer = null;
            if (!card)
                return true;
            AA.$$(".offer-card").forEach((c) => {
                c.classList.remove("accepted");
                AA.$$(".btn", c).forEach((b) => (b.disabled = false));
            });
            card.classList.add("accepted");
            AA.$$(".btn", card).forEach((b) => (b.disabled = true));
            const badge = AA.$("[data-offer-state]", card);
            if (badge) {
                badge.className = "pill pill-mint";
                badge.textContent = AA.t("Selected", "تم الاختيار");
            }
            const status = AA.$("#requestStatus");
            if (status) {
                status.className = "status status-green";
                status.innerHTML = '<span class="dot"></span>' + AA.t("Scheduled", "اتجدول");
            }
            const waiting = AA.$("[data-tl-waiting]");
            if (waiting) {
                waiting.classList.remove("active");
                waiting.classList.add("done");
                const dot = AA.$(".tl-dot", waiting);
                if (dot)
                    dot.innerHTML = '<span class="ms">check</span>';
                const title = AA.$(".tl-body b", waiting);
                if (title)
                    title.textContent = AA.t("Offer accepted", "تم قبول العرض");
                const sub = AA.$(".tl-body span", waiting);
                if (sub)
                    sub.textContent = (card.dataset.offerName || "") + " · " + (card.dataset.offerPrice || "");
            }
            const sched = AA.$("[data-tl-schedule]");
            if (sched) {
                sched.classList.add("active");
                const dot = AA.$(".tl-dot", sched);
                if (dot)
                    dot.innerHTML = '<span class="ms">event_available</span>';
                const sub = AA.$(".tl-body span", sched);
                if (sub)
                    sub.textContent = AA.t(card.dataset.offerEta || "", card.dataset.offerEtaAr || card.dataset.offerEta || "");
            }
            AA.toast(AA.t("Offer accepted — escrow will hold the amount", "تم قبول العرض — سيتم حجز المبلغ في الضمان"));
            return true;
        }
        if (action === "cancel-request") {
            AA.closeModal(el);
            const status = AA.$("#requestStatus");
            if (status) {
                status.className = "status status-red";
                status.innerHTML = '<span class="dot"></span>' + AA.t("Cancelled", "ملغي");
            }
            AA.$$(".offer-card .btn").forEach((b) => (b.disabled = true));
            AA.toast(AA.t("Request cancelled — nothing was charged", "تم إلغاء الطلب — لم يتم خصم أي مبلغ"));
            return true;
        }
        if (action === "submit-offer") {
            const form = el.closest("form");
            if (form) {
                const rate = form.querySelector('[name="rate"]');
                if (rate && !String(rate.value || "").trim()) {
                    rate.focus();
                    AA.toast(AA.t("Enter your offer amount", "أدخل قيمة العرض"));
                    return true;
                }
            }
            const modal = el.closest(".modal-backdrop");
            if (modal)
                AA.closeModal(el);
            const card = AA.$("#artisanRequestCard");
            if (card) {
                const state = AA.$("[data-request-state]", card);
                if (state) {
                    state.textContent = AA.t("Offer sent", "تم إرسال العرض");
                    state.className = "status status-amber";
                    state.innerHTML = '<span class="dot"></span>' + AA.t("Offer sent", "تم إرسال العرض");
                }
                AA.$$(".btn", card).forEach((b) => (b.disabled = true));
            }
            AA.toast(AA.t("Offer submitted to the customer", "تم إرسال عرضك للعميل"));
            return true;
        }
        if (action === "toggle-availability") {
            const on = el.classList.toggle("on");
            el.setAttribute("aria-checked", on ? "true" : "false");
            const label = el.dataset.labelTarget ? AA.$(el.dataset.labelTarget) : null;
            if (label)
                label.textContent = on ? AA.t("Online · accepting jobs", "متاح · يستقبل طلبات") : AA.t("Offline", "غير متاح");
            AA.toast(on ? AA.t("You are now available", "أنت متاح الآن") : AA.t("You are now offline", "أنت غير متاح الآن"));
            return true;
        }
        if (action === "favorite") {
            const on = el.classList.toggle("on");
            const icon = el.querySelector(".ms");
            if (icon)
                icon.classList.toggle("fill", on);
            AA.toast(on ? AA.t("Added to favorites", "تمت الإضافة للمفضلة") : AA.t("Removed from favorites", "تمت الإزالة من المفضلة"));
            return true;
        }
        if (action === "mark-read") {
            const row = el.closest(".notif-row");
            if (row)
                row.classList.remove("unread");
            return true;
        }
        if (action === "mark-all-read") {
            AA.$$(".notif-row").forEach((r) => r.classList.remove("unread"));
            AA.$$("[data-unread-count]").forEach((c) => (c.textContent = "0"));
            AA.toast(AA.t("All notifications marked as read", "تم تعليم كل الإشعارات كمقروءة"));
            return true;
        }
        if (action === "open-chat") {
            AA.openModal("chatModal");
            return true;
        }
        if (action === "call") {
            AA.toast(AA.t("Connecting secure call…", "جارٍ الاتصال الآمن…"));
            return true;
        }
        if (action === "logout") {
            window.location.href = el.dataset.href || "../index.html";
            return true;
        }
        if (action === "advance-job") {
            const timeline = el.closest(".job-card") ? AA.$(".job-steps", el.closest(".job-card")) : AA.$(".job-steps");
            if (timeline) {
                const active = AA.$(".job-step.active", timeline);
                if (active) {
                    active.classList.remove("active");
                    active.classList.add("done");
                    const next = active.nextElementSibling;
                    if (next && next.classList.contains("job-step"))
                        next.classList.add("active");
                }
            }
            const trail = AA.$(".timeline");
            if (trail) {
                const active = AA.$(".tl-item.active", trail);
                if (active) {
                    active.classList.remove("active");
                    active.classList.add("done");
                    const dot = AA.$(".tl-dot", active);
                    if (dot)
                        dot.innerHTML = '<span class="ms">check</span>';
                    const sub = AA.$(".tl-body span", active);
                    if (sub)
                        sub.textContent = AA.t("Today", "النهاردة") + " · " + new Date().toLocaleTimeString("en-GB", { hour: "2-digit", minute: "2-digit" });
                    const next = active.nextElementSibling;
                    if (next && next.classList.contains("tl-item")) {
                        next.classList.add("active");
                        const nd = AA.$(".tl-dot", next);
                        if (nd)
                            nd.innerHTML = '<span class="ms">construction</span>';
                    }
                }
            }
            AA.toast(AA.t("Job status updated", "تم تحديث حالة الطلب"));
            return true;
        }
        if (action === "add-material") {
            const root = AA.$("[data-materials]");
            if (!root)
                return true;
            const row = AA.$(".material-row", root);
            if (row) {
                const copy = row.cloneNode(true);
                AA.$$("input", copy).forEach((input) => {
                    if (input.name === "qty")
                        input.value = "1";
                    else if (input.name === "cost")
                        input.value = "0";
                    else
                        input.value = "";
                });
                root.appendChild(copy);
                const first = AA.$('input[name="material"]', copy);
                if (first)
                    first.focus();
                root.dispatchEvent(new Event("input", { bubbles: true }));
            }
            return true;
        }
        if (action === "remove-material") {
            const row = el.closest(".material-row");
            const root = row ? row.parentElement : null;
            if (row && root && AA.$$(".material-row", root).length > 1) {
                row.remove();
                root.dispatchEvent(new Event("input", { bubbles: true }));
            }
            return true;
        }
        if (action === "submit-extra-cost") {
            const modal = el.closest(".modal-backdrop");
            const amount = modal ? AA.$('input[name="extra-amount"]', modal) : null;
            if (amount && !String(amount.value || "").trim()) {
                amount.focus();
                AA.toast(AA.t("Enter the extra amount", "أدخل قيمة التكلفة الإضافية"));
                return true;
            }
            AA.closeModal(el);
            AA.toast(AA.t("Extra cost request sent — waiting for customer approval", "تم إرسال طلب التكلفة — في انتظار موافقة العميل"));
            return true;
        }
        if (action === "submit-review") {
            const wrap = el.closest("[data-review]");
            if (wrap) {
                const chosen = AA.$("[data-overall] .on", wrap);
                if (!chosen) {
                    AA.toast(AA.t("Pick a star rating first", "اختار تقييم بالنجوم الأول"));
                    return true;
                }
                AA.$$("button", wrap).forEach((b) => (b.disabled = true));
                const status = AA.$("#jobStatus");
                if (status) {
                    status.className = "status status-green";
                    status.innerHTML = '<span class="dot"></span>' + AA.t("Completed · rated", "مكتمل · تم التقييم");
                }
            }
            AA.toast(AA.t("Review submitted — thanks for helping the next customer", "تم إرسال التقييم — شكرًا لمساعدتك العملاء الجايين"));
            return true;
        }
        if (action === "submit-report") {
            const form = el.closest("form");
            const reason = form ? form.querySelector("textarea, input") : null;
            if (reason && !String(reason.value || "").trim()) {
                reason.focus();
                AA.toast(AA.t("Tell us what went wrong", "اكتب لنا ما حدث"));
                return true;
            }
            const modal = el.closest(".modal-backdrop");
            if (modal)
                AA.closeModal(el);
            AA.toast(AA.t("Report received — support will follow up", "تم استلام البلاغ — سيتابع فريق الدعم"));
            return true;
        }
        return false;
    }
    AA.handlePortalAction = handlePortalAction;
})(AA || (AA = {}));
/* ============================================================
   Aid Amena — boot: wire shared behaviour on every page
   ============================================================ */
var AA;
(function (AA) {
    function wireDelegation() {
        document.addEventListener("click", (e) => {
            const opener = e.target.closest("[data-open-modal]");
            if (opener) {
                e.preventDefault();
                AA.openModal(opener.dataset.openModal);
                return;
            }
            const closer = e.target.closest("[data-close-modal]");
            if (closer) {
                e.preventDefault();
                AA.closeModal(closer);
                return;
            }
            if (e.target.classList && e.target.classList.contains("modal-backdrop")) {
                AA.closeModal(e.target);
                return;
            }
            const langBtn = e.target.closest(".lang button[data-lang]");
            if (langBtn) {
                AA.applyLanguage(langBtn.dataset.lang);
                return;
            }
            const actionEl = e.target.closest("[data-action]");
            if (actionEl) {
                if (AA.handleAdminAction(actionEl))
                    return;
                if (AA.handlePortalAction(actionEl))
                    return;
            }
            const orderRow = e.target.closest("tr[data-order]");
            if (orderRow && !e.target.closest("button, a"))
                AA.selectOrder(orderRow);
        });
        document.addEventListener("keydown", (e) => {
            if (e.key === "Escape") {
                const open = AA.$(".modal-backdrop.open");
                if (open)
                    AA.closeModal(open);
                const lb = AA.$(".lightbox.open");
                if (lb)
                    lb.classList.remove("open");
            }
        });
    }
    function initMotion() {
        if (window.matchMedia && window.matchMedia("(prefers-reduced-motion: reduce)").matches)
            return;
        document.documentElement.classList.add("aa-motion");
        const seen = new Set();
        const targets = [];
        AA.$$("main section, main .card, main .panel, main .live-card, main .req-card, main .job-card, main .table-card").forEach((el) => {
            if (seen.has(el) || el.closest(".modal-backdrop, .dock, .topbar"))
                return;
            seen.add(el);
            targets.push(el);
        });
        targets.forEach((el, i) => {
            el.classList.add("aa-reveal");
            el.style.transitionDelay = Math.min(i * 40, 240) + "ms";
        });
        if ("IntersectionObserver" in window) {
            const io = new IntersectionObserver((entries) => {
                entries.forEach((en) => {
                    if (!en.isIntersecting)
                        return;
                    en.target.classList.add("in");
                    io.unobserve(en.target);
                });
            }, { rootMargin: "0px 0px -5% 0px", threshold: 0.04 });
            targets.forEach((el) => io.observe(el));
        }
        else {
            targets.forEach((el) => el.classList.add("in"));
        }
        initCounters();
    }
    function initCounters() {
        AA.$$(".kpi-value").forEach((el) => {
            const walker = document.createTreeWalker(el, NodeFilter.SHOW_TEXT);
            let node = null;
            while (walker.nextNode()) {
                const t = walker.currentNode;
                if (/\d/.test(t.data)) {
                    node = t;
                    break;
                }
            }
            if (!node)
                return;
            const m = node.data.match(/^(.*?)(\d[\d,]*)(.*)$/);
            if (!m)
                return;
            const target = parseInt(m[2].replace(/,/g, ""), 10);
            if (!isFinite(target) || target < 100)
                return;
            const pre = m[1], post = m[3];
            const raw = node;
            const start = performance.now();
            const tick = (now) => {
                const p = Math.min(1, (now - start) / 950);
                const eased = 1 - Math.pow(1 - p, 3);
                raw.data = pre + Math.round(target * eased).toLocaleString("en-US") + post;
                if (p < 1)
                    requestAnimationFrame(tick);
            };
            raw.data = pre + "0" + post;
            requestAnimationFrame(tick);
        });
    }
    function initRegistrationLocation() {
        const root = AA.$("[data-registration-location]");
        if (!root) return;
        const governorate = AA.$('[data-location-select="governorate"]', root);
        const city = AA.$('[data-location-select="city"]', root);
        const village = AA.$('[data-location-select="village"]', root);
        const render = (select, placeholder) => {
            const selected = select.value;
            select.replaceChildren(new Option(placeholder, ""));
            (select.locationItems || []).forEach(item => {
                const label = AA.lang() === "ar" ? (item.nameAr || item.name) : item.name;
                select.add(new Option(label, item.id));
            });
            if (selected) select.value = selected;
            select.disabled = !select.locationItems?.length;
        };
        const fill = (select, items, placeholder) => {
            select.locationItems = items;
            select.locationPlaceholder = placeholder;
            render(select, placeholder);
        };
        const resetChild = (select, placeholder) => {
            select.locationItems = [];
            select.locationPlaceholder = placeholder;
            select.replaceChildren(new Option(placeholder, ""));
            select.disabled = true;
        };
        const loadOptions = async (url, select, placeholder) => {
            const response = await fetch(url, { credentials: "same-origin" });
            if (!response.ok) throw new Error("Could not load locations.");
            fill(select, await response.json(), placeholder);
        };
        document.addEventListener("click", event => {
            if (!event.target.closest("[data-lang]")) return;
            window.setTimeout(() => [governorate, city, village].forEach(select => render(select, select.locationPlaceholder || "Choose")), 0);
        });
        loadOptions("/Auth/Data/governorates", governorate, "Choose governorate")
            .catch(error => AA.toast(error.message || "Could not load governorates."));
        governorate.addEventListener("change", async () => {
            resetChild(city, "Choose city"); resetChild(village, "Choose village");
            if (!governorate.value) return;
            try { await loadOptions(`/Auth/Data/cities?governorateId=${encodeURIComponent(governorate.value)}`, city, "Choose city"); }
            catch (error) { AA.toast(error.message || "Could not load cities."); }
        });
        city.addEventListener("change", async () => {
            resetChild(village, "Choose village");
            if (!city.value) return;
            try { await loadOptions(`/Auth/Data/villages?cityId=${encodeURIComponent(city.value)}`, village, "Choose village"); }
            catch (error) { AA.toast(error.message || "Could not load villages."); }
        });
    }
    function boot() {
        AA.api.init();
        initRegistrationLocation();
        AA.applyLanguage(AA.lang());
        AA.initFilterAreas();
        AA.initAdmin();
        AA.initPortal();
        wireDelegation();
        initMotion();
        AA.$$("[data-export]").forEach((btn) => {
            btn.addEventListener("click", () => AA.exportTable(btn.dataset.export));
        });
        const greet = AA.$("#greet-name");
        if (greet)
            greet.textContent = localStorage.getItem("aa_user_name") || "Admin";
    }
    AA.boot = boot;
})(AA || (AA = {}));
window.AA = AA;
window.setLanguage = AA.setLanguage;
window.toast = AA.toast;
window.openModal = AA.openModal;
window.closeModal = AA.closeModal;
document.addEventListener("DOMContentLoaded", AA.boot);

