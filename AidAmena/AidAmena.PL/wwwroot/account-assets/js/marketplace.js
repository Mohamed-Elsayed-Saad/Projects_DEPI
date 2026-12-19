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
  const formatMoney = value => `EGP ${Number(value || 0).toLocaleString("en-EG", { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;
  const locationName = (english, arabic) => document.documentElement.lang === "ar" ? (arabic || english || "") : (english || arabic || "");
  const notify = err => toast(err.message || "Could not save changes.");
  const statusText = value => ({ Open: "Open", Scheduled: "Scheduled", OnTheWay: "On the way", Arrived: "Arrived", InProgress: "In progress", Completed: "Completed", Cancelled: "Cancelled" }[value] || value);
  const photosMarkup = (title, photos) => photos?.length ? `<div style="margin-top:12px"><b>${title}</b><div style="display:flex;gap:8px;flex-wrap:wrap;margin-top:8px">${photos.map(url => `<a href="${esc(url)}" target="_blank" rel="noopener"><img src="${esc(url)}" alt="${title}" loading="lazy" style="width:110px;height:84px;object-fit:cover;border-radius:10px"></a>`).join("")}</div></div>` : "";
  const renderStatusTimeline = (element, request) => {
    if (!element) return;
    const labels = { Open: ["Request posted", "تم إنشاء الطلب"], Scheduled: ["Offer accepted", "تم قبول العرض"], OnTheWay: ["Artisan on the way", "الحرفي في الطريق"], Arrived: ["Artisan arrived", "وصل الحرفي"], InProgress: ["Work started", "بدأ العمل"], Completed: ["Work completed", "اكتمل العمل"], Cancelled: ["Request cancelled", "تم إلغاء الطلب"] };
    const events = request.statusHistory || [];
    element.innerHTML = events.map((event, index) => {
      const label = labels[event.status] || [statusText(event.status), statusText(event.status)];
      const detail = event.status === "Scheduled" ? `${document.documentElement.lang === "ar" ? "قيمة العرض المقبول" : "Accepted offer"} · EGP ${Number(request.acceptedOfferPrice || request.totalPrice || 0).toFixed(2)}` : new Date(event.createdAt).toLocaleString(document.documentElement.lang === "ar" ? "ar-EG" : "en-EG");
      const active = index === events.length - 1 && !["Completed", "Cancelled"].includes(event.status);
      return `<div class="tl-item ${active ? "active" : "done"}"><span class="tl-dot"><span class="ms">${active ? "schedule" : "check"}</span></span><div class="tl-body"><b data-en="${esc(label[0])}" data-ar="${esc(label[1])}">${esc(document.documentElement.lang === "ar" ? label[1] : label[0])}</b><span>${esc(detail)}</span></div></div>`;
    }).join("") || `<div class="tl-item active"><span class="tl-dot"><span class="ms">schedule</span></span><div class="tl-body"><b>${esc(statusText(request.status))}</b><span>${esc(new Date(request.createdAt).toLocaleString())}</span></div></div>`;
  };
  const renderJobProgress = (element, status) => {
    if (!element) return;
    const steps = [["Offer accepted", "تم قبول العرض"], ["On the way", "في الطريق"], ["In progress", "جاري التنفيذ"], ["Completed", "اكتمل العمل"]];
    const index = ({ Scheduled: 0, OnTheWay: 1, Arrived: 2, InProgress: 2, Completed: 3 })[status] ?? -1;
    element.innerHTML = steps.map(([en, ar], stepIndex) => `<span class="job-step ${stepIndex < index || status === "Completed" ? "done" : stepIndex === index ? "active" : ""}"><span class="ms">${stepIndex < index || status === "Completed" ? "check" : stepIndex === index ? "construction" : "radio_button_unchecked"}</span><span data-en="${esc(en)}" data-ar="${esc(ar)}">${esc(document.documentElement.lang === "ar" ? ar : en)}</span></span>`).join("");
  };
  let locationWatchId = null;
  let pendingJobPhotoUploads = 0;
  let requestLocations = [];
  let requestAddresses = [];
  let requestCityIds = [];
  let requestHasSelectedArtisan = false;
  let addressSaveInProgress = false;

  async function loadRequestOptions() {
    const artisanId = new URLSearchParams(location.search).get("artisanId");
    const options = await api(`/Customer/Data/request-options${artisanId ? `?artisanId=${encodeURIComponent(artisanId)}` : ""}`);
    const tariff = options.selectedArtisan ? Number(options.selectedArtisan.basePrice) : null;
    const tariffText = tariff === null
      ? (document.documentElement.lang === "ar" ? "اختار حرفي" : "Choose an artisan")
      : `EGP ${tariff.toLocaleString("en-EG", { minimumFractionDigits: 0, maximumFractionDigits: 2 })}`;
    const tariffLabel = document.querySelector("[data-base-tariff]");
    const previewTariff = document.querySelector("[data-preview-tariff]");
    if (tariffLabel) tariffLabel.textContent = tariffText;
    if (previewTariff) previewTariff.textContent = tariffText;
    const chooseArtisan = document.querySelector("[data-choose-artisan]");
    if (chooseArtisan) {
      chooseArtisan.hidden = Boolean(options.selectedArtisan);
      chooseArtisan.style.display = options.selectedArtisan ? "none" : "inline-block";
    }
    const tariffCaption = document.querySelector("[data-tariff-label]");
    if (tariffCaption && options.selectedArtisan) {
      const arabic = document.documentElement.lang === "ar";
      tariffCaption.textContent = arabic ? `السعر الأساسي لـ ${options.selectedArtisan.name}` : `Starting price · ${options.selectedArtisan.name}`;
    }
    const category = document.querySelector("[data-service-options]");
    if (category) category.innerHTML = '<option value="">Choose a service</option>' + options.services.map(s => `<option value="${s.id}">${esc(s.name)}</option>`).join("");
    if (category && options.selectedArtisan) {
      const supportedServices = new Set(options.selectedArtisan.serviceIds || []);
      if (supportedServices.size > 0)
        [...category.options].forEach(option => { if (option.value && !supportedServices.has(Number(option.value))) option.remove(); });
      if (category.options.length > 1 && (!options.selectedArtisan || supportedServices.size > 0)) category.selectedIndex = 1;
    }
    const savedAddresses = document.querySelector("[data-address-options]");
    requestLocations = options.villages || [];
    requestAddresses = options.addresses || [];
    // Backfill a saved home address for older customer accounts that still have
    // their registration village but no Address row, so the request can select it.
    if (!requestAddresses.length && options.homeVillageId) {
      const home = requestLocations.find(item => Number(item.id) === Number(options.homeVillageId));
      if (home) {
        try {
          await api("/Customer/Data/addresses", "POST", {
            label: document.documentElement.lang === "ar" ? "المنزل" : "Home",
            street: document.documentElement.lang === "ar" ? "عنوان المنزل" : "Home address",
            villageId: Number(home.id)
          });
          const saved = await api("/Customer/Data/addresses");
          requestAddresses = saved.data || [];
        } catch (error) {
          notify(error);
        }
      }
    }
    requestCityIds = options.selectedArtisan?.cityIds || [];
    requestHasSelectedArtisan = Boolean(options.selectedArtisan);
    if (savedAddresses) {
      const addresses = requestAddresses;
      savedAddresses.innerHTML = '<option value="">Choose a saved address</option>' + addresses.map(addressOptionMarkup).join("");
      const addressHelp = document.querySelector("[data-no-address-help]");
      if (addressHelp) {
        addressHelp.hidden = addresses.length > 0;
        if (!addresses.length) addressHelp.textContent = "No saved address is linked to your account. Add one below to continue.";
      }
      if (addresses.length) {
        const homeAddress = addresses.find(address => Number(address.villageId) === Number(options.homeVillageId));
        savedAddresses.value = String((homeAddress || addresses[0]).id);
        updateRequestLocation(savedAddresses);
      }
      savedAddresses.addEventListener("change", () => {
        updateRequestLocation(savedAddresses);
        const panel = document.querySelector("[data-inline-address]");
        if (panel && savedAddresses.value) panel.hidden = true;
      });
      const addAddressButton = document.querySelector("[data-toggle-new-address]");
      if (addAddressButton && requestHasSelectedArtisan && !requestCityIds.length) addAddressButton.disabled = true;
      addAddressButton?.addEventListener("click", () => {
        const panel = document.querySelector("[data-inline-address]");
        if (!panel) return;
        panel.hidden = !panel.hidden;
        if (!panel.hidden) {
          savedAddresses.value = "";
          refreshAddressCoverageWarning(Number(document.querySelector("#reqCity")?.value || 0));
        }
      });
      if (!addresses.length) {
        const panel = document.querySelector("[data-inline-address]");
        if (panel) panel.hidden = false;
        populateGovernorates();
        const home = requestLocations.find(item => Number(item.id) === Number(options.homeVillageId));
        if (home) {
          const governorate = document.querySelector("#reqGovernorate");
          if (governorate) governorate.value = String(home.governorateId);
          populateCities(home.cityId, home.id);
          const label = document.querySelector("#newAddressLabel");
          const street = document.querySelector("#newAddressStreet");
          if (label && !label.value) label.value = document.documentElement.lang === "ar" ? "المنزل" : "Home";
          if (street && !street.value) street.value = document.documentElement.lang === "ar" ? "عنوان المنزل" : "Home address";
        }
      }
    }
    document.querySelector("#reqGovernorate")?.addEventListener("change", () => {
      populateCities();
      clearRequestAddressForLocationChange();
    });
    document.querySelector("#reqCity")?.addEventListener("change", () => {
      populateVillages();
      clearRequestAddressForLocationChange();
    });
    document.querySelector("#reqArea")?.addEventListener("change", selectAddressForVillage);
    document.querySelector("[data-save-inline-address]")?.addEventListener("click", saveInlineAddress);
  }

  function addressOptionMarkup(a) {
    const location = requestLocations.find(v => Number(v.id) === Number(a.villageId));
    const village = locationName(a.villageName, a.villageNameAr || location?.nameAr);
    const city = locationName(a.cityName, a.cityNameAr || location?.cityAr);
    const governorate = locationName(a.governorateName, a.governorateNameAr || location?.governorateAr);
    return `<option value="${a.id}" data-village="${esc(village)}" data-city="${esc(city)}" data-governorate="${esc(governorate)}" data-village-id="${a.villageId}" data-city-id="${a.cityId}" data-governorate-id="${location?.governorateId || ""}">${esc(a.label)} — ${esc(a.street)}, ${esc(village)}</option>`;
  }

  function populateGovernorates() {
    const select = document.querySelector("#reqGovernorate");
    if (!select) return;
    const unique = [...new Map(requestLocations.map(v => [Number(v.governorateId), locationName(v.governorate, v.governorateAr)])).entries()].sort((a,b) => a[1].localeCompare(b[1]));
    select.innerHTML = '<option value="">Choose governorate</option>' + unique.map(([id,name]) => `<option value="${id}">${esc(name)}</option>`).join("");
    select.disabled = unique.length === 0;
    populateCities();
  }

  function populateCities(selectedCityId = 0, selectedVillageId = 0) {
    const governorate = document.querySelector("#reqGovernorate");
    const city = document.querySelector("#reqCity");
    if (!city) return;
    const govId = Number(governorate?.value || 0);
    const locations = requestLocations.filter(v => !govId || Number(v.governorateId) === govId);
    const unique = [...new Map(locations.map(v => [Number(v.cityId), locationName(v.city, v.cityAr)])).entries()].sort((a,b) => a[1].localeCompare(b[1]));
    city.innerHTML = '<option value="">Choose city</option>' + unique.map(([id,name]) => `<option value="${id}">${esc(name)}</option>`).join("");
    if (selectedCityId) city.value = String(selectedCityId);
    city.disabled = !govId || unique.length === 0;
    populateVillages(selectedVillageId);
  }

  function populateVillages(selectedVillageId = 0) {
    const city = document.querySelector("#reqCity");
    const area = document.querySelector("#reqArea");
    if (!area) return;
    const cityId = Number(city?.value || 0);
    const villages = requestLocations.filter(v => Number(v.cityId) === cityId);
    area.innerHTML = '<option value="">Choose village / district</option>' + villages.map(v => `<option value="${v.id}">${esc(locationName(v.name, v.nameAr))}</option>`).join("");
    if (selectedVillageId) area.value = String(selectedVillageId);
    area.disabled = !cityId || villages.length === 0;
  }

  function clearRequestAddressForLocationChange() {
    const address = document.querySelector("#reqAddress");
    if (address) address.value = "";
    const panel = document.querySelector("[data-inline-address]");
    if (panel) panel.hidden = true;
    refreshAddressCoverageWarning(0);
  }

  function selectAddressForVillage() {
    const villageId = Number(document.querySelector("#reqArea")?.value || 0);
    const addressSelect = document.querySelector("#reqAddress");
    const saved = requestAddresses.find(item => Number(item.villageId) === villageId);
    if (addressSelect) addressSelect.value = saved ? String(saved.id) : "";
    if (saved) {
      updateRequestLocation(addressSelect);
      document.querySelector("[data-inline-address]").hidden = true;
    } else if (villageId) {
      const panel = document.querySelector("[data-inline-address]");
      if (panel) panel.hidden = false;
      const label = document.querySelector("#newAddressLabel");
      const street = document.querySelector("#newAddressStreet");
      if (label && !label.value) label.value = document.documentElement.lang === "ar" ? "المنزل" : "Home";
      if (street && !street.value) street.value = document.documentElement.lang === "ar" ? "عنوان المنزل" : "Home address";
      refreshAddressCoverageWarning(Number(document.querySelector("#reqCity")?.value || 0));
    }
  }

  function refreshAddressCoverageWarning(cityId) {
    const warning = document.querySelector("[data-address-area-warning]");
    if (!warning) return;
    const outsideCoverage = Boolean(requestHasSelectedArtisan && (requestCityIds.length ? cityId && !requestCityIds.includes(cityId) : true));
    warning.hidden = !outsideCoverage;
    warning.textContent = outsideCoverage
      ? requestCityIds.length
        ? "The selected artisan does not serve this city. Choose one of the artisan's service cities or choose a different artisan."
        : "The selected artisan has no service areas configured. Choose another artisan."
      : "";
  }

  async function loadCustomerProfileLocation() {
    const governorate = document.querySelector("#profileGovernorate");
    const city = document.querySelector("#profileCity");
    const village = document.querySelector("#profileVillage");
    if (!governorate || !city || !village) return;
    const options = await api("/Customer/Data/request-options");
    const home = (options.villages || []).find(item => Number(item.id) === Number(options.homeVillageId));
    if (!home) {
      for (const select of [governorate, city, village]) {
        select.innerHTML = '<option value="">No registration location found</option>';
        select.disabled = true;
      }
      return;
    }
    const govName = locationName(home.governorate, home.governorateAr);
    const cityName = locationName(home.city, home.cityAr);
    const villageName = locationName(home.name, home.nameAr);
    governorate.innerHTML = `<option value="${home.governorateId}">${esc(govName)}</option>`;
    city.innerHTML = `<option value="${home.cityId}">${esc(cityName)}</option>`;
    village.innerHTML = `<option value="${home.id}">${esc(villageName)}</option>`;
    governorate.disabled = city.disabled = village.disabled = true;
  }

  async function loadArtisanProfileLocation() {
    const serviceArea = document.querySelector("#artisanProfileServiceArea");
    const homeLocation = document.querySelector("#artisanProfileHomeLocation");
    if (!serviceArea || !homeLocation) return;
    const data = await api("/Artisan/Data/profile-location");
    const cities = data.serviceCities || [];
    serviceArea.innerHTML = cities.length
      ? cities.map(city => `<option>${esc(locationName(city.name, city.nameAr))}</option>`).join("")
      : '<option>No service area saved</option>';
    const home = data.home;
    homeLocation.value = home
      ? [locationName(home.village, home.villageAr), locationName(home.city, home.cityAr), locationName(home.governorate, home.governorateAr)].filter(Boolean).join("، ")
      : "No registration location found";
    const profileForm = document.querySelector("[data-profile-form]");
    if (profileForm) {
      profileForm.elements.bio.value = data.bio || "";
      profileForm.elements.profession.value = data.profession || "";
      profileForm.elements.experienceYears.value = data.experienceYears ?? 0;
      profileForm.elements.basePrice.value = data.basePrice ?? 0;
    }
    const headerLocation = document.querySelector("#artisanProfileHeaderLocation");
    const trade = data.profession || "";
    const areaNames = cities.map(city => locationName(city.name, city.nameAr));
    if (headerLocation) headerLocation.textContent = [trade, areaNames.join(", ") || (home ? locationName(home.city, home.cityAr) : "")].filter(Boolean).join(" · ");
    const ratingText = Number(data.avgRating || 0).toFixed(1);
    const jobsText = String(data.completedJobs || 0);
    ["#artisanProfileHeaderRating", "#artisanProfileRating"].forEach(selector => { const node = document.querySelector(selector); if (node) node.textContent = ratingText; });
    ["#artisanProfileHeaderJobs", "#artisanProfileCompletedJobs"].forEach(selector => { const node = document.querySelector(selector); if (node) node.textContent = jobsText; });
    renderArtisanPortfolio(data.portfolio || []);
  }

  function renderArtisanPortfolio(items) {
    const grid = document.querySelector("#artisanPortfolioGrid");
    if (!grid) return;
    const count = document.querySelector("#artisanPortfolioCount");
    const empty = document.querySelector("#artisanPortfolioEmpty");
    const photos = Array.isArray(items) ? items : [];
    if (count) count.textContent = document.documentElement.lang === "ar" ? `${photos.length} صور` : `${photos.length} photos`;
    if (empty) empty.hidden = photos.length > 0;
    const uploadTile = grid.querySelector("[data-portfolio-upload]");
    grid.querySelectorAll("[data-portfolio-item]").forEach(node => node.remove());
    photos.forEach(item => {
      const article = document.createElement("div");
      article.className = "upload-item";
      article.dataset.portfolioItem = String(item.id);
      const image = document.createElement("img");
      image.src = item.imageUrl;
      image.alt = item.title || "Portfolio work";
      image.loading = "lazy";
      const remove = document.createElement("button");
      remove.className = "upload-remove";
      remove.type = "button";
      remove.dataset.deletePortfolio = String(item.id);
      remove.setAttribute("aria-label", "Remove portfolio photo");
      remove.innerHTML = '<span class="ms">close</span>';
      article.append(image, remove);
      grid.insertBefore(article, uploadTile);
    });
    if (uploadTile) uploadTile.hidden = photos.length >= 6;
  }

  async function saveInlineAddress() {
    const villageId = Number(document.querySelector("#reqArea")?.value || 0);
    const labelInput = document.querySelector("#newAddressLabel");
    const streetInput = document.querySelector("#newAddressStreet");
    const label = labelInput?.value.trim() || (document.documentElement.lang === "ar" ? "المنزل" : "Home");
    const street = streetInput?.value.trim() || (document.documentElement.lang === "ar" ? "عنوان المنزل" : "Home address");
    if (streetInput && !streetInput.value.trim()) streetInput.value = street;
    if (!villageId) {
      toast("Choose governorate, city, and village first.");
      document.querySelector("#reqGovernorate")?.focus();
      return false;
    }
    try {
      await api("/Customer/Data/addresses", "POST", {
        label, street,
        building: document.querySelector("#newAddressBuilding")?.value.trim() || null,
        apartment: document.querySelector("#newAddressApartment")?.value.trim() || null,
        villageId
      });
      const result = await api("/Customer/Data/addresses");
      const created = (result.data || []).find(a => Number(a.villageId) === villageId && a.label === label && a.street === street);
      const select = document.querySelector("#reqAddress");
      if (!created || !select) throw new Error("Address saved, but it could not be loaded. Please reopen the address list.");
      select.insertAdjacentHTML("beforeend", addressOptionMarkup(created));
      requestAddresses.push(created);
      select.value = String(created.id);
      document.querySelector("[data-inline-address]").hidden = true;
      updateRequestLocation(select);
      document.querySelector("[data-no-address-help]").hidden = true;
      document.querySelector("#reqDate")?.focus();
      toast("Address saved and selected for this request.");
      return true;
    } catch (err) { notify(err); return false; }
  }

  function updateRequestLocation(addressSelect) {
    const option = addressSelect.selectedOptions?.[0];
    if (!option?.value) {
      populateGovernorates();
      refreshAddressCoverageWarning(0);
      return;
    }
    const village = requestLocations.find(item => Number(item.id) === Number(option.dataset.villageId));
    if (!village) return;
    const governorate = document.querySelector("#reqGovernorate");
    if (governorate) {
      const entries = [...new Map(requestLocations.map(item => [Number(item.governorateId), locationName(item.governorate, item.governorateAr)])).entries()].sort((a,b) => a[1].localeCompare(b[1]));
      governorate.innerHTML = '<option value="">Choose governorate</option>' + entries.map(([id,name]) => `<option value="${id}">${esc(name)}</option>`).join("");
      governorate.value = String(village.governorateId);
      governorate.disabled = false;
    }
    populateCities(village.cityId, village.id);
    refreshAddressCoverageWarning(Number(village.cityId));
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

  async function loadCustomerDashboard() {
    const requestsContainer = document.querySelector("[data-customer-home-requests]");
    if (!requestsContainer) return;
    const arabic = document.documentElement.lang === "ar";
    const language = arabic ? "ar-EG" : "en-EG";
    const money = value => `EGP ${Number(value || 0).toLocaleString(language, { minimumFractionDigits: 0, maximumFractionDigits: 2 })}`;
    const requestUrl = request => `${request.status === "Completed" ? "/Customer/RequestCompleted" : "/Customer/Request"}?id=${encodeURIComponent(request.id)}`;
    const label = (en, ar) => arabic ? ar : en;
    const activeStatuses = new Set(["Scheduled", "OnTheWay", "Arrived", "InProgress"]);
    const openStatuses = new Set(["Open", ...activeStatuses]);
    const statusLabel = status => ({
      Open: ["Open", "مفتوح"], Scheduled: ["Scheduled", "مجدول"], OnTheWay: ["On the way", "في الطريق"],
      Arrived: ["Arrived", "وصل الحرفي"], InProgress: ["In progress", "جاري التنفيذ"],
      Completed: ["Completed", "مكتمل"], Cancelled: ["Cancelled", "ملغي"]
    }[status] || [status || "—", status || "—"]);
    const setLocalized = (selector, en, ar) => {
      const element = document.querySelector(selector);
      if (element) setPreviewText(element, en, ar);
    };

    const [requestResult, favoritesResult] = await Promise.all([
      api("/Customer/Data/requests"),
      api("/Customer/Data/favorites")
    ]);
    const requests = Array.isArray(requestResult.data) ? requestResult.data : [];
    const favorites = Array.isArray(favoritesResult) ? favoritesResult : (favoritesResult.data || []);
    const activeRequests = requests.filter(request => openStatuses.has(request.status));
    const latestActiveJob = requests.find(request => activeStatuses.has(request.status));

    const dateElement = document.querySelector("[data-dashboard-date]");
    if (dateElement) setPreviewText(dateElement, new Date().toLocaleDateString("en-EG", { dateStyle: "full" }), new Date().toLocaleDateString("ar-EG", { dateStyle: "full" }));
    const availableFavorites = favorites.filter(artisan => /available|متاح/i.test(artisan.availability || "")).length;
    const escrowAmount = requests.filter(request => request.paymentStatus === "Pending" && openStatuses.has(request.status))
      .reduce((total, request) => total + Number(request.totalPrice || request.acceptedOfferPrice || 0), 0);
    setLocalized("[data-dashboard-active-count]", String(activeRequests.length), String(activeRequests.length));
    setLocalized("[data-dashboard-active-trend]", `${activeRequests.length} active`, `${activeRequests.length} نشطة`);
    setLocalized("[data-dashboard-active-foot]", "Requests currently in progress", "طلباتك الجارية حاليًا");
    setLocalized("[data-dashboard-escrow]", Number(escrowAmount).toLocaleString(language, { maximumFractionDigits: 2 }), Number(escrowAmount).toLocaleString(language, { maximumFractionDigits: 2 }));
    setLocalized("[data-dashboard-favorite-count]", String(favorites.length), String(favorites.length));
    setLocalized("[data-dashboard-favorite-trend]", `${availableFavorites} available`, `${availableFavorites} متاح`);

    const recent = requests.slice(0, 3);
    requestsContainer.innerHTML = recent.map(request => {
      const date = request.createdAt ? new Date(request.createdAt).toLocaleDateString(language) : "";
      const title = request.title || request.subCategory || label("Service request", "طلب خدمة");
      const status = statusLabel(request.status);
      const price = Number(request.totalPrice || request.acceptedOfferPrice || request.customerBudget || 0);
      return `<a class="request-card" href="${requestUrl(request)}"><span class="req-icon"><span class="ms">home_repair_service</span></span><div class="req-body"><div class="req-title">${esc(title)} <span class="pill">${esc(label(...status))}</span></div><div class="req-meta">${esc(request.subCategory || "")} · ${esc(request.area || "")} · #${esc(request.id)} · ${esc(date)}</div><p>${esc(request.description || "")}</p><strong>${price > 0 ? esc(money(price)) : esc(label("No price set", "لم يُحدد سعر بعد"))}</strong></div></a>`;
    }).join("") || `<p class="card-sub" data-en="No requests yet. Start by creating a new request." data-ar="لا توجد طلبات حتى الآن. ابدأ بطلب جديد.">${label("No requests yet. Start by creating a new request.", "لا توجد طلبات حتى الآن. ابدأ بطلب جديد.")}</p>`;

    const offersByRequest = await Promise.all(requests.filter(request => openStatuses.has(request.status) && Number(request.offerCount) > 0)
      .map(async request => {
        try {
          const detail = await api(`/Customer/Data/requests/${encodeURIComponent(request.id)}`);
          return (detail.offers || []).filter(offer => offer.status === "Pending").map(offer => ({ ...offer, request }));
        } catch { return []; }
      }));
    const pendingOffers = offersByRequest.flat().sort((a, b) => new Date(b.createdAt) - new Date(a.createdAt));
    setLocalized("[data-dashboard-offer-count]", String(pendingOffers.length), String(pendingOffers.length));
    setLocalized("[data-dashboard-offer-badge]", String(pendingOffers.length), String(pendingOffers.length));
    setLocalized("[data-dashboard-offer-trend]", pendingOffers.length ? label("Need your decision", "بانتظار قرارك") : label("No pending offers", "لا توجد عروض معلقة"), pendingOffers.length ? "بانتظار قرارك" : "لا توجد عروض معلقة");
    setLocalized("[data-dashboard-offer-foot]", "Offers waiting for your decision", "العروض التي تنتظر قرارك");
    const offersContainer = document.querySelector("[data-customer-home-offers]");
    if (offersContainer) offersContainer.innerHTML = pendingOffers.slice(0, 3).map(offer => {
      const request = offer.request;
      const image = offer.artisanProfileImageUrl || "/account-assets/img/a2.jpg";
      return `<a class="request-card" href="${requestUrl(request)}" style="display:flex;align-items:center;gap:10px;padding:10px;border:1px solid var(--line-soft);border-radius:14px;color:inherit;text-decoration:none"><img src="${esc(image)}" alt="${esc(offer.artisanName)}" loading="lazy" style="width:42px;height:42px;border-radius:50%;object-fit:cover"><span style="flex:1;min-width:0"><b>${esc(offer.artisanName)}</b><span class="card-sub" style="display:block">${esc(request.title || request.subCategory || "")}</span></span><b>${esc(money(offer.price))}</b></a>`;
    }).join("") || `<p class="card-sub" data-en="No new offers yet." data-ar="لا توجد عروض جديدة حتى الآن.">${label("No new offers yet.", "لا توجد عروض جديدة حتى الآن.")}</p>`;
    const offersLink = document.querySelector("[data-dashboard-offer-link]");
    if (offersLink) offersLink.href = pendingOffers.length ? requestUrl(pendingOffers[0].request) : "/Customer/Requests";

    const favoritesContainer = document.querySelector("[data-customer-home-favorites]");
    if (favoritesContainer) favoritesContainer.innerHTML = favorites.slice(0, 3).map(artisan => {
      const image = artisan.profileImageUrl || "/account-assets/img/a2.jpg";
      return `<a href="/Artisan/Details/${encodeURIComponent(artisan.artisanId)}" style="display:flex;align-items:center;gap:10px;padding:8px;border:1px solid var(--line-soft);border-radius:14px;color:inherit;text-decoration:none"><img src="${esc(image)}" alt="${esc(artisan.name)}" loading="lazy" style="width:42px;height:42px;border-radius:50%;object-fit:cover"><span style="flex:1"><b>${esc(artisan.name)}</b><span class="card-sub" style="display:block">${esc(artisan.profession || "")}</span></span><span class="pill">${esc(artisan.availability || "")}</span></a>`;
    }).join("") || `<p class="card-sub" data-en="No saved artisans yet." data-ar="لم تحفظ أي حرفي في المفضلة بعد.">${label("No saved artisans yet.", "لم تحفظ أي حرفي في المفضلة بعد.")}</p>`;

    const activeCard = document.querySelector("[data-customer-active-job]");
    const activeEmpty = document.querySelector("[data-customer-active-empty]");
    if (activeCard && latestActiveJob) {
      activeCard.hidden = false;
      if (activeEmpty) activeEmpty.hidden = true;
      const title = latestActiveJob.title || latestActiveJob.subCategory || label("Active request", "طلب نشط");
      const artisan = latestActiveJob.artisanName || label("Waiting for an artisan", "في انتظار الحرفي");
      const status = statusLabel(latestActiveJob.status);
      setLocalized("[data-dashboard-active-meta]", `${status[0]} · #${latestActiveJob.id}`, `${status[1]} · #${latestActiveJob.id}`);
      setLocalized("[data-dashboard-active-title]", title, title);
      const details = [latestActiveJob.subCategory, latestActiveJob.area, artisan].filter(Boolean).join(" · ");
      setLocalized("[data-dashboard-active-description]", details, details);
      const link = document.querySelector("[data-dashboard-active-link]");
      if (link) link.href = requestUrl(latestActiveJob);
      const chat = activeCard.querySelector("[data-dashboard-active-chat]");
      if (chat) chat.href = requestUrl(latestActiveJob);
      const steps = activeCard.querySelector("[data-dashboard-active-steps]");
      if (steps) {
        const current = ({ Scheduled: 0, OnTheWay: 1, Arrived: 2, InProgress: 3 })[latestActiveJob.status] ?? 0;
        steps.innerHTML = Array.from({ length: 5 }, (_, index) => `<span style="background:${index <= current ? "var(--accent, #18d979)" : "rgba(255,255,255,.18)"}"></span>`).join("");
      }
    } else {
      if (activeCard) activeCard.hidden = true;
      if (activeEmpty) activeEmpty.hidden = false;
    }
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
    if (request.status === "Completed" && path === "/customer/request") {
      location.replace(`/Customer/Payment?id=${encodeURIComponent(request.id)}`);
      return;
    }
    const agreedPrice = Number(request.acceptedOfferPrice || 0);
    const agreedPriceElement = document.querySelector("[data-request-agreed-price]");
    if (agreedPriceElement) agreedPriceElement.textContent = agreedPrice > 0 ? `EGP ${agreedPrice.toLocaleString("en-EG", { minimumFractionDigits: 2, maximumFractionDigits: 2 })}` : (document.documentElement.lang === "ar" ? "لم يتم قبول عرض بعد" : "No accepted offer yet");
    const totalPriceElement = document.querySelector("[data-request-total-price]");
    if (totalPriceElement) totalPriceElement.textContent = Number(request.totalPrice || 0) > 0 ? `EGP ${Number(request.totalPrice).toLocaleString("en-EG", { minimumFractionDigits: 2, maximumFractionDigits: 2 })}` : "—";
    renderStatusTimeline(document.querySelector("[data-request-timeline]"), request);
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
      list.innerHTML = (result.offers || []).map(o => `<div class="offer-card" data-offer-id="${o.id}" data-offer-name="${esc(o.artisanName)}" data-offer-price="EGP ${Number(o.price).toFixed(2)}" data-offer-price-value="${Number(o.price)}"><img class="thumb" src="${esc(o.artisanProfileImageUrl || "/account-assets/img/a2.jpg")}" alt="${esc(o.artisanName)}"><div class="who"><b>${esc(o.artisanName)}</b><span>${esc(o.artisanProfession || request.subCategory)}</span></div><div class="amount"><b>EGP ${Number(o.price).toFixed(2)}</b></div><span class="pill">${esc(o.status)}</span>${o.status === "Pending" ? `<button class="btn btn-primary btn-sm" type="button" data-action="accept-offer" data-offer-id="${o.id}">Accept</button>` : ""}</div>`).join("") || "<p>No offers yet.</p>";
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
    await loadCustomerAdditionalCosts(requestId);
  }

  async function loadCustomerAdditionalCosts(id = requestId) {
    const section = document.querySelector("[data-additional-costs]");
    if (!section || !id) return;
    const costs = await api(`/Customer/Data/requests/${id}/additional-costs`);
    const language = document.documentElement.lang === "ar" ? "ar" : "en";
    const isArabic = language === "ar";
    const statusLabels = isArabic
      ? { Pending: "بانتظار موافقتك", Approved: "وافقت", Rejected: "مرفوض" }
      : { Pending: "Awaiting your approval", Approved: "Approved", Rejected: "Declined" };
    const cards = (costs.data || []).map(cost => {
      const status = statusLabels[cost.status] || cost.status;
      const requestedAt = cost.createdAt ? new Date(cost.createdAt).toLocaleString(isArabic ? "ar-EG" : "en-EG") : "";
      const amount = `EGP ${Number(cost.amount || 0).toLocaleString(isArabic ? "ar-EG" : "en-EG", { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;
      return `<article data-cost-card class="card card-pad" style="margin-top:12px;border-color:${cost.status === "Pending" ? "#f0d39a" : "var(--line)"};background:${cost.status === "Pending" ? "#fffaf0" : "var(--surface, #fff)"}"><div class="card-head"><div><b>${isArabic ? "الحرفي طلب تكلفة إضافية" : "The artisan requested an additional cost"}</b><p class="card-sub">${esc(requestedAt)}</p></div><span class="pill ${cost.status === "Pending" ? "pill-amber" : "pill-soft"}">${esc(status)}</span></div><div style="font-size:22px;font-weight:700;margin:10px 0">${esc(amount)}</div><p>${esc(cost.reason)}</p>${cost.status === "Pending" ? `<div style="display:flex;gap:8px;flex-wrap:wrap"><button class="btn btn-primary" type="button" data-additional-cost-decision="${cost.id}" data-approved="true">${isArabic ? "موافقة على التكلفة" : "Approve extra cost"}</button><button class="btn btn-ghost" type="button" data-additional-cost-decision="${cost.id}" data-approved="false">${isArabic ? "رفض" : "Decline"}</button></div>` : ""}</article>`;
    });
    section.querySelectorAll("article[data-cost-card]").forEach(card => card.remove());
    const empty = section.querySelector("[data-costs-empty]");
    if (empty) empty.hidden = cards.length > 0;
    section.insertAdjacentHTML("beforeend", cards.join(""));
  }

  function renderLiveLocation(request) {
    const panel = document.querySelector("[data-live-location]"); if (!panel) return;
    if (!request.artisanLatitude || !request.artisanLongitude) { panel.textContent = request.status === "OnTheWay" || request.status === "Arrived" ? "Waiting for the artisan to share location…" : "Live location appears after the artisan starts travelling."; return; }
    const lat = Number(request.artisanLatitude), lng = Number(request.artisanLongitude);
    const map = `https://www.google.com/maps?q=${encodeURIComponent(`${lat},${lng}`)}`;
    panel.innerHTML = `Last location update: ${esc(new Date(request.locationUpdatedAt).toLocaleString())} · <a href="${map}" target="_blank" rel="noopener">Open map</a>`;
  }

  async function loadCustomerCompletedRequest() {
    if (!requestId || !["/customer/requestcompleted", "/customer/payment"].includes(path)) return;
    const result = await api(`/Customer/Data/requests/${requestId}`);
    const request = result.request;
    if (path === "/customer/payment" && request.status !== "Completed") {
      location.replace(`/Customer/Request?id=${encodeURIComponent(request.id)}`);
      return;
    }
    const title = document.querySelector("[data-request-title]"); if (title) title.textContent = request.title || request.subCategory;
    const reference = document.querySelector("[data-request-ref]"); if (reference) reference.textContent = `#${request.id}`;
    const status = document.querySelector("#jobStatus"); if (status) status.textContent = statusText(request.status);
    const statusLabel = document.querySelector("[data-request-status]"); if (statusLabel) statusLabel.textContent = statusText(request.status);
    const description = document.querySelector("[data-request-description]"); if (description) description.textContent = request.description;
    const category = document.querySelector("[data-request-category]"); if (category) category.textContent = request.subCategory;
    const serviceDate = document.querySelector("[data-request-date]"); if (serviceDate) serviceDate.textContent = new Date(`${request.preferredDate}T12:00:00`).toLocaleDateString(document.documentElement.lang === "ar" ? "ar-EG" : "en-EG");
    const serviceArea = document.querySelector("[data-request-area]"); if (serviceArea) serviceArea.textContent = request.area || request.addressLabel || "—";
    const total = document.querySelector("[data-request-total]"); if (total) total.textContent = `EGP ${Number(request.totalPrice || 0).toFixed(2)}`;
    const agreedLine = document.querySelector("[data-request-agreed-line]"); if (agreedLine) agreedLine.textContent = `EGP ${Number(request.acceptedOfferPrice || request.totalPrice || 0).toFixed(2)}`;
    const payment = document.querySelector("[data-request-payment]");
    if (payment) payment.textContent = request.paymentMethod ? `${request.paymentMethod} · ${request.paymentStatus || "Pending"}` : "Not recorded";
    const paymentBadge = document.querySelector("[data-request-payment-badge]");
    if (paymentBadge) paymentBadge.textContent = request.paymentStatus || (document.documentElement.lang === "ar" ? "غير مسجل" : "Not recorded");
    const payButton = document.querySelector('[data-action="pay-online"]');
    if (payButton) payButton.hidden = request.status !== "Completed" || request.paymentStatus === "Success";
    const cashButton = document.querySelector('[data-action="pay-cash"]');
    if (cashButton) cashButton.hidden = request.status !== "Completed" || request.paymentStatus === "Success" || request.paymentMethod === "Cash";
    const escrowNote = document.querySelector("[data-escrow-note]");
    if (escrowNote) escrowNote.textContent = request.paymentStatus === "Success"
      ? (document.documentElement.lang === "ar" ? `تم تأكيد الدفع (${request.paymentMethod || "Online"}).` : `Payment confirmed (${request.paymentMethod || "Online"}).`)
      : request.paymentMethod === "Cash"
        ? (document.documentElement.lang === "ar" ? "الدفع نقدًا للحرفي؛ حالة الدفع تتحدث بعد تأكيد استلام المبلغ." : "Pay the artisan in cash. The status changes after receipt is confirmed.")
        : (document.documentElement.lang === "ar" ? "الدفع متاح بعد اكتمال الشغل، وحالة الدفع الإلكتروني تتحدث بعد تأكيد Stripe." : "Pay after the work is completed. Online payment status updates after Stripe confirms.");
    const artisan = document.querySelector("[data-artisan-name]"); if (artisan) artisan.textContent = request.artisanName || "Not assigned";
    const artisanImage = document.querySelector("[data-artisan-image]"); if (artisanImage) { artisanImage.src = request.artisanProfileImageUrl || "/account-assets/img/a2.jpg"; artisanImage.alt = request.artisanName || "Artisan"; }
    const artisanDetails = document.querySelector("[data-artisan-details]"); if (artisanDetails) artisanDetails.textContent = [request.artisanProfession, request.area].filter(Boolean).join(" · ") || "Assigned artisan";
    renderStatusTimeline(document.querySelector("[data-request-timeline]"), request);
    const workPhotos = document.querySelector("[data-work-photos]");
    if (workPhotos) workPhotos.innerHTML = `${photosMarkup("Before", request.beforePhotos)}${photosMarkup("After", request.afterPhotos)}` || (document.documentElement.lang === "ar" ? "لا توجد صور مرفقة لهذا الطلب." : "No work photos were attached to this request.");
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
    const isArabic = document.documentElement.lang === "ar";
    const emptyState = document.querySelector('[data-filter-area="available"] [data-empty]');
    const renderMessage = message => {
      const raw = String(message || "");
      let localized = raw;
      if (isArabic) {
        if (/must be approved/i.test(raw)) localized = "لازم الإدارة توافق على حساب الحرفي الأول قبل ما تظهر له الطلبات.";
        else if (/not linked to any service/i.test(raw)) localized = "التخصص بتاعك مش مربوط بخدمات لسه. حدّث تخصصاتك من الملف الشخصي.";
        else if (/no service area is selected/i.test(raw)) localized = "مافيش منطقة خدمة محددة في ملفك. أضف مدينة واحدة على الأقل.";
        else if (/no open requests match/i.test(raw)) localized = "مفيش طلبات مفتوحة مطابقة لتخصصك ومناطق خدمتك حاليًا.";
        else if (/could not be loaded/i.test(raw)) localized = "تعذر تحميل الطلبات. حدّث الصفحة وحاول تاني.";
      }
      list.innerHTML = `<p class="card card-pad" role="status">${esc(localized)}</p>`;
      if (emptyState) emptyState.classList.remove("show");
      list.dataset.loaded = "true";
    };
    let result;
    try { result = await api("/Artisan/Data/requests"); }
    catch (error) {
      renderMessage(error.message || "Requests could not be loaded. Refresh the page and try again.");
      return;
    }
    const requests = result.data || [];
    if (!requests.length) {
      renderMessage(result.message || (isArabic ? "مفيش طلبات مفتوحة متاحة ليك حاليًا." : "No open requests available to you right now."));
      return;
    }
    list.innerHTML = requests.map(r => {
      const budget = Number(r.customerBudget ?? r.totalPrice ?? 0);
      const budgetLabel = budget > 0
        ? `${isArabic ? "ميزانية العميل" : "Customer budget"} · ${formatMoney(budget)}`
        : (isArabic ? "لم يحدد العميل ميزانية" : "No customer budget set");
      const photos = (r.images || []).map((url, index) => `<a href="${esc(url)}" target="_blank" rel="noopener noreferrer" aria-label="${isArabic ? "عرض صورة المشكلة" : "View issue photo"} ${index + 1}"><img src="${esc(url)}" alt="${isArabic ? "صورة المشكلة" : "Issue photo"} ${index + 1}" loading="lazy" style="width:92px;height:72px;object-fit:cover;border-radius:10px;border:1px solid var(--line-soft)"></a>`).join("");
      const service = String(r.subCategory || "");
      const trade = /plumb|faucet|sink|سباك|حوض|حنفي/.test(service.toLowerCase()) ? "plumbing" : /electric|breaker|كهرب/.test(service.toLowerCase()) ? "electrical" : /carpent|shelf|نجار|رفوف/.test(service.toLowerCase()) ? "carpentry" : /air.?condition|\bac\b|تكييف/.test(service.toLowerCase()) ? "ac" : "all";
      const offerAction = r.artisanOfferStatus === "Pending"
        ? `<span class="pill pill-amber">${isArabic ? "عرضك مستني رد العميل" : "Your offer is awaiting the customer"}</span>`
        : `<button class="btn btn-primary" type="button" data-open-modal="offerModal" data-offer-request="${r.id}">${isArabic ? "إرسال عرض" : "Send offer"}</button>`;
      return `<article class="card card-pad" data-filter-item data-filter-value="${trade}" data-request-id="${r.id}"><div class="card-head"><div><b>${esc(r.title || r.subCategory)}</b><p class="card-sub">${esc(r.subCategory)} · ${esc(r.area)} · #${r.id}</p></div><span class="status status-amber">${isArabic ? "مفتوح" : "Open"}</span></div><p>${esc(r.description)}</p><div class="card-sub" style="display:flex;gap:14px;align-items:center;flex-wrap:wrap;margin:10px 0"><span>${esc(r.preferredDate)} · ${esc(r.preferredTime)}</span><strong>${esc(budgetLabel)}</strong></div>${photos ? `<div style="display:flex;gap:8px;flex-wrap:wrap;margin:10px 0" aria-label="${isArabic ? "صور المشكلة" : "Issue photos"}">${photos}</div>` : ""}${offerAction}</article>`;
    }).join("") || "<p>No open requests available.</p>";
    list.dataset.loaded = "true";
    if (emptyState) emptyState.classList.remove("show");
    window.AA?.reapplyFilter?.('[data-filter-area="available"]');
  }

  async function loadArtisanJobs() {
    const cards = document.querySelectorAll(".job-card"); if (!cards.length) return;
    const parent = cards[0].parentElement;
    parent.innerHTML = `<p>${document.documentElement.lang === "ar" ? "جارٍ تحميل طلباتك وشغلك..." : "Loading your requests and jobs…"}</p>`;
    let result;
    try { result = await api("/Artisan/Data/jobs"); }
    catch (error) {
      parent.innerHTML = `<p class="card card-pad" role="status">${esc(error.message || (document.documentElement.lang === "ar" ? "تعذر تحميل الشغل." : "Jobs could not be loaded."))}</p>`;
      return;
    }
    const isArabic = document.documentElement.lang === "ar";
    parent.innerHTML = (result.data || []).map(r => {
      const photos = (r.images || []).map((url, index) => `<a href="${esc(url)}" target="_blank" rel="noopener noreferrer" aria-label="${isArabic ? "عرض صورة الطلب" : "View request photo"} ${index + 1}"><img src="${esc(url)}" alt="${isArabic ? "صورة الطلب" : "Request photo"} ${index + 1}" loading="lazy" style="width:92px;height:72px;object-fit:cover;border-radius:10px"></a>`).join("");
      const isOpenAssignment = r.status === "Open";
      const offerAction = r.artisanOfferStatus === "Pending"
        ? `<span class="pill pill-amber">${isArabic ? "العرض مستني رد العميل" : "Offer awaiting customer"}</span>`
        : `<button class="btn btn-primary" type="button" data-open-modal="offerModal" data-offer-request="${r.id}">${isArabic ? "إرسال عرض" : "Send offer"}</button>`;
      const progressAction = r.status === "Scheduled"
        ? `<button class="btn btn-primary" data-job-status="OnTheWay" data-job-id="${r.id}">${isArabic ? "ابدأ التحرك" : "Start travel"}</button>`
        : ["OnTheWay", "Arrived"].includes(r.status)
          ? `<button class="btn btn-primary" data-job-status="InProgress" data-job-id="${r.id}">${isArabic ? "ابدأ التنفيذ" : "Start work"}</button>`
          : r.status === "InProgress"
            ? `<button class="btn btn-primary" data-job-status="Completed" data-job-id="${r.id}">${isArabic ? "تم الإنجاز" : "Mark complete"}</button>`
            : "";
      const state = isOpenAssignment
        ? (r.artisanOfferStatus === "Pending" ? (isArabic ? "بانتظار رد العميل" : "Awaiting customer") : (isArabic ? "طلب جديد · أرسل عرضك" : "New request · send an offer"))
        : statusText(r.status);
      const cardStatus = isOpenAssignment ? "open" : r.status === "Completed" ? "completed" : ["Scheduled", "OnTheWay", "Arrived", "InProgress"].includes(r.status) ? "active scheduled" : "active";
      return `<article class="card card-pad job-card" data-filter-item data-filter-value="${cardStatus}" data-job-id="${r.id}"><div class="card-head"><div><b>${esc(r.title || r.subCategory)} · #${r.id}</b><p class="card-sub">${esc(r.subCategory)} · ${esc(r.area)} · ${esc(r.preferredDate)} · ${esc(r.preferredTime)}</p></div><span class="pill">${esc(state)}</span></div><p>${esc(r.description)}</p>${r.customerBudget ? `<strong>${isArabic ? "ميزانية العميل" : "Customer budget"}: ${formatMoney(r.customerBudget)}</strong>` : ""}${photos ? `<div style="display:flex;gap:8px;flex-wrap:wrap;margin:10px 0" aria-label="${isArabic ? "صور المشكلة" : "Issue photos"}">${photos}</div>` : ""}<div style="display:flex;gap:8px;flex-wrap:wrap;margin-top:12px">${isOpenAssignment ? `${offerAction}<button class="btn btn-ghost" type="button" data-decline-job="${r.id}">${isArabic ? (r.artisanOfferStatus === "Pending" ? "سحب العرض" : "رفض الطلب") : (r.artisanOfferStatus === "Pending" ? "Withdraw offer" : "Decline request")}</button>` : progressAction}<a class="btn btn-ghost" href="/Artisan/Job?id=${r.id}">${isArabic ? "تفاصيل الشغل" : "Open job"}</a></div></article>`;
    }).join("") || `<p>${isArabic ? "مفيش طلبات مسندة ليك أو شغل قائم لحد دلوقتي." : "No requests are assigned to you yet."}</p>`;
    window.AA?.reapplyFilter?.('[data-filter-area="jobs"]');
  }

  async function loadArtisanJob() {
    if (!requestId || path !== "/artisan/job") return;
    let result;
    try { result = await api(`/Artisan/Data/jobs/${requestId}`); }
    catch (error) { toast(error.message || "This assigned job was not found."); return; }
    const request = result.data;
    if (!request) { toast("This assigned job was not found."); return; }
    const nextJobStatus = request.status === "Scheduled" ? "OnTheWay" : ["OnTheWay", "Arrived"].includes(request.status) ? "InProgress" : request.status === "InProgress" ? "Completed" : null;
    const nextJobLabel = { OnTheWay: ["Start travel", "ابدأ التحرك"], InProgress: ["Start work", "ابدأ التنفيذ"], Completed: ["Mark complete", "تم الإنجاز"] }[nextJobStatus];
    document.querySelectorAll('[data-action="advance-job"]').forEach(button => {
      button.dataset.jobId = String(request.id);
      button.dataset.nextStatus = nextJobStatus || "";
      button.hidden = !nextJobStatus || request.status === "Open";
      button.disabled = !nextJobStatus || (nextJobStatus === "Completed" && pendingJobPhotoUploads > 0);
      const label = button.querySelector("[data-job-action-label]");
      if (label && nextJobLabel) setPreviewText(label, nextJobLabel[0], nextJobLabel[1]);
    });
    const formatMoney = value => `EGP ${Number(value || 0).toLocaleString("en-EG", { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;
    const title = document.querySelector("[data-job-title]"); setPreviewText(title, request.title || request.subCategory);
    const jobReference = document.querySelector("[data-job-reference]"); if (jobReference) jobReference.textContent = `AM-${request.id}`;
    const jobCreated = document.querySelector("[data-job-created]"); if (jobCreated) jobCreated.textContent = new Date(request.createdAt).toLocaleString(document.documentElement.lang === "ar" ? "ar-EG" : "en-EG");
    document.querySelectorAll("[data-job-description]").forEach(element => { element.textContent = request.description; });
    const category = document.querySelector("[data-job-category]"); setPreviewText(category, request.subCategory);
    const area = document.querySelector("[data-job-area]"); setPreviewText(area, request.area);
    const notes = document.querySelector("[data-job-notes]"); if (notes) notes.textContent = request.notes || (document.documentElement.lang === "ar" ? "لم يضف العميل ملاحظات وصول." : "The customer did not add access notes.");
    const scheduleAt = new Date(`${request.preferredDate}T12:00:00`);
    const schedule = document.querySelector("[data-job-schedule]");
    setPreviewText(schedule, `${scheduleAt.toLocaleDateString("en-EG")} · ${request.preferredTime}`, `${scheduleAt.toLocaleDateString("ar-EG")} · ${request.preferredTime}`);
    const state = document.querySelector("[data-job-status-label]"); setPreviewText(state, statusText(request.status));
    renderJobProgress(document.querySelector("[data-job-steps]"), request.status);
    const customerName = document.querySelector("[data-customer-name]"); if (customerName) customerName.textContent = request.customerName || "Customer";
    const customerImage = document.querySelector("[data-customer-image]"); if (customerImage) { customerImage.src = request.customerProfileImageUrl || "/account-assets/img/c1.jpg"; customerImage.alt = request.customerName || "Customer"; }
    const customerLocation = document.querySelector("[data-customer-location]"); if (customerLocation) customerLocation.textContent = request.area || (document.documentElement.lang === "ar" ? "عميل · طلب مسند" : "Customer · assigned request");
    const price = Number(request.totalPrice || request.acceptedOfferPrice || 0);
    const jobPrice = document.querySelector("[data-job-price]"); if (jobPrice) jobPrice.textContent = formatMoney(price);
    const commission = document.querySelector("[data-job-commission]"); if (commission) commission.textContent = `− ${formatMoney(request.platformCommission)}`;
    const commissionLabel = document.querySelector("[data-job-commission-label]");
    if (commissionLabel) { const rate = Number(request.commissionRate || 0) * 100; setPreviewText(commissionLabel, `Platform commission ${rate}%`, `عمولة المنصة ${rate}%`); }
    const earnings = document.querySelector("[data-job-earnings]"); if (earnings) earnings.textContent = formatMoney(request.artisanEarnings);
    renderStatusTimeline(document.querySelector("[data-job-timeline]"), request);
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
      if (body) body.innerHTML = data.map(p => `<tr><td>#${p.id}<div class="muted">Request #${p.serviceRequestId}</div></td><td>—</td><td>${esc(p.method)}</td><td class="num">EGP ${Number(p.amount).toFixed(2)}</td><td class="num">EGP ${Number(p.platformRevenue).toFixed(2)}</td><td class="num">EGP ${Number(p.artisanEarnings).toFixed(2)}</td><td>${esc(p.status)}</td><td>${esc(new Date(p.createdAt).toLocaleString())}${p.status === "Pending" && p.method === "Cash" ? `<button class="btn btn-xs btn-primary" data-payment-status="Success" data-payment-id="${p.id}">Confirm cash received</button>` : p.status === "Pending" && p.method === "Online" ? `<span class="muted">Awaiting provider confirmation</span>` : ""}</td></tr>`).join("") || '<tr><td colspan="8">No payments yet.</td></tr>';
      const payouts = await api("/Admin/Data/payouts");
      const payoutBody = document.querySelector("#payoutRequestsTable tbody");
      if (payoutBody) payoutBody.innerHTML = payouts.map(p => `<tr><td>#${p.id}</td><td>${esc(p.artisan)}</td><td>EGP ${Number(p.amount).toFixed(2)}</td><td>${esc(p.method)}<div class="muted">${esc(p.accountDetails)}</div></td><td>${esc(p.status)}</td><td>${esc(new Date(p.createdAt).toLocaleString())}</td><td>${p.status === "Pending" ? `<button class="btn btn-xs btn-primary" data-payout-process="true" data-payout-id="${p.id}" title="Send the transfer through the selected provider first">Mark as sent</button> <button class="btn btn-xs btn-danger" data-payout-process="false" data-payout-id="${p.id}">Reject</button>` : esc(p.adminNote || "")}</td></tr>`).join("") || '<tr><td colspan="7">No payout requests.</td></tr>';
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
    if (list) list.innerHTML = (result.data || []).map(n => {
      const action = n.actionUrl
        ? `<a class="btn btn-primary btn-sm" href="${esc(n.actionUrl)}" style="margin-top:8px">${customer ? (document.documentElement.lang === "ar" ? "مراجعة الدفع" : "Review payment") : "Open"}</a>`
        : "";
      return `<div class="notif-row ${n.isRead ? "" : "unread"}" data-notification-id="${esc(n.id)}" data-filter-item data-filter-value="${n.isRead ? "read" : "unread"}"><span class="ic"><span class="ms">notifications</span></span><div class="body"><b>${esc(n.message)}</b>${action}</div><span class="when">${esc(new Date(n.createdAt).toLocaleString())}</span>${n.isRead ? "" : '<button class="icon-btn" type="button" data-action="mark-read" aria-label="Mark as read"><span class="ms">mark_email_read</span></button>'}</div>`;
    }).join("") || "<p>No notifications.</p>";
  }

  async function loadArtisanEarnings() {
    const result = await api("/Artisan/Data/earnings");
    const stats = document.querySelectorAll(".stat-mini .v");
    if (stats[0]) stats[0].innerHTML = `${Number(result.balance || 0).toFixed(2)} <small>EGP</small>`;
    if (stats[1]) stats[1].innerHTML = `${Number(result.pendingAmount || 0).toFixed(2)} <small>EGP</small>`;
    if (stats[2]) stats[2].innerHTML = `${Number(result.totalEarned || 0).toFixed(2)} <small>EGP</small>`;
    if (stats[3]) stats[3].innerHTML = `${Number(result.commissionPaid || 0).toFixed(2)} <small>EGP</small>`;
    const walletAvailable = document.querySelector("[data-wallet-available]"); if (walletAvailable) walletAvailable.textContent = Number(result.balance || 0).toFixed(2);
    const walletClearing = document.querySelector("[data-wallet-clearing]"); if (walletClearing) walletClearing.textContent = Number(result.pendingAmount || 0).toFixed(2);
    const walletEarned = document.querySelector("[data-wallet-earned]"); if (walletEarned) walletEarned.textContent = Number(result.totalEarned || 0).toFixed(2);
    const body = document.querySelector("[data-earnings-table] tbody");
    if (body) {
      const rows = [
        ...(result.payments || []).map(p => ({ date: p.createdAt, kind: "job", id: p.id, method: p.method, requestId: p.serviceRequestId, amount: p.amount, commission: p.amount - p.artisanEarnings, net: p.artisanEarnings, status: p.status })),
        ...(result.payouts || []).map(p => ({ date: p.createdAt, kind: "payout", id: p.id, method: `Withdrawal · ${p.method}`, requestId: null, amount: -p.amount, commission: null, net: p.amount, status: p.status }))
      ].sort((a, b) => new Date(b.date) - new Date(a.date));
      body.innerHTML = rows.map(p => `<tr data-filter-item data-filter-value="${p.kind} ${esc(p.status.toLowerCase())}"><td>${esc(new Date(p.date).toLocaleDateString())}</td><td>${esc(p.method)} <span class="muted">#${p.id}</span></td><td>${p.requestId ? `#${p.requestId}` : "—"}</td><td>${p.amount < 0 ? "− " : ""}EGP ${Math.abs(Number(p.amount)).toFixed(2)}</td><td>${p.commission === null ? "—" : `− EGP ${Number(p.commission).toFixed(2)}`}</td><td>EGP ${Number(p.net).toFixed(2)}</td><td>${esc(p.status)}</td></tr>`).join("") || '<tr><td colspan="7">No earnings or withdrawals yet.</td></tr>';
      window.AA?.reapplyFilter?.('[data-filter-area="earnings"]');
    }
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
      if (el.matches('[data-action="advance-job"]')) { const card = el.closest("[data-job-id]"); const id = Number(el.dataset.jobId || card?.dataset.jobId || requestId || 0); const status = el.dataset.nextStatus || "Completed"; if (!id) { toast("Job information is missing. Open this button from an assigned job."); return true; } api(`/Artisan/Data/jobs/${id}/status`, "POST", { status }).then(() => location.reload()).catch(notify); return true; }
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
      if (path === "/customer/profile") await loadCustomerProfileLocation();
      if (path === "/artisan/profile") await loadArtisanProfileLocation();
      if (path === "/customer/requestnew") {
        const requestForm = document.querySelector("[data-wizard]");
        if (requestForm) updateRequestPreview(requestForm);
      }
      if (path === "/customer/addresses") await loadAddresses();
      if (path === "/customer") await loadCustomerDashboard();
      if (path === "/customer/favorites") await loadFavorites();
      if (path === "/customer/artisans") await loadCustomerArtisans();
      if (path === "/customer/requests") await loadCustomerRequests();
      if (path === "/customer/request") {
        await loadCustomerRequest().catch(notify);
        window.setInterval(() => loadCustomerRequest().catch(notify), 20000);
        window.setInterval(() => loadCustomerAdditionalCosts().catch(notify), 8000);
      }
      if (path === "/customer/requestcompleted" || path === "/customer/payment") await loadCustomerCompletedRequest();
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

  document.addEventListener("aa:language", () => {
    if (path === "/customer" && document.querySelector("[data-customer-home-requests]"))
      loadCustomerDashboard().catch(notify);
  });

  document.addEventListener("click", event => {
    const onlinePay = event.target.closest('[data-action="pay-online"]');
    if (onlinePay) {
      event.preventDefault();
      if (!requestId) { toast("Request information is missing."); return; }
      onlinePay.disabled = true;
      api(`/Customer/Data/requests/${requestId}/payment/checkout`, "POST")
        .then(result => { if (!result.checkoutUrl) throw new Error("The payment provider did not return a checkout link."); location.assign(result.checkoutUrl); })
        .catch(notify).finally(() => { onlinePay.disabled = false; });
      return;
    }
    const cashPay = event.target.closest('[data-action="pay-cash"]');
    if (cashPay) {
      event.preventDefault();
      if (!requestId || !confirm("Choose cash payment to the artisan? The payment stays pending until receipt is confirmed.")) return;
      cashPay.disabled = true;
      api(`/Customer/Data/requests/${requestId}/payment/cash`, "POST")
        .then(() => loadCustomerCompletedRequest())
        .catch(notify).finally(() => { cashPay.disabled = false; });
      return;
    }
    const next = event.target.closest("[data-wizard-next]");
    if (!next || !next.closest('[data-wpane="2"]')) return;
    const warning = document.querySelector("[data-address-area-warning]");
    const address = document.querySelector("#reqAddress");
    if (address && !address.value) {
      event.preventDefault();
      event.stopImmediatePropagation();
      if (addressSaveInProgress) return;
      if (Number(document.querySelector("#reqArea")?.value || 0)) {
        addressSaveInProgress = true;
        next.disabled = true;
        saveInlineAddress().then(saved => {
          next.disabled = false;
          addressSaveInProgress = false;
          if (saved) next.click();
        }).finally(() => {
          addressSaveInProgress = false;
          next.disabled = false;
        });
      } else {
        toast("Choose your governorate, city, and village. We will save it as your home address.");
        document.querySelector("#reqGovernorate")?.focus();
      }
      return;
    }
    if (warning && !warning.hidden) {
      event.preventDefault();
      event.stopImmediatePropagation();
      toast(warning.textContent);
    }
  }, true);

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
      if (path.startsWith("/artisan")) {
        model.profession = fd.get("profession") || "";
        model.experienceYears = Number(fd.get("experienceYears") || 0);
        model.basePrice = Number(fd.get("basePrice") || 0);
      }
      try {
        await api(path.startsWith("/artisan") ? "/Artisan/Data/profile" : "/Customer/Data/profile", "POST", model);
        if (path.startsWith("/artisan")) await loadArtisanProfileLocation();
        toast("Profile saved.");
      } catch (err) { notify(err); }
    }
    if (form.matches("[data-address-form]")) {
      event.preventDefault();
      const fd = new FormData(form); const fields = form.querySelectorAll("select,input,textarea");
      try {
        await api("/Customer/Data/addresses", "POST", { label: fd.get("label"), villageId: Number(fd.get("villageId")), street: fd.get("street"), building: fd.get("building"), apartment: fd.get("apartment") });
        const returnUrl = new URLSearchParams(location.search).get("returnUrl");
        const safeReturnUrl = returnUrl?.startsWith("/Customer/RequestNew") ? returnUrl : location.pathname;
        location.assign(safeReturnUrl);
      } catch (err) { notify(err); }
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
        const customerBudgetValue = form.querySelector("#reqBudget")?.value;
        const data = await api("/Customer/Data/requests", "POST", { title: form.querySelector("#reqTitle")?.value || "", description: form.querySelector("#reqDesc")?.value || "", subCategoryId: Number(form.querySelector("#reqCategory")?.value), addressId: Number(form.querySelector("#reqAddress")?.value), urgency, preferredDate, preferredTime: `${time}:00`, notes: form.querySelector("#reqNotes")?.value || null, artisanId: new URLSearchParams(location.search).get("artisanId") || null, customerBudget: customerBudgetValue ? Number(customerBudgetValue) : null });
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
    const portfolioFile = event.target.closest("[data-portfolio-file]");
    if (portfolioFile && portfolioFile.files?.length) {
      const file = portfolioFile.files[0];
      try {
        await upload("/Artisan/Data/portfolio", file);
        await loadArtisanProfileLocation();
        toast("Portfolio photo saved.");
      } catch (err) { notify(err); }
      finally { portfolioFile.value = ""; }
      return;
    }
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
    const files = [...(input.files || [])];
    if (!files.length) return;
    const completeButtons = [...document.querySelectorAll('[data-action="advance-job"][data-next-status="Completed"]')];
    pendingJobPhotoUploads++;
    completeButtons.forEach(button => { button.disabled = true; });
    let savedAny = false;
    try {
      for (const file of files) {
        await upload(`/Artisan/Data/jobs/${requestId}/photos/${encodeURIComponent(stage)}`, file);
        savedAny = true;
      }
      input.closest("[data-upload-grid]")?.querySelectorAll(".upload-item").forEach(item => item.remove());
      toast("Work photos saved.");
    } catch (err) {
      notify(err);
      if (!savedAny) input.closest("[data-upload-grid]")?.querySelectorAll(".upload-item").forEach(item => item.remove());
    } finally {
      input.value = "";
      pendingJobPhotoUploads = Math.max(0, pendingJobPhotoUploads - 1);
      if (savedAny) await loadArtisanJob().catch(notify);
      else completeButtons.forEach(button => { button.disabled = false; });
    }
  });

  document.addEventListener("click", event => {
    const deletePortfolio = event.target.closest("[data-delete-portfolio]");
    if (deletePortfolio) {
      event.preventDefault();
      if (!confirm("Remove this photo from your portfolio?")) return;
      api(`/Artisan/Data/portfolio/${deletePortfolio.dataset.deletePortfolio}`, "DELETE")
        .then(() => loadArtisanProfileLocation())
        .catch(notify);
      return;
    }
    const saveProfile = event.target.closest("[data-profile-save]");
    if (!saveProfile) return;
    event.preventDefault();
    document.querySelector("[data-profile-form]")?.requestSubmit();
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
    if (payout) { event.preventDefault(); const approved = payout.dataset.payoutProcess === "true"; if (approved && !confirm("Have you already sent this transfer through the selected provider? Only confirm after the funds are sent.")) return; const note = approved ? "" : prompt("Reason for rejecting the payout:"); if (!approved && !note) return; api(`/Admin/Data/payouts/${payout.dataset.payoutId}/process`, "POST", { approved, note }).then(() => location.reload()).catch(notify); return; }
    const withdraw = event.target.closest('[data-action="request-payout"]');
    if (withdraw) { event.preventDefault(); const dialog = document.querySelector("#payoutDialog"); if (dialog && !dialog.open) dialog.showModal(); return; }
    if (event.target.closest("[data-close-payout]")) { document.querySelector("#payoutDialog")?.close(); return; }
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
    const declineJob = event.target.closest("[data-decline-job]");
    if (declineJob) {
      event.preventDefault();
      if (!confirm(document.documentElement.lang === "ar" ? "ترفض الطلب وترجعه للطلبات المتاحة لحرفيين معتمدين آخرين؟" : "Decline this request and return it to other approved artisans?")) return;
      declineJob.disabled = true;
      api(`/Artisan/Data/jobs/${declineJob.dataset.declineJob}/decline`, "POST")
        .then(() => { toast(document.documentElement.lang === "ar" ? "تم رفض الطلب وإتاحته لحرفيين آخرين." : "Request declined and returned to the marketplace."); loadArtisanJobs(); })
        .catch(error => { declineJob.disabled = false; notify(error); });
      return;
    }
    const offer = event.target.closest("[data-offer-request]"); if (offer) { document.querySelector("#offerModal [name=rate]")?.setAttribute("data-request-id", offer.dataset.offerRequest); return; }
    const job = event.target.closest("[data-job-status]");
    if (job) { event.preventDefault(); api(`/Artisan/Data/jobs/${job.dataset.jobId}/status`, "POST", { status: job.dataset.jobStatus }).then(() => location.reload()).catch(notify); return; }
    const verify = event.target.closest("[data-verify-artisan]");
    if (verify) { event.preventDefault(); api(`/Admin/Data/artisans/${encodeURIComponent(verify.dataset.artisanId)}/verification`, "POST", { status: verify.dataset.verifyArtisan }).then(() => location.reload()).catch(notify); }
    const resolve = event.target.closest("[data-resolve-complaint]");
    if (resolve) { event.preventDefault(); const resolution = prompt("Resolution note:"); if (resolution) api(`/Admin/Data/complaints/${resolve.dataset.resolveComplaint}/resolve`, "POST", { resolution }).then(() => location.reload()).catch(notify); }
  }, true);
  document.addEventListener("submit", event => {
    if (event.target.matches("#payoutForm")) {
      event.preventDefault(); event.stopImmediatePropagation();
      const form = event.target; const data = new FormData(form);
      const model = { amount: Number(data.get("amount")), method: String(data.get("method") || ""), accountDetails: String(data.get("accountDetails") || "").trim() };
      api("/Artisan/Data/payouts", "POST", model).then(() => {
        form.reset(); document.querySelector("#payoutDialog")?.close();
        toast("Withdrawal request submitted for admin review."); loadArtisanEarnings();
      }).catch(notify);
      return;
    }
    if (event.target.matches("[data-address-form], [data-profile-form]") || (path === "/customer/requestnew" && event.target.matches("[data-wizard]"))) event.stopImmediatePropagation();
  }, true);
  document.addEventListener("change", event => {
    if (event.target.matches('#payoutForm select[name="method"]')) {
      const label = document.querySelector("#payoutAccountLabel");
      if (label) label.textContent = event.target.value === "InstaPay" ? "Mobile number or InstaPay ID" : "Egyptian mobile number";
    }
  });
})();
