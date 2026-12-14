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
  const upload = async (url, file) => {
    const form = new FormData(); form.append("file", file);
    const response = await fetch(url, { method: "POST", credentials: "same-origin", headers: token ? { RequestVerificationToken: token } : {}, body: form });
    const data = await response.json().catch(() => ({}));
    if (!response.ok || data.success === false) throw new Error(data.message || `Upload failed (${response.status})`);
    return data;
  };
  const toast = message => window.AA?.toast ? AA.toast(message) : alert(message);
  const esc = value => String(value ?? "").replace(/[&<>"']/g, ch => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" })[ch]);
  const notify = err => toast(err.message || "Could not save changes.");
  const statusText = value => ({ Open: "Open", Scheduled: "Scheduled", OnTheWay: "On the way", Arrived: "Arrived", InProgress: "In progress", Completed: "Completed", Cancelled: "Cancelled" }[value] || value);
  const photosMarkup = (title, photos) => photos?.length ? `<div style="margin-top:12px"><b>${title}</b><div style="display:flex;gap:8px;flex-wrap:wrap;margin-top:8px">${photos.map(url => `<a href="${esc(url)}" target="_blank" rel="noopener"><img src="${esc(url)}" alt="${title}" loading="lazy" style="width:110px;height:84px;object-fit:cover;border-radius:10px"></a>`).join("")}</div></div>` : "";
  let locationWatchId = null;

  async function loadRequestOptions() {
    const options = await api("/Customer/Data/request-options");
    const category = document.querySelector("[data-service-options]");
    if (category) category.innerHTML = '<option value="">Choose a service</option>' + options.services.map(s => `<option value="${s.id}">${esc(s.name)}</option>`).join("");
    const savedAddresses = document.querySelector("[data-address-options]");
    if (savedAddresses) savedAddresses.innerHTML = '<option value="">Choose a saved address</option>' + options.addresses.map(a => `<option value="${a.id}">${esc(a.label)} — ${esc(a.street)}, ${esc(a.villageName || "")}</option>`).join("");
    const villageSelect = document.querySelector('[data-address-form] select[name="villageId"]');
    if (villageSelect) villageSelect.innerHTML = '<option value="">Choose area</option>' + options.villages.map(v => `<option value="${v.id}">${esc(v.name)} — ${esc(v.city)}, ${esc(v.governorate)}</option>`).join("");
  }

  function initializeRequestDate(form) {
    const input = form.querySelector("#reqDate");
    if (!input) return;
    const now = new Date();
    now.setMinutes(now.getMinutes() - now.getTimezoneOffset());
    const localToday = now.toISOString().slice(0, 10);
    input.min = localToday;
    if (!input.value) input.value = localToday;
  }

  function setPreviewText(element, english, arabic = english) {
    if (!element) return;
    element.dataset.en = english;
    element.dataset.ar = arabic;
    element.textContent = document.documentElement.lang === "ar" ? arabic : english;
  }

  function updateRequestPreview(form) {
    const title = form.querySelector("#reqTitle")?.value.trim() || "Your request title";
    const description = form.querySelector("#reqDesc")?.value.trim() || "Your issue details will appear here.";
    const category = form.querySelector("#reqCategory option:checked")?.textContent.trim() || "Service";
    const dateValue = form.querySelector("#reqDate")?.value;
    const arabic = document.documentElement.lang === "ar";
    let dateLabel = arabic ? "النهاردة" : "Today";
    if (dateValue) {
      const date = new Date(`${dateValue}T12:00:00`);
      dateLabel = new Intl.DateTimeFormat(arabic ? "ar-EG" : "en-EG", { dateStyle: "medium" }).format(date);
    }
    const address = form.querySelector("#reqAddress option:checked")?.textContent.trim() || "";
    setPreviewText(form.querySelector("[data-request-preview-title]"), title);
    setPreviewText(form.querySelector("[data-request-preview-description]"), description, description);
    setPreviewText(form.querySelector("[data-request-preview-service]"), category);
    setPreviewText(form.querySelector("[data-request-preview-date]"), dateLabel, dateLabel);
    setPreviewText(form.querySelector("[data-request-preview-address]"), address || "Choose an address", address || "اختار عنوان");
  }

  async function loadAddresses() {
    const list = document.querySelector("[data-address-list]"); if (!list) return;
    const result = await api("/Customer/Data/addresses");
    list.innerHTML = (result.data || []).map(a => `<article class="card card-pad"><b>${esc(a.label)}</b><p>${esc([a.street, a.building, a.apartment, a.villageName, a.cityName].filter(Boolean).join(", "))}</p><button class="btn btn-danger btn-sm" data-delete-address="${a.id}" type="button">Delete</button></article>`).join("") || "<p>No saved addresses yet.</p>";
  }

  async function loadFavorites() {
    const list = document.querySelector("[data-favorites-list]"); if (!list) return;
    const result = await api("/Customer/Data/favorites");
    const favorites = Array.isArray(result) ? result : result.data || [];
    const count = document.querySelector("[data-favorite-count]"); if (count) count.textContent = `${favorites.length} saved artisans`;
    list.innerHTML = favorites.map(a => `<article class="pro-card" data-favorite-artisan="${esc(a.artisanId)}"><div class="pro-top"><div style="flex:1"><div class="name">${esc(a.name)}</div><div class="sub">${esc(a.profession)} · ${esc((a.cities || []).join(", "))}</div></div><button class="icon-btn" type="button" data-remove-favorite="${esc(a.artisanId)}" aria-label="Remove favorite"><span class="ms fill">favorite</span></button></div><div class="pro-rates"><span>${Number(a.rating || 0).toFixed(1)} · ${Number(a.completedJobs || 0)} jobs</span><span class="pill">${esc(a.availability)}</span></div><div class="pro-foot"><span class="price">EGP ${Number(a.basePrice || 0).toFixed(2)}</span><a class="btn btn-sm btn-primary" href="/Artisan/Details/${encodeURIComponent(a.artisanId)}">Profile</a></div></article>`).join("") || "<p>No favorite artisans saved yet.</p>";
  }

  async function loadCustomerArtisans() {
    const list = document.querySelector(".artisan-dir"); if (!list) return;
    const result = await api("/Customer/Data/artisans");
    list.innerHTML = (result.items || []).map(a => {
      const profession = String(a.profession || "artisan").toLowerCase();
      const trade = /plumb|سباك/.test(profession) ? "plumbing" : /electric|كهرب/.test(profession) ? "electrical" : /carpent|نجار/.test(profession) ? "carpentry" : /air|ac|تكييف/.test(profession) ? "ac" : /paint|دهان/.test(profession) ? "painting" : profession;
      return `<article class="pro-card" data-filter-item data-filter-value="${esc(trade)}" data-artisan-card="${esc(a.id)}"><div class="pro-top"><img src="${esc(a.profileImageUrl || "/account-assets/img/a2.jpg")}" alt="${esc(a.name)}"><div style="flex:1"><div class="name">${esc(a.name)}</div><div class="sub">${esc(a.profession)}</div></div><button class="icon-btn" type="button" data-add-favorite="${esc(a.id)}" aria-label="Save artisan"><span class="ms">favorite</span></button></div><div class="pro-rates"><span>${Number(a.avgRating || 0).toFixed(1)} · ${Number(a.completedJobs || 0)} jobs</span><span class="pill">${esc(a.availabilityStatus)}</span></div><div class="pro-foot"><span class="price">EGP ${Number(a.basePrice || 0).toFixed(2)}</span><a class="btn btn-sm btn-primary" href="/Artisan/Details/${encodeURIComponent(a.id)}">Profile</a></div></article>`;
    }).join("") || '<p class="card card-pad">No verified artisans are available yet.</p>';
    window.AA?.reapplyFilter?.('[data-filter-area="artisans"]');
  }

  async function loadCustomerRequests() {
    const list = document.querySelector(".requests-list"); if (!list) return;
    const result = await api("/Customer/Data/requests");
    list.innerHTML = (result.data || []).map(r => `<a class="request-card" href="${r.status === "Completed" ? "/Customer/RequestCompleted" : "/Customer/Request"}?id=${r.id}"><span class="req-icon"><span class="ms">home_repair_service</span></span><div class="req-body"><div class="req-title">${esc(r.title || r.subCategory)} <span class="pill">${esc(statusText(r.status))}</span></div><div class="req-meta">${esc(r.subCategory)} · ${esc(r.area)} · #${r.id} · ${esc(new Date(r.createdAt).toLocaleDateString())}</div><p>${esc(r.description)}</p></div></a>`).join("") || "<p>No requests yet.</p>";
  }

  async function loadCustomerRequest() {
    if (!requestId || path !== "/customer/request") return;
    const list = document.querySelector("[data-offers-list]");
    if (list && list.dataset.loaded !== "true") list.innerHTML = "<p>Loading real offers…</p>";
    let result;
    try { result = await api(`/Customer/Data/requests/${requestId}`); }
    catch (error) {
      if (list && list.dataset.loaded !== "true") list.innerHTML = "<p>Offers could not be loaded. Refresh the page and try again.</p>";
      throw error;
    }
    const request = result.request;
    const title = document.querySelector("[data-request-title]"); setPreviewText(title, request.title || request.subCategory);
    document.querySelectorAll("[data-request-description]").forEach(element => setPreviewText(element, request.description));
    const category = document.querySelector("[data-request-category]"); setPreviewText(category, request.subCategory);
    const number = document.querySelector("[data-request-number]"); if (number) number.textContent = `#${request.id}`;
    const createdAt = new Date(request.createdAt);
    const created = document.querySelector("[data-request-created]");
    setPreviewText(created, createdAt.toLocaleString("en-EG"), createdAt.toLocaleString("ar-EG"));
    const area = document.querySelector("[data-request-area]"); setPreviewText(area, request.area || request.addressLabel);
    const scheduleAt = new Date(`${request.preferredDate}T12:00:00`);
    const schedule = document.querySelector("[data-request-schedule]");
    setPreviewText(schedule, `${scheduleAt.toLocaleDateString("en-EG")} · ${request.preferredTime}`, `${scheduleAt.toLocaleDateString("ar-EG")} · ${request.preferredTime}`);
    const urgency = document.querySelector("[data-request-urgency]");
    const urgencyAr = ({ Today: "النهاردة", "Within 48h": "خلال ٤٨ ساعة", Flexible: "مرن" })[request.urgency] || request.urgency;
    setPreviewText(urgency, request.urgency, urgencyAr);
    if (list) {
      list.innerHTML = (result.offers || []).map(o => `<div class="offer-card" data-offer-id="${o.id}" data-offer-name="${esc(o.artisanName)}" data-offer-price="EGP ${o.price}"><b>${esc(o.artisanName)}</b><span>EGP ${o.price}</span><span class="pill">${esc(o.status)}</span>${o.status === "Pending" ? '<button class="btn btn-primary btn-sm" type="button" data-action="accept-offer">Accept</button>' : ""}</div>`).join("") || "<p>No offers yet.</p>";
      list.dataset.loaded = "true";
    }
    const offerCount = document.querySelector("[data-request-offer-count]"); if (offerCount) offerCount.textContent = String((result.offers || []).length);
    const offers = result.offers || [];
    const offerRange = document.querySelector("[data-request-offer-range]");
    if (offerRange) {
      const prices = offers.map(offer => Number(offer.price)).filter(Number.isFinite);
      offerRange.textContent = prices.length ? `EGP ${Math.min(...prices)} – ${Math.max(...prices)}` : "No offers yet";
    }
    const state = document.querySelector("[data-request-status]");
    const statusAr = ({ Open: "مفتوح", Scheduled: "مجدول", OnTheWay: "في الطريق", Arrived: "وصل الحرفي", InProgress: "جاري التنفيذ", Completed: "مكتمل", Cancelled: "ملغي" })[request.status] || request.status;
    setPreviewText(state, `${statusText(request.status)} · ${offers.length} offers`, `${statusAr} · ${offers.length} عروض`);
    renderLiveLocation(request);
    const gallery = document.querySelector("[data-request-gallery]");
    if (gallery) gallery.innerHTML = `<h2>Request and work photos</h2>${photosMarkup("Issue photos", request.images)}${photosMarkup("Before work", request.beforePhotos)}${photosMarkup("After work", request.afterPhotos)}`;
    const costs = await api(`/Customer/Data/requests/${requestId}/additional-costs`);
    const costList = document.querySelector("[data-additional-costs]");
    if (costList) costList.innerHTML = (costs.data || []).map(cost => `<div class="card card-pad"><b>EGP ${Number(cost.amount).toFixed(2)} · ${esc(cost.status)}</b><p>${esc(cost.reason)}</p>${cost.status === "Pending" ? `<button class="btn btn-primary" data-additional-cost-decision="${cost.id}" data-approved="true">Approve</button> <button class="btn btn-ghost" data-additional-cost-decision="${cost.id}" data-approved="false">Decline</button>` : ""}</div>`).join("") || "<p>No additional cost requests.</p>";
  }

  function renderLiveLocation(request) {
    const panel = document.querySelector("[data-live-location]"); if (!panel) return;
    if (!request.artisanLatitude || !request.artisanLongitude) { panel.textContent = request.status === "OnTheWay" || request.status === "Arrived" ? "Waiting for the artisan to share location…" : "Live location appears after the artisan starts travelling."; return; }
    const lat = Number(request.artisanLatitude), lng = Number(request.artisanLongitude);
    const map = `https://www.google.com/maps?q=${encodeURIComponent(`${lat},${lng}`)}`;
    panel.innerHTML = `Last location update: ${esc(new Date(request.locationUpdatedAt).toLocaleString())} · <a href="${map}" target="_blank" rel="noopener">Open map</a>`;
  }

  async function loadCustomerCompletedRequest() {
    if (!requestId || path !== "/customer/requestcompleted") return;
    const result = await api(`/Customer/Data/requests/${requestId}`);
    const request = result.request;
    const title = document.querySelector("[data-request-title]"); if (title) title.textContent = request.subCategory;
    const reference = document.querySelector("[data-request-ref]"); if (reference) reference.textContent = `#${request.id}`;
    const status = document.querySelector("#jobStatus"); if (status) status.textContent = statusText(request.status);
    const description = document.querySelector("[data-request-description]"); if (description) description.textContent = request.description;
    const total = document.querySelector("[data-request-total]"); if (total) total.textContent = `EGP ${Number(request.totalPrice || 0).toFixed(2)}`;
    const payment = document.querySelector("[data-request-payment]");
    if (payment) payment.textContent = request.paymentMethod ? `${request.paymentMethod} · ${request.paymentStatus || "Pending"}` : "Not recorded";
    const artisan = document.querySelector("[data-artisan-name]"); if (artisan) artisan.textContent = request.artisanName || "Not assigned";
    const gallery = document.querySelector("[data-request-gallery]");
    if (gallery) gallery.innerHTML = `<h2>Request and work photos</h2>${photosMarkup("Issue photos", request.images)}${photosMarkup("Before work", request.beforePhotos)}${photosMarkup("After work", request.afterPhotos)}`;
    const review = document.querySelector("[data-review]"); if (review && request.status !== "Completed") review.hidden = true;
  }

  async function loadChat() {
    const list = document.querySelector("#chatList");
    if (!list || !requestId) return;
    const artisanPage = path.startsWith("/artisan/");
    const url = artisanPage ? `/Artisan/Data/jobs/${requestId}/messages` : `/Customer/Data/requests/${requestId}/messages`;
    const result = await api(url);
    const userId = document.querySelector('meta[name="account-user-id"]')?.content || "";
    list.innerHTML = (result.data || []).map(message => `<div class="bubble ${message.senderUserId === userId ? "me" : ""}">${esc(message.message)}<span class="time">${esc(message.senderName)} · ${esc(new Date(message.sentAt).toLocaleTimeString())}</span></div>`).join("") || "<p>No messages yet.</p>";
    list.scrollTop = list.scrollHeight;
  }

  async function loadAvailableRequests() {
    const list = document.querySelector("[data-available-requests]"); if (!list) return;
    if (list.dataset.loaded !== "true") list.innerHTML = "<p>Loading nearby requests…</p>";
    let result;
    try { result = await api("/Artisan/Data/requests"); }
    catch (error) {
      if (list.dataset.loaded !== "true") list.innerHTML = "<p>Requests could not be loaded. Refresh the page and try again.</p>";
      throw error;
    }
    list.innerHTML = (result.data || []).map(r => `<article class="card card-pad" data-request-id="${r.id}"><div class="card-head"><div><b>${esc(r.title || r.subCategory)}</b><p class="card-sub">${esc(r.subCategory)} · ${esc(r.area)} · #${r.id}</p></div><span class="status status-amber">Open</span></div><p>${esc(r.description)}</p><p>${esc(r.preferredDate)} · ${esc(r.preferredTime)}</p><button class="btn btn-primary" type="button" data-open-modal="offerModal" data-offer-request="${r.id}">Send offer</button></article>`).join("") || "<p>No open requests available.</p>";
    list.dataset.loaded = "true";
  }

  async function loadArtisanJobs() {
    const cards = document.querySelectorAll(".job-card"); if (!cards.length) return;
    const result = await api("/Artisan/Data/jobs"); const parent = cards[0].parentElement;
    parent.innerHTML = (result.data || []).map(r => `<article class="card card-pad job-card" data-job-id="${r.id}"><div class="card-head"><b>${esc(r.title || r.subCategory)} · #${r.id}</b><span class="pill">${esc(statusText(r.status))}</span></div><p>${esc(r.subCategory)} · ${esc(r.description)} · ${esc(r.area)}</p>${r.status === "Scheduled" ? `<button class="btn btn-primary" data-job-status="OnTheWay" data-job-id="${r.id}">Start travel</button>` : ""}${r.status === "OnTheWay" ? `<button class="btn btn-soft" data-location-sharing="${r.id}">Share live location</button><button class="btn btn-primary" data-job-status="Arrived" data-job-id="${r.id}">Arrived</button>` : ""}${r.status === "Arrived" ? `<button class="btn btn-primary" data-job-status="InProgress" data-job-id="${r.id}">Start work</button>` : ""}${r.status === "InProgress" ? `<button class="btn btn-primary" data-job-status="Completed" data-job-id="${r.id}">Mark complete</button>` : ""}<a class="btn btn-ghost" href="/Artisan/Job?id=${r.id}">Open job</a></article>`).join("") || "<p>No assigned jobs yet.</p>";
  }

  async function loadArtisanJob() {
    if (!requestId || path !== "/artisan/job") return;
    const result = await api("/Artisan/Data/jobs");
    const request = (result.data || []).find(job => Number(job.id) === requestId);
    if (!request) { toast("This assigned job was not found."); return; }
    const title = document.querySelector("[data-job-title]"); setPreviewText(title, request.title || request.subCategory);
    document.querySelectorAll("[data-job-description]").forEach(element => { element.textContent = request.description; });
    const category = document.querySelector("[data-job-category]"); setPreviewText(category, request.subCategory);
    const area = document.querySelector("[data-job-area]"); setPreviewText(area, request.area);
    const scheduleAt = new Date(`${request.preferredDate}T12:00:00`);
    const schedule = document.querySelector("[data-job-schedule]");
    setPreviewText(schedule, `${scheduleAt.toLocaleDateString("en-EG")} · ${request.preferredTime}`, `${scheduleAt.toLocaleDateString("ar-EG")} · ${request.preferredTime}`);
    const state = document.querySelector("[data-job-status-label]"); setPreviewText(state, statusText(request.status));
    const gallery = document.querySelector("[data-job-gallery]");
    if (gallery) gallery.innerHTML = `${photosMarkup("Customer issue photos", request.images)}${photosMarkup("Before photos", request.beforePhotos)}${photosMarkup("After photos", request.afterPhotos)}`;
  }

  async function loadAdminArtisans() {
    const grid = document.querySelector(".artisan-grid"); if (!grid) return;
    const data = await api("/Admin/Data/artisans");
    grid.innerHTML = data.map(a => {
      const documents = a.documents || [];
      const docsMarkup = documents.length
        ? documents.map(doc => {
          const url = `/Admin/Data/artisans/${encodeURIComponent(a.id)}/documents/${Number(doc.id)}`;
          return `<a class="doc" href="${url}" target="_blank" rel="noopener"><img src="${url}" alt="${esc(doc.name)}"><span>${esc(doc.name)}</span></a>`;
        }).join("")
        : "<p>No identity documents submitted.</p>";
      return `<article class="card artisan-card" data-artisan-id="${esc(a.id)}"><h3>${esc(a.name)}</h3><p>${esc(a.email)} · ${esc(a.profession)} · ${a.experienceYears} years · EGP ${Number(a.basePrice || 0).toFixed(2)}</p><p>${esc(a.verificationStatus)}</p><div class="docs"><b>Submitted verification documents</b><div class="doc-pair">${docsMarkup}</div><p>ID: ${esc(a.nationalId || "—")} · Expires: ${esc(a.nationalIdExpiry || "—")}</p></div>${["UnderReview", "Pending"].includes(a.verificationStatus) ? `<button class="btn btn-primary" data-verify-artisan="Approved" data-artisan-id="${esc(a.id)}">Approve</button> <button class="btn btn-reject" data-verify-artisan="Rejected" data-artisan-id="${esc(a.id)}">Reject</button>` : ""}</article>`;
    }).join("") || "<p>No artisans yet.</p>";
  }

  async function loadAdminData() {
    if (path === "/admin/settings") {
      const data = await api("/Admin/Data/settings");
      const range = document.querySelector("#commissionRange");
      if (range) { range.value = String(Math.round(Number(data.commissionRate || 0.15) * 100)); range.dispatchEvent(new Event("input", { bubbles: true })); }
      const text = document.querySelector("#bannerText"); if (text && data.announcement) text.value = data.announcement;
      const toggle = document.querySelector("#bannerToggle"); if (toggle) { toggle.classList.toggle("on", !!data.announcementEnabled); toggle.setAttribute("aria-checked", String(!!data.announcementEnabled)); }
    }
    if (path === "/admin/users") {
      const result = await api("/Admin/Data/users"); const body = document.querySelector("#users-body");
      if (body) body.innerHTML = result.map(u => `<tr data-filter-item data-filter-value="${esc((u.role || "").toLowerCase())}"><td><b>${esc(u.name)}</b><div class="muted">${esc(u.id)}</div></td><td>${esc(u.email)}<div>${esc(u.phone)}</div></td><td>${esc(u.role)}</td><td>${esc(new Date(u.createdAt).toLocaleDateString())}</td><td class="num">—</td><td>${esc(u.status)}</td><td><div style="display:flex;gap:6px;justify-content:flex-end"><button type="button" class="btn btn-xs ${u.status === "Active" ? "btn-danger" : "btn-primary"}" data-user-status-toggle="${u.status === "Active" ? "Suspended" : "Active"}" data-user-id="${esc(u.id)}">${u.status === "Active" ? "Suspend" : "Activate"}</button><button type="button" class="btn btn-xs btn-danger" data-user-delete data-user-id="${esc(u.id)}" aria-label="Delete ${esc(u.role)} account">Delete</button></div></td></tr>`).join("") || '<tr><td colspan="7">No users yet.</td></tr>';
    }
    if (path === "/admin/orders") {
      const data = await api("/Admin/Data/requests"); const body = document.querySelector(".data tbody");
      if (body) body.innerHTML = data.map(r => `<tr data-filter-item data-filter-value="${esc(r.status.toLowerCase())}"><td>#${r.id}</td><td>${esc(r.service)}<div>${esc(r.urgency)}</div></td><td>${esc(r.customer)}</td><td>${esc(r.artisan || "Unassigned")}</td><td>${esc(statusText(r.status))}</td></tr>`).join("") || '<tr><td colspan="5">No requests yet.</td></tr>';
    }
    if (path === "/admin/payments") {
      const data = await api("/Admin/Data/payments"); const body = document.querySelector("#paymentsTable tbody");
      if (body) body.innerHTML = data.map(p => `<tr><td>#${p.id}<div class="muted">Request #${p.serviceRequestId}</div></td><td>—</td><td>${esc(p.method)}</td><td class="num">EGP ${Number(p.amount).toFixed(2)}</td><td class="num">EGP ${Number(p.platformRevenue).toFixed(2)}</td><td class="num">EGP ${Number(p.artisanEarnings).toFixed(2)}</td><td>${esc(p.status)}</td><td>${esc(new Date(p.createdAt).toLocaleString())}${p.status === "Pending" ? `<button class="btn btn-xs btn-primary" data-payment-status="Success" data-payment-id="${p.id}">Confirm received</button>` : ""}</td></tr>`).join("") || '<tr><td colspan="8">No payments yet.</td></tr>';
      const payouts = await api("/Admin/Data/payouts");
      const payoutBody = document.querySelector("#payoutRequestsTable tbody");
      if (payoutBody) payoutBody.innerHTML = payouts.map(p => `<tr><td>#${p.id}</td><td>${esc(p.artisan)}</td><td>EGP ${Number(p.amount).toFixed(2)}</td><td>${esc(p.method)}<div class="muted">${esc(p.accountDetails)}</div></td><td>${esc(p.status)}</td><td>${esc(new Date(p.createdAt).toLocaleString())}</td><td>${p.status === "Pending" ? `<button class="btn btn-xs btn-primary" data-payout-process="true" data-payout-id="${p.id}">Pay</button> <button class="btn btn-xs btn-danger" data-payout-process="false" data-payout-id="${p.id}">Reject</button>` : esc(p.adminNote || "")}</td></tr>`).join("") || '<tr><td colspan="7">No payout requests.</td></tr>';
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

  async function loadArtisanEarnings() {
    const result = await api("/Artisan/Data/earnings");
    const stats = document.querySelectorAll(".stat-mini .v");
    if (stats[0]) stats[0].innerHTML = `${Number(result.balance || 0).toFixed(2)} <small>EGP</small>`;
    if (stats[1]) stats[1].innerHTML = `${Number(result.pendingAmount || 0).toFixed(2)} <small>EGP</small>`;
    if (stats[2]) stats[2].innerHTML = `${Number(result.totalEarned || 0).toFixed(2)} <small>EGP</small>`;
    if (stats[3]) stats[3].innerHTML = `${Number(result.commissionPaid || 0).toFixed(2)} <small>EGP</small>`;
    const body = document.querySelector("[data-earnings-table] tbody");
    if (body) body.innerHTML = (result.payments || []).map(p => `<tr data-filter-item data-filter-value="${esc(p.status.toLowerCase())}"><td>${esc(new Date(p.createdAt).toLocaleDateString())}</td><td>${esc(p.method)} <span class="muted">#${p.id}</span></td><td>#${p.serviceRequestId}</td><td>EGP ${Number(p.amount).toFixed(2)}</td><td>EGP ${Number(p.amount - p.artisanEarnings).toFixed(2)}</td><td>EGP ${Number(p.artisanEarnings).toFixed(2)}</td><td>${esc(p.status)}</td></tr>`).join("") || '<tr><td colspan="7">No earnings yet.</td></tr>';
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
      if (el.matches('[data-action="submit-review"]')) {
        const wrap = el.closest("[data-review]");
        const rating = wrap?.querySelector("[data-overall]");
        const selectedRating = rating ? [...rating.querySelectorAll("button")].filter(button => button.classList.contains("on")).length : 0;
        const criteria = [...(wrap?.querySelectorAll(".rate-row [data-rate]") || [])]
          .map(group => [...group.querySelectorAll("button")].filter(button => button.classList.contains("on")).length);
        if (!requestId || selectedRating < 1 || criteria.length !== 4 || criteria.some(value => value < 1)) {
          toast("Choose a score for the overall rating and each category."); return true;
        }
        const comment = wrap.querySelector("textarea")?.value?.trim() || null;
        api("/Customer/Data/reviews", "POST", {
          serviceRequestId: requestId,
          rating: selectedRating,
          punctuality: criteria[0],
          quality: criteria[1],
          communication: criteria[2],
          price: criteria[3],
          comment
        }).then(() => {
          toast("Review submitted.");
          wrap.querySelectorAll("button").forEach(button => button.disabled = true);
          const badge = wrap.querySelector(".pill"); if (badge) badge.textContent = "Submitted";
        }).catch(notify);
        return true;
      }
      if (el.matches('[data-action="submit-extra-cost"]')) {
        const modal = el.closest("#extraCostModal");
        const amount = Number(modal?.querySelector('[name="extra-amount"]')?.value || 0);
        const reason = modal?.querySelector('[name="extra-note"]')?.value?.trim() || modal?.querySelector('[name="extra-reason"]')?.value || "";
        if (!requestId || amount <= 0 || !reason) { toast("Enter the amount and explain the reason."); return true; }
        api(`/Artisan/Data/jobs/${requestId}/additional-costs`, "POST", { amount, reason }).then(() => { toast("Request sent to the customer."); if (modal) AA.closeModal(el); }).catch(notify);
        return true;
      }
      if (el.matches('[data-action="submit-report"]')) {
        const modal = el.closest(".modal-backdrop");
        const description = modal?.querySelector("textarea")?.value?.trim() || "";
        const issueTypes = [3, 3, 1, 5]; // PoorQuality, PoorQuality, WrongPrice, Other
        const issueType = issueTypes[modal?.querySelector("select")?.selectedIndex ?? -1];
        if (!requestId || !description || issueType === undefined) {
          toast("Select the issue and describe what happened."); return true;
        }
        api("/Customer/Data/complaints", "POST", { serviceRequestId: requestId, issueType, description })
          .then(() => { toast("Report sent to support."); if (modal) AA.closeModal(el); })
          .catch(notify);
        return true;
      }
      if (el.matches('[data-action="accept-offer"]')) { const offer = el.closest(".offer-card"); const id = Number(offer?.dataset.offerId || 0); if (!id) { toast("Offer information is missing."); return true; } const handled = old(el); document.querySelector('#acceptModal [data-action="confirm-offer"]')?.setAttribute("data-offer-id", String(id)); return handled; }
      if (el.matches('[data-action="confirm-offer"]')) { const id = Number(el.dataset.offerId || 0); if (!id) { toast("Offer information is missing."); return true; } api(`/Customer/Data/offers/${id}/accept`, "POST").then(() => location.assign(`/Customer/Request?id=${requestId}`)).catch(notify); return true; }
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
      if (path === "/customer/requestnew") {
        const requestForm = document.querySelector("[data-wizard]");
        if (requestForm) {
          initializeRequestDate(requestForm);
          requestForm.addEventListener("input", () => updateRequestPreview(requestForm));
          requestForm.addEventListener("change", () => updateRequestPreview(requestForm));
          updateRequestPreview(requestForm);
        }
      }
      if (path === "/customer/requestnew" || path === "/customer/addresses") await loadRequestOptions();
      if (path === "/customer/requestnew") {
        const requestForm = document.querySelector("[data-wizard]");
        if (requestForm) updateRequestPreview(requestForm);
      }
      if (path === "/customer/addresses") await loadAddresses();
      if (path === "/customer/favorites") await loadFavorites();
      if (path === "/customer/artisans") await loadCustomerArtisans();
      if (path === "/customer/requests") await loadCustomerRequests();
      if (path === "/customer/request") {
        await loadCustomerRequest().catch(notify);
        window.setInterval(() => loadCustomerRequest().catch(notify), 20000);
      }
      if (path === "/customer/requestcompleted") await loadCustomerCompletedRequest();
      if (path === "/customer/request" || path === "/artisan/job") await loadChat();
      if (path === "/artisan/available") {
        await loadAvailableRequests().catch(notify);
        window.setInterval(() => loadAvailableRequests().catch(notify), 30000);
      }
      if (path === "/artisan/jobs") await loadArtisanJobs();
      if (path === "/artisan/job") await loadArtisanJob();
      if (path === "/artisan/earnings") await loadArtisanEarnings();
      if (path === "/admin/artisans") await loadAdminArtisans();
      if (path.startsWith("/admin")) await loadAdminData();
      if (path === "/customer/notifications" || path === "/artisan/notifications") await loadNotifications();
      if (path === "/customer/request" && new URLSearchParams(location.search).get("photos") === "failed")
        toast("Your request was sent, but some photos could not be uploaded.");
    } catch (err) { notify(err); }
  });

  document.addEventListener("submit", async event => {
    const form = event.target;
    if (form.matches("[data-chat-form]")) {
      event.preventDefault(); event.stopImmediatePropagation();
      const input = form.querySelector("input"); const message = input?.value?.trim() || "";
      if (!requestId || !message) { toast("Write a message first."); return; }
      const url = path.startsWith("/artisan/") ? `/Artisan/Data/jobs/${requestId}/messages` : `/Customer/Data/requests/${requestId}/messages`;
      try { await api(url, "POST", { message }); if (input) input.value = ""; await loadChat(); }
      catch (err) { notify(err); }
      return;
    }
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
        const preferredDate = form.querySelector("#reqDate")?.value || "";
        const localNow = new Date();
        localNow.setMinutes(localNow.getMinutes() - localNow.getTimezoneOffset());
        const localToday = localNow.toISOString().slice(0, 10);
        if (!preferredDate || preferredDate < localToday) {
          toast(!preferredDate ? "Choose a preferred date." : "Choose today or a later date.");
          form.querySelector("#reqDate")?.focus();
          return;
        }
        const selectedTime = form.querySelector("#reqTime")?.value || "09:00";
        const time = selectedTime.match(/^\d{2}:\d{2}/)?.[0] || "09:00";
        const urgency = form.querySelector('[role="radiogroup"] .active')?.innerText.trim() || "Flexible";
        const data = await api("/Customer/Data/requests", "POST", { title: form.querySelector("#reqTitle")?.value || "", description: form.querySelector("#reqDesc")?.value || "", subCategoryId: Number(form.querySelector("#reqCategory")?.value), addressId: Number(form.querySelector("#reqAddress")?.value), urgency, preferredDate, preferredTime: `${time}:00`, notes: form.querySelector("#reqNotes")?.value || null });
        const requestImages = [...form.querySelectorAll('[data-request-image] input[type="file"]')].flatMap(input => [...(input.files || [])]);
        let imageUploadFailed = false;
        for (const file of requestImages) {
          try { await upload(`/Customer/Data/requests/${data.data.id}/images`, file); }
          catch { imageUploadFailed = true; }
        }
        location.assign(`/Customer/Request?id=${data.data.id}${imageUploadFailed ? "&photos=failed" : ""}`);
      } catch (err) { notify(err); }
    }
  }, true);

  document.addEventListener("change", async event => {
    const profileImage = event.target.closest("[data-profile-image-file]");
    if (profileImage && profileImage.files?.length) {
      try {
        const url = path.startsWith("/artisan/") ? "/Artisan/Data/profile-image" : "/Customer/Data/profile-image";
        const result = await upload(url, profileImage.files[0]);
        document.querySelectorAll(".avatar-btn img, [data-profile-image]").forEach(image => { image.src = result.url; });
        toast("Profile photo updated.");
      } catch (err) { notify(err); }
      finally { profileImage.value = ""; }
    }
    const input = event.target.closest('[data-job-photo] input[type="file"]');
    if (!input || !requestId) return;
    const stage = input.closest("[data-job-photo]").dataset.jobPhoto;
    try {
      for (const file of [...(input.files || [])]) await upload(`/Artisan/Data/jobs/${requestId}/photos/${encodeURIComponent(stage)}`, file);
      if (input.files?.length) toast("Work photos saved.");
      input.value = "";
    } catch (err) { notify(err); }
  });

  document.addEventListener("click", event => {
    const pickProfileImage = event.target.closest("[data-profile-image-pick]");
    if (pickProfileImage) { event.preventDefault(); document.querySelector("[data-profile-image-file]")?.click(); return; }
    const deleteOwnAccount = event.target.closest("[data-delete-own-account]");
    if (deleteOwnAccount) {
      event.preventDefault();
      if (!confirm("Permanently deactivate this account and remove personal details? You will be signed out.")) return;
      const endpoint = path.startsWith("/artisan/") ? "/Artisan/Data/delete-account" : "/Customer/Data/delete-account";
      api(endpoint, "POST").then(result => location.assign(result.redirectUrl || "/Auth/CustomerLogin")).catch(notify);
      return;
    }
    const addFavorite = event.target.closest("[data-add-favorite]");
    if (addFavorite) { event.preventDefault(); api(`/Customer/Data/favorites/${encodeURIComponent(addFavorite.dataset.addFavorite)}`, "POST").then(() => { addFavorite.disabled = true; addFavorite.classList.add("active"); toast("Artisan added to favorites."); }).catch(notify); return; }
    const payment = event.target.closest("[data-payment-status]");
    if (payment) { event.preventDefault(); api(`/Admin/Data/payments/${payment.dataset.paymentId}/status`, "POST", { status: payment.dataset.paymentStatus }).then(() => location.reload()).catch(notify); return; }
    const payout = event.target.closest("[data-payout-process]");
    if (payout) { event.preventDefault(); const note = payout.dataset.payoutProcess === "false" ? prompt("Reason for rejecting the payout:") : ""; if (payout.dataset.payoutProcess === "false" && !note) return; api(`/Admin/Data/payouts/${payout.dataset.payoutId}/process`, "POST", { approved: payout.dataset.payoutProcess === "true", note }).then(() => location.reload()).catch(notify); return; }
    const withdraw = event.target.closest('[data-action="request-payout"]');
    if (withdraw) { event.preventDefault(); const amount = Number(prompt("Payout amount in EGP:") || 0); const method = prompt("Payout method (for example InstaPay):") || ""; const accountDetails = prompt("Payout account details:") || ""; if (amount > 0 && method && accountDetails) api("/Artisan/Data/payouts", "POST", { amount, method, accountDetails }).then(() => { toast("Payout request submitted."); loadArtisanEarnings(); }).catch(notify); return; }
    const costDecision = event.target.closest("[data-additional-cost-decision]");
    if (costDecision) {
      event.preventDefault();
      api(`/Customer/Data/additional-costs/${costDecision.dataset.additionalCostDecision}/decision`, "POST", { approved: costDecision.dataset.approved === "true" })
        .then(() => loadCustomerRequest()).catch(notify);
      return;
    }
    const userStatus = event.target.closest("[data-user-status-toggle]");
    if (userStatus) { event.preventDefault(); api(`/Admin/Data/users/${encodeURIComponent(userStatus.dataset.userId)}/status`, "POST", { status: userStatus.dataset.userStatusToggle }).then(() => location.reload()).catch(notify); return; }
    const userDelete = event.target.closest("[data-user-delete]");
    if (userDelete) {
      event.preventDefault();
      if (!confirm("Delete this account? The user will lose access and personal details will be anonymized. Transaction history will be retained.")) return;
      api(`/Admin/Data/users/${encodeURIComponent(userDelete.dataset.userId)}`, "DELETE")
        .then(() => location.reload()).catch(notify);
      return;
    }
    const saveSettings = event.target.closest('[data-action="save-settings"]');
    if (saveSettings) {
      event.preventDefault();
      const model = { commissionRate: Number(document.querySelector("#commissionRange")?.value || 15) / 100, announcement: document.querySelector("#bannerText")?.value || "", announcementEnabled: document.querySelector("#bannerToggle")?.getAttribute("aria-checked") === "true" };
      api("/Admin/Data/settings", "POST", model).then(() => toast("Settings saved.")).catch(notify);
      return;
    }
    const shareLocation = event.target.closest("[data-location-sharing]");
    if (shareLocation) {
      event.preventDefault();
      if (!navigator.geolocation) { toast("This browser does not provide location access."); return; }
      if (locationWatchId !== null) { navigator.geolocation.clearWatch(locationWatchId); locationWatchId = null; shareLocation.textContent = "Share live location"; return; }
      const request = Number(shareLocation.dataset.locationSharing);
      locationWatchId = navigator.geolocation.watchPosition(position => {
        api(`/Artisan/Data/jobs/${request}/location`, "POST", { latitude: position.coords.latitude, longitude: position.coords.longitude }).catch(notify);
      }, error => { locationWatchId = null; toast(error.message || "Location access was denied."); }, { enableHighAccuracy: true, maximumAge: 10000, timeout: 15000 });
      shareLocation.textContent = "Stop sharing location";
      return;
    }
    const removeFavorite = event.target.closest("[data-remove-favorite]");
    if (removeFavorite) { event.preventDefault(); api(`/Customer/Data/favorites/${encodeURIComponent(removeFavorite.dataset.removeFavorite)}`, "DELETE").then(() => loadFavorites()).catch(notify); return; }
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
