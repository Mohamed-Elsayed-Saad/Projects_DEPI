(() => {
  const role = document.querySelector('meta[name="assistant-role"]')?.content || "";
  const endpointByRole = {
    Customer: "/Customer/Data/ai/ask",
    Artisan: "/Artisan/Data/ai/ask",
    Admin: "/Admin/Data/ai/ask"
  };
  const endpoint = endpointByRole[role];
  if (!endpoint) return;

  const token = document.querySelector('meta[name="csrf-token"]')?.content || "";
  const rtl = document.documentElement.dir === "rtl";
  const promptsByRole = {
    Customer: [
      { label: "Find an artisan", url: "/Customer/Artisans" },
      { label: "Check my requests", url: "/Customer/Requests" },
      { label: "Browse services", url: "/Customer/Services" }
    ],
    Artisan: [
      { label: "Find an open job", url: "/Artisan/Available" },
      { label: "Check my earnings", url: "/Artisan/Earnings" },
      { label: "View my schedule", url: "/Artisan/Schedule" }
    ],
    Admin: [
      { label: "Find an artisan", url: "/Admin/Artisans" },
      { label: "Check open complaints", url: "/Admin/Complaints" },
      { label: "View payments", url: "/Admin/Payments" }
    ]
  };
  const widget = document.createElement("section");
  widget.className = "ai-assistant";
  widget.dir = rtl ? "rtl" : "ltr";
  widget.innerHTML = `
    <div class="ai-assistant-panel" hidden>
      <header class="ai-assistant-head">
        <div class="ai-assistant-brand" aria-hidden="true">
          <svg viewBox="0 0 24 24" fill="none"><path d="M12 2.8 14.2 9l6.3 2.4-6.3 2.2-2.2 6.4-2.3-6.4-6.2-2.2L9.7 9 12 2.8Z" stroke="currentColor" stroke-width="1.7" stroke-linejoin="round"/><path d="m19 15 .9 2.4 2.3.9-2.3.8L19 21.5l-.8-2.4-2.4-.8 2.4-.9L19 15Z" fill="currentColor"/></svg>
        </div>
        <div class="ai-assistant-head-copy"><strong>AidAmena AI</strong><span>Your marketplace guide, ready to help</span></div>
        <button class="ai-assistant-close" type="button" aria-label="Close chat">
          <svg viewBox="0 0 24 24" fill="none" aria-hidden="true"><path d="m6 6 12 12M18 6 6 18" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"/></svg>
        </button>
      </header>
      <div class="ai-assistant-log" role="log" aria-live="polite">
        <div class="ai-assistant-welcome">
          <div class="ai-assistant-welcome-mark" aria-hidden="true">
            <svg viewBox="0 0 24 24" fill="none"><path d="M12 3v2m0 14v2M3 12h2m14 0h2M5.64 5.64l1.42 1.42m9.88 9.88 1.42 1.42m0-12.72-1.42 1.42m-9.88 9.88-1.42 1.42" stroke="currentColor" stroke-width="1.6" stroke-linecap="round"/><circle cx="12" cy="12" r="4.2" stroke="currentColor" stroke-width="1.6"/></svg>
          </div>
          <strong>What can I help you find?</strong>
          <p>Search services, requests, artisans, and more. Ask in your own words.</p>
          <div class="ai-assistant-chips">${(promptsByRole[role] || []).map(prompt => `<button class="ai-assistant-chip" type="button" data-url="${prompt.url}">${prompt.label}</button>`).join("")}</div>
        </div>
      </div>
      <form class="ai-assistant-form">
        <textarea class="ai-assistant-input" rows="1" maxlength="800" required placeholder="What are you looking for?"></textarea>
        <button class="ai-assistant-send" type="submit" aria-label="Send message">
          <span class="ai-assistant-send-label">Send</span>
          <svg viewBox="0 0 24 24" fill="none" aria-hidden="true"><path d="m4 12 15-7-4.7 14-2.6-5-7.7-2Z" stroke="currentColor" stroke-width="1.7" stroke-linejoin="round"/><path d="m11.7 14 4.2-4.2" stroke="currentColor" stroke-width="1.7" stroke-linecap="round"/></svg>
        </button>
      </form>
      <div class="ai-assistant-footer">AI can make mistakes. Check important details in the app.</div>
    </div>
    <button class="ai-assistant-toggle" type="button" aria-expanded="false" aria-label="Open AidAmena AI chat">
      <span class="ai-assistant-speech" aria-hidden="true"><strong>Hi! I’m your AI helper.</strong><small>I’m here to help you find what you need.</small></span>
      <span class="ai-assistant-orb" aria-hidden="true">
        <svg class="ai-robot-icon" viewBox="0 0 24 24" fill="none"><path d="M12 4.5V7" stroke="currentColor" stroke-width="1.7" stroke-linecap="round"/><circle cx="12" cy="4.3" r="1.25" fill="currentColor"/><rect x="4.5" y="7.5" width="15" height="12" rx="4" stroke="currentColor" stroke-width="1.7"/><path d="M8.5 12h.01M15.5 12h.01M9 16h6" stroke="currentColor" stroke-width="2.2" stroke-linecap="round"/><path d="M2.5 11v4m19-4v4" stroke="currentColor" stroke-width="1.7" stroke-linecap="round"/></svg>
        <svg class="ai-spark-icon" viewBox="0 0 24 24" fill="none"><path d="M12 2.8 14.2 9l6.3 2.4-6.3 2.2-2.2 6.4-2.3-6.4-6.2-2.2L9.7 9 12 2.8Z" stroke="currentColor" stroke-width="1.7" stroke-linejoin="round"/><path d="m19 15 .9 2.4 2.3.9-2.3.8L19 21.5l-.8-2.4-2.4-.8 2.4-.9L19 15Z" fill="currentColor"/></svg>
      </span>
      <span class="ai-assistant-toggle-copy"><strong>Ask AidAmena AI</strong><small>Find what you need</small></span>
      <span class="ai-assistant-live" aria-hidden="true"></span>
    </button>`;
  document.body.appendChild(widget);

  const panel = widget.querySelector(".ai-assistant-panel");
  const log = widget.querySelector(".ai-assistant-log");
  const form = widget.querySelector(".ai-assistant-form");
  const input = widget.querySelector(".ai-assistant-input");
  const send = widget.querySelector(".ai-assistant-send");
  const sendLabel = widget.querySelector(".ai-assistant-send-label");
  const welcome = widget.querySelector(".ai-assistant-welcome");
  const toggle = widget.querySelector(".ai-assistant-toggle");
  const close = widget.querySelector(".ai-assistant-close");
  const history = [];

  function addMessage(text, role = "model", links = [], error = false) {
    const bubble = document.createElement("div");
    bubble.className = `ai-assistant-msg ${role}${error ? " error" : ""}`;
    bubble.textContent = text;
    log.appendChild(bubble);
    for (const item of links) {
      if (!item?.url || !item?.label) continue;
      const url = new URL(item.url, location.origin);
      if (url.origin !== location.origin || !url.pathname.startsWith("/")) continue;
      const link = document.createElement("a");
      link.className = "ai-match";
      link.href = url.pathname + url.search;
      link.textContent = `Open ${item.label}`;
      log.appendChild(link);
    }
    log.scrollTop = log.scrollHeight;
  }

  async function ask(body) {
    const response = await fetch(endpoint, {
      method: "POST", credentials: "same-origin",
      headers: { "Content-Type": "application/json", ...(token ? { RequestVerificationToken: token } : {}) },
      body: JSON.stringify(body)
    });
    const result = await response.json().catch(() => ({}));
    if (!response.ok || result.success === false) throw new Error(result.message || `Request failed (${response.status})`);
    return result;
  }

  function setOpen(open) {
    panel.hidden = !open;
    toggle.setAttribute("aria-expanded", String(open));
    if (open) input.focus();
  }

  toggle.addEventListener("click", () => {
    panel.hidden = !panel.hidden;
    setOpen(!panel.hidden);
  });
  close.addEventListener("click", () => setOpen(false));
  widget.querySelectorAll(".ai-assistant-chip").forEach(chip => chip.addEventListener("click", () => {
    const url = chip.dataset.url;
    if (url?.startsWith("/") && !url.startsWith("//")) location.assign(url);
  }));
  input.addEventListener("keydown", event => {
    if (event.key === "Enter" && !event.shiftKey) {
      event.preventDefault();
      form.requestSubmit();
    }
  });

  form.addEventListener("submit", async event => {
    event.preventDefault();
    const message = input.value.trim();
    if (!message) return;
    if (welcome) welcome.hidden = true;
    addMessage(message, "user");
    history.push({ role: "user", content: message });
    input.value = "";
    send.disabled = true;
    const previousLabel = sendLabel.textContent;
    sendLabel.textContent = "Thinking…";
    try {
      const result = await ask({ page: location.pathname, messages: history.slice(-8) });
      history.push({ role: "model", content: result.message });
      addMessage(result.message, "model", result.links || []);
    } catch (error) {
      history.pop();
      addMessage(error.message || "The assistant couldn’t reply. Please try again.", "model", [], true);
    } finally {
      send.disabled = false;
      sendLabel.textContent = previousLabel;
      input.focus();
    }
  });
})();
