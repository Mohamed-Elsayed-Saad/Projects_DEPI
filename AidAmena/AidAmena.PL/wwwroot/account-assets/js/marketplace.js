(() => {
  const path = location.pathname.toLowerCase();
  const token = document.querySelector('meta[name="csrf-token"]')?.content || "";
  const requestId = Number(document.querySelector('meta[name="request-id"]')?.content || new URLSearchParams(location.search).get("id") || 0);
  const api = async (url, method = "GET", body) => {
    const response = await fetch(url, { method, credentials: "same-origin", headers: { "Content-Type": "application/json", ...(token ? { RequestVerificationToken: token } : {}) }, ...(body === undefined ? {} : { body: JSON.stringify(body) }) });
    const data = response.status === 204 ? {} : await response.json().catch(() => ({}));
    if (!response.ok || data.success === false) throw new Error(data.message || `Request failed (${response.status})`);
    return data;
  };
  const toast = message => window.AA?.toast ? AA.toast(message) : alert(message);
  const esc = value => String(value ?? "").replace(/[&<>"']/g, ch => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" })[ch]);
  const notify = err => toast(err.message || "Could not save changes.");
  const statusText = value => ({ Open: "Open", Scheduled: "Scheduled", InProgress: "In progress", Completed: "Completed", Cancelled: "Cancelled" }[value] || value);

  async function loadRequestOptions() {
    const options = await api("/Customer/Data/request-options");
    const category = document.querySelector("[data-service-options]");
    if (category) category.innerHTML = '<option value="">Choose a service</option>' + options.services.map(s => `<option value="${s.id}">${esc(s.name)}</option>`).join("");
    const savedAddresses = document.querySelector("[data-address-options]");
    if (savedAddresses) savedAddresses.innerHTML = '<option value="">Choose a saved address</option>' + options.addresses.map(a => `<option value="${a.id}">${esc(a.label)} — ${esc(a.street)}, ${esc(a.villageName || "")}</option>`).join("");
    const villageSelect = document.querySelector('[data-address-form] select[name="villageId"]');
    if (villageSelect) villageSelect.innerHTML = '<option value="">Choose area</option>' + options.villages.map(v => `<option value="${v.id}">${esc(v.name)} — ${esc(v.city)}, ${esc(v.governorate)}</option>`).join("");
  }

  async function loadAddresses() {
    const list = document.querySelector("[data-address-list]"); if (!list) return;
    const result = await api("/Customer/Data/addresses");
    list.innerHTML = (result.data || []).map(a => `<article class="card card-pad"><b>${esc(a.label)}</b><p>${esc([a.street, a.building, a.apartment, a.villageName, a.cityName].filter(Boolean).join(", "))}</p><button class="btn btn-danger btn-sm" data-delete-address="${a.id}" type="button">Delete</button></article>`).join("") || "<p>No saved addresses yet.</p>";
  }

  async function loadCustomerRequests() {
    const list = document.querySelector(".requests-list"); if (!list) return;
    const result = await api("/Customer/Data/requests");
    list.innerHTML = (result.data || []).map(r => `<a class="request-card" href="${r.status === "Completed" ? "/Customer/RequestCompleted" : "/Customer/Request"}?id=${r.id}"><span class="req-icon"><span class="ms">home_repair_service</span></span><div class="req-body"><div class="req-title">${esc(r.subCategory)} <span class="pill">${esc(statusText(r.status))}</span></div><div class="req-meta">${esc(r.area)} · #${r.id} · ${esc(new Date(r.createdAt).toLocaleDateString())}</div><p>${esc(r.description)}</p></div></a>`).join("") || "<p>No requests yet.</p>";
  }

  async function loadCustomerRequest() {
    if (!requestId || !path.startsWith("/customer/request")) return;
    const result = await api(`/Customer/Data/requests/${requestId}`);
    const list = document.querySelector(".offer-card")?.parentElement;
    if (list) list.innerHTML = (result.offers || []).map(o => `<div class="offer-card" data-offer-id="${o.id}" data-offer-name="${esc(o.artisanName)}" data-offer-price="EGP ${o.price}"><b>${esc(o.artisanName)}</b><span>EGP ${o.price}</span><span class="pill">${esc(o.status)}</span>${o.status === "Pending" ? '<button class="btn btn-primary btn-sm" type="button" data-action="accept-offer">Accept</button>' : ""}</div>`).join("") || "<p>No offers yet.</p>";
    const state = document.querySelector("#requestStatus"); if (state) state.textContent = `${statusText(result.request.status)} · ${(result.offers || []).length} offers`;
  }

  async function loadAvailableRequests() {
    const list = document.querySelector("#artisanRequestCard")?.parentElement; if (!list) return;
    const result = await api("/Artisan/Data/requests");
    list.innerHTML = (result.data || []).map(r => `<article class="card card-pad" data-request-id="${r.id}"><div class="card-head"><div><b>${esc(r.subCategory)}</b><p class="card-sub">${esc(r.area)} · #${r.id}</p></div><span class="status status-amber">Open</span></div><p>${esc(r.description)}</p><p>${esc(r.preferredDate)} · ${esc(r.preferredTime)}</p><button class="btn btn-primary" type="button" data-open-modal="offerModal" data-offer-request="${r.id}">Send offer</button></article>`).join("") || "<p>No open requests available.</p>";
  }

  async function loadArtisanJobs() {
    const cards = document.querySelectorAll(".job-card"); if (!cards.length) return;
    const result = await api("/Artisan/Data/jobs"); const parent = cards[0].parentElement;
    parent.innerHTML = (result.data || []).map(r => `<article class="card card-pad job-card" data-job-id="${r.id}"><div class="card-head"><b>${esc(r.subCategory)} · #${r.id}</b><span class="pill">${esc(statusText(r.status))}</span></div><p>${esc(r.description)} · ${esc(r.area)}</p>${r.status === "Scheduled" ? `<button class="btn btn-primary" data-job-status="InProgress" data-job-id="${r.id}">Start work</button>` : ""}${r.status === "InProgress" ? `<button class="btn btn-primary" data-job-status="Completed" data-job-id="${r.id}">Mark complete</button>` : ""}</article>`).join("") || "<p>No assigned jobs yet.</p>";
  }

  async function loadAdminArtisans() {
    const grid = document.querySelector(".artisan-grid"); if (!grid) return;
    const data = await api("/Admin/Data/artisans");
    grid.innerHTML = data.map(a => `<article class="card artisan-card" data-artisan-id="${esc(a.id)}"><h3>${esc(a.name)}</h3><p>${esc(a.email)} · ${esc(a.profession)} · ${a.experienceYears} years</p><p>${esc(a.verificationStatus)}</p>${["UnderReview", "Pending"].includes(a.verificationStatus) ? `<button class="btn btn-primary" data-verify-artisan="Approved" data-artisan-id="${esc(a.id)}">Approve</button> <button class="btn btn-reject" data-verify-artisan="Rejected" data-artisan-id="${esc(a.id)}">Reject</button>` : ""}</article>`).join("") || "<p>No artisans yet.</p>";
  }

  async function loadAdminData() {
    if (path === "/admin/users") {
      const result = await api("/Admin/Data/users"); const body = document.querySelector("#users-body");
      if (body) body.innerHTML = result.map(u => `<tr data-filter-item data-filter-value="${esc((u.role || "").toLowerCase())}"><td><b>${esc(u.name)}</b><div class="muted">${esc(u.id)}</div></td><td>${esc(u.email)}<div>${esc(u.phone)}</div></td><td>${esc(u.role)}</td><td>${esc(new Date(u.createdAt).toLocaleDateString())}</td><td class="num">—</td><td>${esc(u.status)}</td><td></td></tr>`).join("") || '<tr><td colspan="7">No users yet.</td></tr>';
    }
    if (path === "/admin/orders") {
      const data = await api("/Admin/Data/requests"); const body = document.querySelector(".data tbody");
      if (body) body.innerHTML = data.map(r => `<tr data-filter-item data-filter-value="${esc(r.status.toLowerCase())}"><td>#${r.id}</td><td>${esc(r.service)}<div>${esc(r.urgency)}</div></td><td>${esc(r.customer)}</td><td>${esc(r.artisan || "Unassigned")}</td><td>${esc(statusText(r.status))}</td></tr>`).join("") || '<tr><td colspan="5">No requests yet.</td></tr>';
    }
    if (path === "/admin/payments") {
      const data = await api("/Admin/Data/payments"); const body = document.querySelector("#paymentsTable tbody");
      if (body) body.innerHTML = data.map(p => `<tr><td>#${p.id}<div class="muted">Request #${p.serviceRequestId}</div></td><td>—</td><td>${esc(p.method)}</td><td class="num">EGP ${p.amount.toFixed(2)}</td><td class="num">EGP ${p.platformRevenue.toFixed(2)}</td><td class="num">EGP ${p.artisanEarnings.toFixed(2)}</td><td>${esc(p.status)}</td><td>${esc(new Date(p.createdAt).toLocaleString())}</td></tr>`).join("") || '<tr><td colspan="8">No payments yet.</td></tr>';
    }
    if (path === "/admin/reviews") {
      const data = await api("/Admin/Data/reviews"); const grid = document.querySelector(".review-grid");
      if (grid) grid.innerHTML = data.map(r => `<article class="card review-card"><div class="review-head"><div class="who"><b>${esc(r.customer)}</b><div>${esc(new Date(r.createdAt).toLocaleString())}</div></div><span class="pill">${r.rating}/5</span></div><p>${esc(r.comment || "")}</p><p>Artisan: ${esc(r.artisan)} · Request #${r.serviceRequestId}</p></article>`).join("") || "<p>No reviews yet.</p>";
    }
    if (path === "/admin/complaints") {
      const data = await api("/Admin/Data/complaints"); const area = document.querySelector("#complaintArea");
      if (area) { area.querySelectorAll(".dispute").forEach(card => card.remove()); data.forEach(c => { const card = document.createElement("article"); card.className = "card dispute"; card.innerHTML = `<b>Complaint #${c.id} · ${esc(c.status)}</b><p>${esc(c.issue)} · ${esc(c.customer)} · Request #${c.serviceRequestId}</p><p>${esc(c.description)}</p>${c.status !== "Resolved" ? `<button class="btn btn-primary" data-resolve-complaint="${c.id}">Resolve</button>` : `<p>${esc(c.resolution || "Resolved")}</p>`}`; area.append(card); }); }
    }
    if (path === "/admin") {
      const data = await api("/Admin/Data/overview"); const values = document.querySelectorAll(".kpi-value");
      if (values[0]) values[0].textContent = `EGP ${Number(data.revenue).toLocaleString()}`;
      if (values[1]) values[1].textContent = `EGP ${Number(data.platformRevenue).toLocaleString()}`;
      if (values[2]) values[2].textContent = data.activeRequests;
      if (values[3]) values[3].textContent = data.artisansPending;
      if (values[4]) values[4].textContent = data.openComplaints;
    }
  }

  async function loadNotifications() {
    const customer = path.startsWith("/customer/");
    const url = customer ? "/Customer/Data/notifications" : "/Artisan/Data/notifications";
    const result = await api(url); const list = document.querySelector(".notif-row")?.parentElement;
    if (list) list.innerHTML = (result.data || []).map(n => `<div class="notif-row ${n.isRead ? "" : "unread"}" data-notification-id="${esc(n.id)}" data-filter-item data-filter-value="${n.isRead ? "read" : "unread"}"><span class="ic"><span class="ms">notifications</span></span><div class="body"><b>${esc(n.message)}</b></div><span class="when">${esc(new Date(n.createdAt).toLocaleString())}</span>${n.isRead ? "" : '<button class="icon-btn" type="button" data-action="mark-read" aria-label="Mark as read"><span class="ms">mark_email_read</span></button>'}</div>`).join("") || "<p>No notifications.</p>";
  }

  async function submitOffer(button) {
    const request = Number(button.dataset.offerRequest || document.querySelector('#offerModal [name="rate"]')?.dataset.requestId || 0);
    const amount = Number(document.querySelector('#offerModal [name="rate"]')?.value || 0);
    if (!request || amount <= 0) return toast("Enter a valid offer amount.");
    await api("/Artisan/Data/offers", "POST", { serviceRequestId: request, price: amount });
    toast("Offer sent."); window.location.reload();
  }

  function installActionOverrides() {
    if (!window.AA?.handlePortalAction) return;
    const old = AA.handlePortalAction;
    if (AA.handleAdminAction) {
      const oldAdmin = AA.handleAdminAction;
      AA.handleAdminAction = el => el.matches('[data-action="approve-artisan"], [data-action="reject-artisan"]') ? false : oldAdmin(el);
    }
    AA.handlePortalAction = el => {
      if (el.matches('[data-action="accept-offer"]')) { const offer = el.closest(".offer-card"); const id = Number(offer?.dataset.offerId || 0); if (!id) { toast("Offer information is missing."); return true; } const handled = old(el); document.querySelector('#acceptModal [data-action="confirm-offer"]')?.setAttribute("data-offer-id", String(id)); return handled; }
      if (el.matches('[data-action="confirm-offer"]')) { const id = Number(el.dataset.offerId || 0); if (!id) { toast("Offer information is missing."); return true; } api(`/Customer/Data/offers/${id}/accept`, "POST").then(() => location.assign(`/Customer/RequestCompleted?id=${requestId}`)).catch(notify); return true; }
      if (el.matches('[data-action="cancel-request"]')) { api(`/Customer/Data/requests/${requestId}/cancel`, "POST").then(() => location.assign("/Customer/Requests")).catch(notify); return true; }
      if (el.matches('[data-action="mark-read"]')) { const row = el.closest("[data-notification-id]"); const url = path.startsWith("/customer") ? "/Customer/Data/notifications" : "/Artisan/Data/notifications"; api(`${url}/${encodeURIComponent(row?.dataset.notificationId || "")}/read`, "POST").then(() => { row.classList.remove("unread"); row.dataset.filterValue = "read"; el.remove(); }).catch(notify); return true; }
      if (el.matches('[data-action="mark-all-read"]')) { const url = path.startsWith("/customer") ? "/Customer/Data/notifications" : "/Artisan/Data/notifications"; api(url).then(result => Promise.all((result.data || []).filter(n => !n.isRead).map(n => api(`${url}/${encodeURIComponent(n.id)}/read`, "POST")))).then(() => location.reload()).catch(notify); return true; }
      if (el.matches('[data-action="submit-offer"]')) { submitOffer(el).catch(notify); return true; }
      if (el.matches('[data-action="advance-job"]')) { const card = el.closest("[data-job-id]"); const id = Number(card?.dataset.jobId || 0); const status = el.dataset.nextStatus || "Completed"; if (!id) { toast("Job information is missing."); return true; } api(`/Artisan/Data/jobs/${id}/status`, "POST", { status }).then(() => location.reload()).catch(notify); return true; }
      if (el.matches('[data-action="toggle-availability"]')) { const enabled = el.getAttribute("aria-checked") !== "true"; api("/Artisan/Data/availability", "POST", { isAvailable: enabled }).then(() => { el.setAttribute("aria-checked", String(enabled)); el.classList.toggle("on", enabled); }).catch(notify); return true; }
      return old(el);
    };
  }

  document.addEventListener("DOMContentLoaded", async () => {
    installActionOverrides();
    try {
      if (path === "/customer/requestnew" || path === "/customer/addresses") await loadRequestOptions();
      if (path === "/customer/addresses") await loadAddresses();
      if (path === "/customer/requests") await loadCustomerRequests();
      if (path === "/customer/request") await loadCustomerRequest();
      if (path === "/artisan/available") await loadAvailableRequests();
      if (path === "/artisan/jobs") await loadArtisanJobs();
      if (path === "/admin/artisans") await loadAdminArtisans();
      if (path.startsWith("/admin")) await loadAdminData();
      if (path === "/customer/notifications" || path === "/artisan/notifications") await loadNotifications();
    } catch (err) { notify(err); }
  });

  document.addEventListener("submit", async event => {
    const form = event.target;
    if (form.matches("[data-profile-form]")) {
      event.preventDefault(); const fd = new FormData(form);
      const model = { name: fd.get("name") || document.querySelector('meta[name="account-name"]')?.content || "", phone: fd.get("phone") || document.querySelector('meta[name="account-phone"]')?.content || "", bio: fd.get("bio") || null };
      try { await api(path.startsWith("/artisan") ? "/Artisan/Data/profile" : "/Customer/Data/profile", "POST", model); toast("Profile saved."); } catch (err) { notify(err); }
    }
    if (form.matches("[data-address-form]")) {
      event.preventDefault();
      const fd = new FormData(form); const fields = form.querySelectorAll("select,input,textarea");
      try { await api("/Customer/Data/addresses", "POST", { label: fd.get("label"), villageId: Number(fd.get("villageId")), street: fd.get("street"), building: fd.get("building"), apartment: fd.get("apartment") }); location.reload(); } catch (err) { notify(err); }
    }
    if (path === "/customer/requestnew" && form.matches("[data-wizard]")) {
      event.preventDefault();
      try {
        const selectedTime = form.querySelector("#reqTime")?.value || "09:00";
        const time = selectedTime.match(/^\d{2}:\d{2}/)?.[0] || "09:00";
        const urgency = form.querySelector('[role="radiogroup"] .active')?.innerText.trim() || "Flexible";
        const data = await api("/Customer/Data/requests", "POST", { description: form.querySelector("#reqDesc")?.value || form.querySelector("#reqTitle")?.value || "", subCategoryId: Number(form.querySelector("#reqCategory")?.value), addressId: Number(form.querySelector("#reqAddress")?.value), urgency, preferredDate: form.querySelector("#reqDate")?.value, preferredTime: `${time}:00`, notes: form.querySelector("#reqNotes")?.value || null });
        location.assign(`/Customer/Request?id=${data.data.id}`);
      } catch (err) { notify(err); }
    }
  }, true);

  document.addEventListener("click", event => {
    const del = event.target.closest("[data-delete-address]");
    if (del) { event.preventDefault(); api(`/Customer/Data/addresses/${del.dataset.deleteAddress}`, "DELETE").then(() => location.reload()).catch(notify); return; }
    const offer = event.target.closest("[data-offer-request]"); if (offer) { document.querySelector("#offerModal [name=rate]")?.setAttribute("data-request-id", offer.dataset.offerRequest); return; }
    const job = event.target.closest("[data-job-status]");
    if (job) { event.preventDefault(); api(`/Artisan/Data/jobs/${job.dataset.jobId}/status`, "POST", { status: job.dataset.jobStatus }).then(() => location.reload()).catch(notify); return; }
    const verify = event.target.closest("[data-verify-artisan]");
    if (verify) { event.preventDefault(); api(`/Admin/Data/artisans/${encodeURIComponent(verify.dataset.artisanId)}/verification`, "POST", { status: verify.dataset.verifyArtisan }).then(() => location.reload()).catch(notify); }
    const resolve = event.target.closest("[data-resolve-complaint]");
    if (resolve) { event.preventDefault(); const resolution = prompt("Resolution note:"); if (resolution) api(`/Admin/Data/complaints/${resolve.dataset.resolveComplaint}/resolve`, "POST", { resolution }).then(() => location.reload()).catch(notify); }
  }, true);
  document.addEventListener("submit", event => {
    if (event.target.matches("[data-address-form], [data-profile-form]") || (path === "/customer/requestnew" && event.target.matches("[data-wizard]"))) event.stopImmediatePropagation();
  }, true);
})();
