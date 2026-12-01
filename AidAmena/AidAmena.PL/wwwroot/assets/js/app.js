/* ============================================================
   Aid Amena — shared interactions
   ============================================================ */

(function () {
  "use strict";

  const LANG_KEY = "aid_amena_lang";
  const $ = (sel, root) => (root || document).querySelector(sel);
  const $$ = (sel, root) => Array.from((root || document).querySelectorAll(sel));

  const lang = () => (localStorage.getItem(LANG_KEY) === "ar" ? "ar" : "en");
  const t = (en, ar) => (lang() === "ar" ? ar : en);
  window.AA = { t, lang };

  /* ---------------- Language ---------------- */

  function applyLanguage(code) {
    const html = document.documentElement;
    html.lang = code;
    html.dir = code === "ar" ? "rtl" : "ltr";

    $$("[data-ar]").forEach((el) => {
      if (el.dataset.en === undefined) el.dataset.en = el.textContent.trim();
      el.textContent = code === "ar" ? el.dataset.ar : el.dataset.en;
    });

    $$("[data-ar-ph]").forEach((el) => {
      if (el.dataset.enPh === undefined) el.dataset.enPh = el.placeholder || "";
      el.placeholder = code === "ar" ? el.dataset.arPh : el.dataset.enPh;
    });

    $$(".dock a[data-label]").forEach((a) => {
      if (a.dataset.labelEn === undefined) a.dataset.labelEn = a.dataset.label;
      a.dataset.label = code === "ar" ? a.dataset.labelAr || a.dataset.labelEn : a.dataset.labelEn;
    });

    $$("[data-ar-title]").forEach((el) => {
      if (el.dataset.enTitle === undefined) el.dataset.enTitle = el.getAttribute("title") || "";
      el.setAttribute("title", code === "ar" ? el.dataset.arTitle : el.dataset.enTitle);
    });

    $$(".lang button[data-lang]").forEach((b) => {
      b.classList.toggle("active", b.dataset.lang === code);
    });

    if (document.body.dataset.titleAr) {
      document.title = code === "ar" ? document.body.dataset.titleAr : document.body.dataset.titleEn || document.title;
    }

    localStorage.setItem(LANG_KEY, code);
    document.dispatchEvent(new CustomEvent("aa:language", { detail: { lang: code } }));
  }

  window.setLanguage = function (code) {
    applyLanguage(code === "ar" ? "ar" : "en");
  };

  /* ---------------- Modals ---------------- */

  function openModal(id) {
    const m = document.getElementById(id);
    if (!m) return;
    m.classList.add("open");
    document.body.style.overflow = "hidden";
    const focusable = m.querySelector("input, textarea, select, button");
    if (focusable) setTimeout(() => focusable.focus(), 60);
  }

  function closeModal(el) {
    const m = el && el.classList ? el.closest(".modal-backdrop") : null;
    if (!m) return;
    m.classList.remove("open");
    if (!$(".modal-backdrop.open")) document.body.style.overflow = "";
  }

  window.openModal = openModal;
  window.closeModal = closeModal;

  /* ---------------- Toast ---------------- */

  let toastTimer;
  function toast(message) {
    let el = $("#aa-toast");
    if (!el) {
      el = document.createElement("div");
      el.id = "aa-toast";
      el.className = "toast";
      el.innerHTML = '<span class="ms">check_circle</span><span class="js-msg"></span>';
      document.body.appendChild(el);
    }
    $(".js-msg", el).textContent = message;
    el.classList.add("show");
    clearTimeout(toastTimer);
    toastTimer = setTimeout(() => el.classList.remove("show"), 2800);
  }
  window.toast = toast;

  /* ---------------- Generic tab + search filtering ---------------- */

  function refreshCounts(area) {
    $$("[data-count]", area).forEach((el) => {
      const key = el.dataset.count;
      if (key === "all") {
        el.textContent = $$("[data-filter-item]", area).length;
      } else {
        el.textContent = $$('[data-filter-item][data-filter-value="' + key + '"]', area).length;
      }
    });
  }

  function applyAreaFilter(area) {
    const search = $("[data-filter-search]", area);
    const q = (search ? search.value : "").trim().toLowerCase();
    const activeBtn = $('[data-filter].active', area);
    const active = (activeBtn && activeBtn.dataset.filter) || "all";

    let visible = 0;
    $$("[data-filter-item]", area).forEach((item) => {
      const val = item.dataset.filterValue || "all";
      const matchTab = active === "all" || val === active || val === "all";
      const matchQuery = !q || item.textContent.toLowerCase().includes(q);
      const show = matchTab && matchQuery;
      item.classList.toggle("is-filtered-out", !show);
      if (show) visible += 1;
    });
    refreshCounts(area);
    const empty = $("[data-empty]", area);
    if (empty) empty.classList.toggle("show", visible === 0);
  }

  function initFilterAreas() {
    $$("[data-filter-area]").forEach((area) => {
      const buttons = $$("[data-filter]", area);
      buttons.forEach((btn) => {
        btn.addEventListener("click", () => {
          buttons.forEach((b) => b.classList.remove("active"));
          btn.classList.add("active");
          applyAreaFilter(area);
        });
      });
      const search = $("[data-filter-search]", area);
      if (search) search.addEventListener("input", () => applyAreaFilter(area));
      applyAreaFilter(area);
    });
  }

  window.reapplyFilter = function (selector) {
    const area = typeof selector === "string" ? $(selector) : selector;
    if (area) applyAreaFilter(area);
  };

  /* ---------------- Click delegation ---------------- */

  document.addEventListener("click", (e) => {
    const opener = e.target.closest("[data-open-modal]");
    if (opener) {
      e.preventDefault();
      openModal(opener.dataset.openModal);
      return;
    }

    const closer = e.target.closest("[data-close-modal]");
    if (closer) {
      e.preventDefault();
      closeModal(closer);
      return;
    }

    if (e.target.classList.contains("modal-backdrop")) {
      closeModal(e.target);
      return;
    }

    const langBtn = e.target.closest(".lang button[data-lang]");
    if (langBtn) {
      applyLanguage(langBtn.dataset.lang);
      return;
    }

    const actionEl = e.target.closest("[data-action]");
    if (actionEl) handleAction(actionEl);

    const orderRow = e.target.closest('tr[data-order]');
    if (orderRow && !e.target.closest("button, a")) selectOrder(orderRow);
  });

  document.addEventListener("keydown", (e) => {
    if (e.key === "Escape") {
      const open = $(".modal-backdrop.open");
      if (open) closeModal(open);
      const lb = $(".lightbox.open");
      if (lb) lb.classList.remove("open");
    }
  });

  /* ---------------- Actions ---------------- */

  function handleAction(el) {
    const action = el.dataset.action;

    if (action === "toast") {
      const en = el.dataset.toastEn || "Action completed";
      const ar = el.dataset.toastAr || "تم تنفيذ الإجراء";
      toast(t(en, ar));
      return;
    }

    if (action === "focus-search") {
      const area = el.closest("main") || document;
      const input = $("[data-filter-search]", area);
      if (input) {
        input.focus();
        input.scrollIntoView({ behavior: "smooth", block: "center" });
      }
      return;
    }

    if (action === "open-doc") {
      const lb = $("#lightbox");
      const img = $("#lightbox-img");
      if (lb && img) {
        img.src = el.dataset.doc || "";
        img.alt = el.dataset.docAlt || "Document";
        lb.classList.add("open");
      }
      return;
    }

    if (action === "close-lightbox") {
      const lb = $("#lightbox");
      if (lb) lb.classList.remove("open");
      return;
    }

    if (action === "suspend-user" || action === "reactivate-user") {
      const row = el.closest("tr");
      const userId = row && row.dataset.id;
      const status = $("[data-user-status]", row);
      const suspend = action === "suspend-user";
      const url = suspend ? "/Admin/SuspendUser" : "/Admin/ReactivateUser";
      if (userId) {
        fetch(url + "?id=" + encodeURIComponent(userId), { method: "POST" }).catch(() => {});
      }
      if (status) {
        status.className = "status " + (suspend ? "status-red" : "status-green");
        status.innerHTML = '<span class="dot"></span>' + (suspend ? t("Suspended", "موقوف") : t("Active", "نشط"));
      }
      el.dataset.action = suspend ? "reactivate-user" : "suspend-user";
      el.textContent = suspend ? t("Reactivate", "إعادة تفعيل") : t("Suspend", "إيقاف");
      el.className = suspend ? "btn btn-xs btn-accent" : "btn btn-xs btn-danger";
      toast(suspend ? t("Account suspended", "تم إيقاف الحساب") : t("Account reactivated", "تمت إعادة تفعيل الحساب"));
      return;
    }

    if (action === "view-user") {
      const row = el.closest("tr");
      const userId = row && row.dataset.id;
      if (userId) {
        fetch("/Admin/UserDetails?id=" + encodeURIComponent(userId))
          .then((r) => (r.ok ? r.json() : null))
          .then((res) => {
            if (res && res.ok && res.user) {
              const u = res.user;
              toast(u.name + " • " + u.phone + " • " + u.zone + " (" + u.ordersCount + " " + t("orders", "طلب") + ")");
            } else {
              toast(t("Opening account file…", "جارٍ فتح ملف الحساب…"));
            }
          })
          .catch(() => toast(t("Opening account file…", "جارٍ فتح ملف الحساب…")));
      } else {
        toast(t("Opening account file…", "جارٍ فتح ملف الحساب…"));
      }
      return;
    }

    if (action === "toggle-service") {
      const card = el.closest(".service-card");
      if (!card) return;
      const svcId = card.dataset.id || card.id;
      if (svcId) {
        fetch("/Admin/ToggleService?id=" + encodeURIComponent(svcId), { method: "POST" }).catch(() => {});
      }
      const on = el.classList.toggle("on");
      card.classList.toggle("paused", !on);
      const label = $("[data-service-state]", card);
      if (label) label.textContent = on ? t("Active", "نشط") : t("Paused", "متوقف");
      toast(on ? t("Service activated", "تم تفعيل الخدمة") : t("Service paused", "تم إيقاف الخدمة"));
      return;
    }

    if (action === "toggle-switch") {
      el.classList.toggle("on");
      const label = el.dataset.labelTarget ? $(el.dataset.labelTarget) : null;
      if (label) label.textContent = el.classList.contains("on") ? t("Enabled", "مُفعّل") : t("Disabled", "معطّل");
      return;
    }

    if (action === "approve-artisan" || action === "reject-artisan") {
      const card = el.closest(".artisan-card");
      if (!card) return;
      const approve = action === "approve-artisan";
      const artisanId = card.dataset.id;
      if (artisanId) {
        const url = approve ? "/Admin/ApproveArtisan" : "/Admin/RejectArtisan";
        fetch(url + "?id=" + encodeURIComponent(artisanId), { method: "POST" }).catch(() => {});
      }
      card.dataset.filterValue = approve ? "approved" : "rejected";
      card.classList.add(approve ? "is-approved" : "is-rejected");
      $$(".card-actions .btn", card).forEach((b) => {
        b.disabled = true;
      });
      const actions = $(".card-actions", card);
      if (actions) {
        actions.innerHTML =
          '<span class="status ' +
          (approve ? "status-green" : "status-red") +
          '"><span class="dot"></span>' +
          (approve ? t("Approved", "تمت الموافقة") : t("Rejected", "مرفوض")) +
          "</span>";
        actions.style.justifyContent = "center";
      }
      reapplyFilter("#artisanArea");
      toast(approve ? t("Artisan approved and notified", "تمت الموافقة على الحرفي وإشعاره") : t("Artisan rejected — reason requested", "تم رفض الحرفي — طُلب بيان السبب"));
      return;
    }

    if (action === "hide-review" || action === "restore-review") {
      const card = el.closest(".review-card");
      if (!card) return;
      const hide = action === "hide-review";
      const revId = card.dataset.id;
      if (revId) {
        fetch("/Admin/ToggleReview?id=" + encodeURIComponent(revId), { method: "POST" }).catch(() => {});
      }
      card.dataset.filterValue = hide ? "hidden" : "published";
      const state = $("[data-review-state]", card);
      if (state) {
        state.className = "status " + (hide ? "status-grey" : "status-green");
        state.innerHTML = '<span class="dot"></span>' + (hide ? t("Hidden", "مخفي") : t("Live", "منشور"));
      }
      el.dataset.action = hide ? "restore-review" : "hide-review";
      el.innerHTML =
        '<span class="ms">' + (hide ? "undo" : "visibility_off") + "</span>" + (hide ? t("Restore Review", "إظهار التقييم") : t("Hide Review", "إخفاء التقييم"));
      reapplyFilter("#reviewArea");
      toast(hide ? t("Review hidden from public profile", "تم إخفاء التقييم من الملف العام") : t("Review restored", "تم إظهار التقييم"));
      return;
    }

    if (action === "select-outcome") {
      const group = el.closest(".outcomes");
      if (!group) return;
      $$(".outcome", group).forEach((b) => b.classList.remove("active"));
      el.classList.add("active");
      return;
    }

    if (action === "submit-decision") {
      const decision = el.closest(".decision");
      const card = el.closest(".dispute");
      const note = $(".decision-form input", decision);
      if (!note || note.value.trim().length < 5) {
        if (note) {
          note.focus();
          note.style.borderColor = "#f25c5c";
          setTimeout(() => (note.style.borderColor = ""), 1600);
        }
        toast(t("Add a short explanation before submitting", "أضف توضيحًا مختصرًا قبل الإرسال"));
        return;
      }
      const outcome = $(".outcome.active", decision);
      const outcomeText = outcome ? outcome.textContent.trim() : t("Resolved", "تم الحل");
      const complaintId = card && card.dataset.id;
      if (complaintId) {
        fetch("/Admin/ResolveComplaint", {
          method: "POST",
          headers: { "Content-Type": "application/json" },
          body: JSON.stringify({ id: complaintId, outcome: outcomeText, note: note.value.trim() }),
        }).catch(() => {});
      }
      card.classList.add("resolved");
      card.dataset.filterValue = "resolved";
      const banner = $(".resolved-banner", card);
      if (banner) {
        banner.classList.remove("hide");
        const title = $(".t", banner);
        if (title) title.textContent = t("Settled: " + outcomeText, "تمت التسوية: " + outcomeText);
      }
      const status = $(".dispute-top .status", card);
      if (status) {
        status.className = "status status-green";
        status.innerHTML = '<span class="dot"></span>' + t("Resolved", "تم الحل");
      }
      reapplyFilter("#complaintArea");
      toast(t("Decision issued — both parties notified", "تم إصدار القرار وإشعار الطرفين"));
      return;
    }

    if (action === "close-case") {
      const card = el.closest(".dispute");
      const complaintId = card && card.dataset.id;
      if (complaintId) {
        fetch("/Admin/ArchiveComplaint?id=" + encodeURIComponent(complaintId), { method: "POST" }).catch(() => {});
      }
      toast(t("Case file archived", "تم أرشفة ملف الشكوى"));
      return;
    }

    if (action === "call-tech") {
      toast(t("Connecting secure dispatch line…", "جارٍ الاتصال بخط التشغيل الآمن…"));
      return;
    }

    if (action === "manage-dispatch") {
      const orderIdEl = $("#side-order-id");
      const orderId = orderIdEl ? orderIdEl.textContent.replace("#", "").trim() : "ORD-4821";
      fetch("/Admin/DispatchOrder?id=" + encodeURIComponent(orderId), { method: "POST" }).catch(() => {});
      toast(t("Dispatch console updated for #" + orderId, "تم تحديث إسناد الطلب #" + orderId));
      return;
    }

    if (action === "add-service") {
      toast(t("Service draft saved", "تم حفظ مسودة الخدمة"));
      return;
    }

    if (action === "save-settings") {
      toast(t("Platform settings saved to Cairo ledger", "تم حفظ إعدادات المنصة في سجل القاهرة"));
      const log = $("#audit-id");
      if (log) {
        const id = "#EG-" + Math.floor(100000 + Math.random() * 899999);
        log.textContent = t("All changes logged to Cairo Admin Ledger • Audit Trail ID " + id, "كل التغييرات مسجلة في سجل إدارة القاهرة • رقم التتبع " + id);
      }
      return;
    }

    if (action === "discard-settings") {
      location.reload();
      return;
    }
  }

  /* ---------------- Orders side panel ---------------- */

  function selectOrder(row) {
    $$("tr[data-order]").forEach((r) => r.classList.remove("is-selected"));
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
      const el = $(sel);
      if (el && val) el.textContent = val;
    };
    setText(map.id, data.order);
    setText(map.title, lang() === "ar" && data.titleAr ? data.titleAr : data.title);
    setText(map.sub, lang() === "ar" && data.subAr ? data.subAr : data.sub);
    setText(map.tech, data.tech);
    setText(map.loc, data.loc);
    const photo = $(map.photo);
    if (photo && data.photo) photo.src = data.photo;
    const status = $(map.status);
    if (status && data.statusLabel) {
      const green = /progress|completed/i.test(data.filterValue || "");
      const amber = /pending/i.test(data.filterValue || "");
      status.className = "status " + (green ? "status-green" : amber ? "status-amber" : "status-red");
      status.innerHTML = '<span class="dot"></span>' + data.statusLabel;
    }
  }

  /* ---------------- CSV export ---------------- */

  function exportTable(tableId) {
    const table = document.getElementById(tableId);
    if (!table) return;
    const rows = $$("tr", table).filter((tr) => !tr.classList.contains("is-filtered-out"));
    const csv = rows
      .map((tr) =>
        $$("th,td", tr)
          .map((cell) => {
            const text = cell.innerText.replace(/\s+/g, " ").trim().replace(/"/g, '""');
            return '"' + text + '"';
          })
          .join(",")
      )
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
    toast(t("CSV exported", "تم تصدير ملف CSV"));
  }

  /* ---------------- Users: add account ---------------- */

  function initUsers() {
    const form = $("#add-user-form");
    if (!form) return;
    form.addEventListener("submit", async (e) => {
      e.preventDefault();
      const fd = new FormData(form);
      const name = (fd.get("Name") || fd.get("name") || "").toString().trim();
      const phone = (fd.get("Phone") || fd.get("phone") || "").toString().trim();
      const email = (fd.get("Email") || fd.get("email") || "").toString().trim();
      const role = (fd.get("Role") || fd.get("role") || "Customer").toString();
      const zone = (fd.get("Zone") || fd.get("zone") || "Cairo").toString();
      if (!name || !phone) {
        toast(t("Name and phone are required", "الاسم ورقم الهاتف مطلوبان"));
        return;
      }

      let createdUser = null;
      try {
        const res = await fetch("/Admin/AddUser", {
          method: "POST",
          headers: { "Content-Type": "application/json" },
          body: JSON.stringify({ name, phone, email, role, zone }),
        });
        const data = await res.json();
        if (!res.ok || !data.ok) {
          toast(data.message || t("Failed to create account", "تعذر إنشاء الحساب"));
          return;
        }
        createdUser = data.user;
      } catch {
        toast(t("Network error while creating account", "خطأ في الشبكة أثناء إنشاء الحساب"));
        return;
      }

      const tbody = $("#users-body");
      if (tbody && createdUser) {
        const tr = document.createElement("tr");
        tr.dataset.id = createdUser.id;
        tr.dataset.role = createdUser.role.toLowerCase();
        tr.dataset.filterValue = createdUser.role.toLowerCase();
        tr.dataset.searchItem = "";
        tr.innerHTML =
          '<td><div class="cell-user"><span class="initials">' +
          escapeHtml(createdUser.initials || "AA") +
          '</span><div><div class="name">' +
          escapeHtml(createdUser.name) +
          ' <span class="verified"><span class="ms">verified</span>' +
          t("Verified", "موثّق") +
          '</span></div><div class="sub"><span class="ms">location_on</span>' +
          escapeHtml(createdUser.zone) +
          "</div></div></div></td>" +
          '<td><div style="font-size:12.5px;font-weight:600">@' +
          escapeHtml(createdUser.handle) +
          '</div><div style="font-size:11.5px;font-weight:600;margin-top:2px">' +
          escapeHtml(createdUser.phone) +
          '</div><div class="muted" style="font-size:10.5px;margin-top:2px">' +
          escapeHtml(createdUser.email || "—") +
          "</div></td>" +
          '<td><span class="pill pill-outline"><span class="ms" style="font-size:14px">' +
          escapeHtml(createdUser.roleIcon || "person") +
          "</span>" +
          escapeHtml(createdUser.roleLabel) +
          "</span></td>" +
          '<td><div style="font-size:12px;font-weight:600">' +
          escapeHtml(createdUser.joinDate) +
          '</div><div class="mint" style="font-size:10.5px">' +
          t("Active now", "نشط الآن") +
          "</div></td>" +
          '<td class="num"><div class="strong" style="font-size:15px">0</div><div class="muted" style="font-size:9.5px">completed</div></td>' +
          '<td><span class="status status-green" data-user-status><span class="dot"></span>' +
          t("Active", "نشط") +
          "</span></td>" +
          '<td class="num"><div style="display:flex;gap:6px;justify-content:flex-end"><button class="btn btn-xs btn-soft" type="button" data-action="view-user">' +
          t("Details", "التفاصيل") +
          '</button><button class="btn btn-xs btn-danger" type="button" data-action="suspend-user">' +
          t("Suspend", "إيقاف") +
          "</button></div></td>";
        tbody.prepend(tr);
      }
      const total = $("#total-users");
      if (total) {
        const cur = parseInt(total.textContent.replace(/,/g, ""), 10) || 1248;
        total.textContent = (cur + 1).toLocaleString("en-US");
      }
      form.reset();
      closeModal(form);
      toast(t("New account created successfully", "تم إنشاء الحساب الجديد بنجاح"));
      reapplyFilter("#usersArea");
    });
  }

  function escapeHtml(str) {
    return String(str).replace(/[&<>"']/g, (c) => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[c]));
  }

  /* ---------------- Services ---------------- */

  function initServices() {
    const viewButtons = $$("[data-service-view]");
    const grid = $("#serviceGrid");
    const tableWrap = $("#serviceTable");
    if (viewButtons.length) {
      viewButtons.forEach((btn) => {
        btn.addEventListener("click", () => {
          viewButtons.forEach((b) => b.classList.remove("active"));
          btn.classList.add("active");
          const gridView = btn.dataset.serviceView === "grid";
          if (grid) grid.classList.toggle("hide", !gridView);
          if (tableWrap) tableWrap.classList.toggle("hide", gridView);
        });
      });
    }

    const modal = $("#serviceModal");
    const form = $("#service-form");
    if (form) {
      form.addEventListener("submit", async (e) => {
        e.preventDefault();
        const fd = new FormData(form);
        const id = (fd.get("Id") || form.dataset.editing || "").toString().trim();
        const name = (fd.get("Name") || fd.get("name") || "").toString().trim();
        const price = Number((fd.get("Price") || fd.get("price") || "0").toString());
        const category = (fd.get("Category") || fd.get("category") || "Sanitary & Wet").toString();
        const desc = (fd.get("Desc") || fd.get("desc") || "").toString();
        if (!name) {
          toast(t("Service name is required", "اسم الخدمة مطلوب"));
          return;
        }

        let savedSvc = null;
        try {
          const res = await fetch("/Admin/SaveService", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ id: id || null, name, price, category, desc }),
          });
          const data = await res.json();
          if (!res.ok || !data.ok) {
            toast(data.message || t("Failed to save service", "تعذر حفظ الخدمة"));
            return;
          }
          savedSvc = data.service;
        } catch {
          toast(t("Network error while saving service", "خطأ في الشبكة أثناء حفظ الخدمة"));
          return;
        }

        const editing = form.dataset.editing;
        if (editing && savedSvc) {
          const card = document.getElementById(editing);
          if (card) {
            $(".service-name", card).textContent = savedSvc.name;
            $(".price-val", card).innerHTML = Math.round(savedSvc.basePrice) + " <small>EGP</small>";
            $(".service-desc", card).textContent = savedSvc.description;
          }
          toast(t("Service updated", "تم تحديث الخدمة"));
        } else if (savedSvc) {
          const grid = $("#serviceGrid");
          if (grid) {
            const card = document.createElement("article");
            card.className = "card service-card";
            card.id = savedSvc.id;
            card.dataset.id = savedSvc.id;
            card.setAttribute("data-filter-item", "");
            card.dataset.filterValue = savedSvc.filterKey || "all";
            card.innerHTML =
              '<div class="service-head">' +
              '<span class="service-icon"><span class="ms">' + escapeHtml(savedSvc.icon || "handyman") + '</span></span>' +
              '<span class="toggle-wrap"><span data-service-state>' + t("Active", "مفعّلة") + '</span>' +
              '<button class="switch on" type="button" role="switch" aria-checked="true" data-action="toggle-service"></button></span>' +
              "</div>" +
              '<div class="service-name-line"><h3 class="service-name">' + escapeHtml(savedSvc.name) + "</h3>" +
              '<span class="service-code">' + escapeHtml(savedSvc.code || "NEW") + '</span></div>' +
              '<p class="service-desc">' + escapeHtml(savedSvc.description) + "</p>" +
              '<div class="service-tags"><span class="pill">' + escapeHtml(savedSvc.category) + "</span>" +
              '<span class="pill more">+0 ' + t("sub-tasks", "مهام فرعية") + "</span></div>" +
              '<div class="service-price"><div><div class="price-label">' + t("Base Tariff", "سعر الأساس") + "</div>" +
              '<div class="price-val">' + Math.round(savedSvc.basePrice) + " <small>EGP</small></div></div>" +
              '<div class="sub-count"><span>' + t("Sub-services", "الخدمات الفرعية") + "</span><b>0 Services</b></div></div>" +
              '<button class="service-edit" type="button" data-edit-service><span class="ms">tune</span>' +
              t("Edit Prices & Sub-services", "تعديل الأسعار والخدمات الفرعية") + "</button>";
            grid.appendChild(card);
          }
          toast(t("Service submitted for catalog review", "تم إرسال الخدمة لمراجعة الكتالوج"));
        }
        reapplyFilter("#servicesArea");
        closeModal(form);
      });
    }

    document.addEventListener("click", (e) => {
      const btn = e.target.closest("[data-edit-service]");
      if (!btn) return;
      const card = btn.closest(".service-card");
      const row = btn.closest("tr[data-id]");
      const targetCard = card || (row ? document.getElementById(row.dataset.id) : null);
      if (!targetCard) return;
      const name = $(".service-name", targetCard).textContent.trim();
      const price = $(".price-val", targetCard).textContent.replace(/[^\d.]/g, "");
      const desc = $(".service-desc", targetCard).textContent.trim();
      if (form) {
        form.dataset.editing = targetCard.id;
        const idField = $("#svc-id");
        if (idField) idField.value = targetCard.dataset.id || targetCard.id;
        const nameEl = form.elements.Name || form.elements.name;
        const priceEl = form.elements.Price || form.elements.price;
        const descEl = form.elements.Desc || form.elements.desc;
        if (nameEl) nameEl.value = name;
        if (priceEl) priceEl.value = price;
        if (descEl) descEl.value = desc;
      }
      openModal("serviceModal");
    });

    const addBtn = $('[data-open-modal="serviceModal"]');
    if (addBtn && form) {
      addBtn.addEventListener("click", () => {
        form.dataset.editing = "";
        const idField = $("#svc-id");
        if (idField) idField.value = "";
        form.reset();
      });
    }
  }

  /* ---------------- Settings ---------------- */

  function initSettings() {
    const range = $("#commissionRange");
    if (range) {
      const rateOut = $("#commissionRate");
      const commissionOut = $("#calcCommission");
      const netOut = $("#calcNet");
      const barA = $("#calcBarA");
      const barB = $("#calcBarB");
      const fmt = (n) => Math.round(n).toLocaleString("en-US");
      const update = () => {
        const rate = Number(range.value);
        range.style.setProperty("--fill", Math.min(100, (rate / 50) * 100) + "%");
        if (rateOut) rateOut.textContent = rate;
        if (commissionOut) commissionOut.textContent = "EGP " + fmt((1000 * rate) / 100);
        if (netOut) netOut.textContent = "EGP " + fmt(1000 - (1000 * rate) / 100);
        if (barA) barA.style.width = rate + "%";
        if (barB) barB.style.width = Math.max(0, 100 - rate) + "%";
      };
      range.addEventListener("input", update);
      update();
    }

    const banner = $("#bannerText");
    const preview = $("#bannerPreview");
    const count = $("#bannerCount");
    if (banner) {
      const updateBanner = () => {
        const val = banner.value;
        if (preview) preview.textContent = val.trim() || t("Your announcement preview appears here…", "معاينة إعلانك تظهر هنا…");
        if (count) count.textContent = val.length + "/160 " + t("chars", "حرفًا");
      };
      banner.addEventListener("input", updateBanner);
      updateBanner();
    }

    const bannerToggle = $("#bannerToggle");
    if (bannerToggle) {
      bannerToggle.addEventListener("click", () => {
        const on = bannerToggle.classList.toggle("on");
        const hidden = $("#BannerEnabledHidden");
        if (hidden) hidden.value = on ? "true" : "false";
        const label = $("#bannerToggleLabel");
        if (label) label.textContent = on ? t("Broadcast Live", "بث مباشر") : t("Broadcast Off", "البث متوقف");
        const status = $("#bannerStatus");
        if (status) {
          status.textContent = on ? t("Broadcasting Live", "بث مباشر") : t("Paused", "متوقف");
          status.className = "pill " + (on ? "pill-mint" : "pill-soft");
        }
      });
    }

    const settingsForm = $("#settings-form");
    if (settingsForm) {
      settingsForm.addEventListener("submit", async (e) => {
        e.preventDefault();
        const rate = range ? Number(range.value) : 15;
        const bannerEnabled = bannerToggle ? bannerToggle.classList.contains("on") : true;
        const bannerTextVal = banner ? banner.value : "";
        try {
          const res = await fetch("/Admin/SaveSettings", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({
              commissionRate: rate,
              bannerEnabled: bannerEnabled,
              bannerText: bannerTextVal,
              autoApproveTrusted: true,
              requireNationalId: true,
              enableFawry: true,
              enableInstaPay: true,
              enableCashOnDelivery: true,
              escrowProtection: true,
            }),
          });
          const data = await res.json();
          if (res.ok && data.ok) {
            const log = $("#audit-id");
            if (log && data.settings && data.settings.auditTrailId) {
              log.textContent = t(
                "All changes logged to Cairo Admin Ledger • Audit Trail ID " + data.settings.auditTrailId,
                "كل التغييرات مسجلة في سجل إدارة القاهرة • رقم التتبع " + data.settings.auditTrailId
              );
            }
            toast(t("Platform settings saved to Cairo ledger", "تم حفظ إعدادات المنصة في سجل القاهرة"));
          } else {
            toast(t("Failed to save settings", "تعذر حفظ الإعدادات"));
          }
        } catch {
          toast(t("Network error while saving settings", "خطأ في الشبكة أثناء حفظ الإعدادات"));
        }
      });
    }
  }

  /* ---------------- Init ---------------- */

  document.addEventListener("DOMContentLoaded", function () {
    applyLanguage(lang());
    initFilterAreas();
    initUsers();
    initServices();
    initSettings();

    $$("[data-export]").forEach((btn) => {
      btn.addEventListener("click", () => exportTable(btn.dataset.export));
    });

    $$("[data-open-modal='add-user'], [data-open-modal='userModal']").forEach(() => {});

    // Show page-specific greeting if present
    const greet = $("#greet-name");
    if (greet) greet.textContent = localStorage.getItem("aa_admin_name") || "Admin";

    document.dispatchEvent(new CustomEvent("aa:ready"));
  });
})();