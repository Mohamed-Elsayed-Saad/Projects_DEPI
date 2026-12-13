(() => {
  const selectors = [
    ".page-head",
    ".eyebrow",
    "main .card",
    "main .panel",
    "main .live-card",
    "main .req-card",
    "main .job-card",
    "main .table-card",
    "main > section",
    ".auth-card"
  ].join(",");
  const duration = 800;
  const stagger = 60;

  function getMotionItems(root = document) {
    const found = [];
    if (root instanceof Element && root.matches(selectors)) found.push(root);
    if (root.querySelectorAll) found.push(...root.querySelectorAll(selectors));

    const unique = [...new Set(found)];
    const candidates = unique.filter(item =>
      !item.matches("main > section") || !item.querySelector(".card, .panel, .live-card, .req-card, .job-card, .table-card")
    );
    const candidateSet = new Set(candidates);
    return candidates.filter(item => {
      if (item.dataset.motionPlayed || item.closest("[data-motion-exclude], .modal, dialog")) return false;
      for (let parent = item.parentElement; parent; parent = parent.parentElement) {
        if (candidateSet.has(parent)) return false;
      }
      return item.getClientRects().length > 0;
    });
  }

  function animateNumber(element, finalText, startAt, length = 1100) {
    const text = String(finalText);
    const match = text.match(/^(\D*)([\d,]+)(.*)$/);
    if (!match) return;

    const [, prefix, numberText, suffix] = match;
    const target = Number(numberText.replace(/,/g, ""));
    if (!Number.isFinite(target)) return;
    const commaFormat = numberText.includes(",");
    element.textContent = `${prefix}0${suffix}`;

    const tick = now => {
      const wait = Math.max(0, startAt - now);
      if (wait > 0) {
        requestAnimationFrame(tick);
        return;
      }
      const progress = Math.min((now - startAt) / length, 1);
      const eased = 1 - Math.pow(1 - progress, 3);
      const value = Math.round(target * eased);
      element.textContent = `${prefix}${commaFormat ? value.toLocaleString("en-US") : value}${suffix}`;
      if (progress < 1) requestAnimationFrame(tick);
      else element.textContent = text;
    };

    requestAnimationFrame(tick);
  }

  function animateKpis(card, startAt) {
    card.querySelectorAll(".kpi-value").forEach(value => {
      const walker = document.createTreeWalker(value, NodeFilter.SHOW_TEXT);
      while (walker.nextNode()) {
        const node = walker.currentNode;
        if (!/\d/.test(node.data)) continue;
        const original = node.data;
        const span = document.createElement("span");
        span.textContent = original;
        node.replaceWith(span);
        animateNumber(span, original.trim(), startAt, 1150);
        break;
      }
    });
  }

  function animateOverviewCharts(card, startAt) {
    const bars = [...card.querySelectorAll(".bars .bar")];
    for (const bar of bars) {
      const targetHeight = bar.style.height || `${bar.getAttribute("data-height") || 0}%`;
      bar.dataset.motionHeight = targetHeight;
      bar.style.height = "0%";
      bar.style.transition = `height ${duration}ms cubic-bezier(0.16, 1, 0.3, 1)`;
      const barIndex = bars.indexOf(bar);
      const barStart = startAt + barIndex * 60;
      const revealBar = now => {
        if (now < barStart) return requestAnimationFrame(revealBar);
        requestAnimationFrame(() => { bar.style.height = targetHeight; });
      };
      requestAnimationFrame(revealBar);
    }

    const donut = card.querySelector(".donut");
    if (!donut) return;
    const finalStops = [60, 78, 87, 94, 100];
    const variableNames = ["--donut-done", "--donut-running", "--donut-offers", "--donut-payment", "--donut-canceled"];
    const setProgress = progress => finalStops.forEach((stop, index) => {
      donut.style.setProperty(variableNames[index], `${stop * progress}%`);
    });
    setProgress(0);
    donut.style.setProperty("--donut-rotation", "0deg");

    const centerValue = donut.querySelector(".donut-center strong");
    if (centerValue) animateNumber(centerValue, centerValue.textContent.trim(), startAt, 1300);
    donut.querySelectorAll(".legend-row").forEach(row => {
      const count = row.querySelector(".lg-count");
      const percentage = row.querySelector(".lg-pct");
      if (count) animateNumber(count, count.textContent.trim(), startAt, 1200);
      if (percentage) animateNumber(percentage, percentage.textContent.trim(), startAt, 1200);
    });

    const ringStart = startAt;
    const rotateAndFill = now => {
      if (now < ringStart) return requestAnimationFrame(rotateAndFill);
      const progress = Math.min((now - ringStart) / 1300, 1);
      const eased = 1 - Math.pow(1 - progress, 3);
      setProgress(eased);
      donut.style.setProperty("--donut-rotation", `${360 * eased}deg`);
      if (progress < 1) requestAnimationFrame(rotateAndFill);
      else {
        setProgress(1);
        donut.style.setProperty("--donut-rotation", "360deg");
      }
    };
    requestAnimationFrame(rotateAndFill);
  }

  function animateItem(item, index) {
    item.dataset.motionPlayed = "true";
    const startAt = performance.now() + Math.min(index * stagger, 600);
    item.style.willChange = "opacity, transform";
    item.style.opacity = "0";
    item.style.transform = "translate3d(0, 26px, 0) scale(.985)";

    const kpi = item.matches(".kpi") ? item : null;
    if (kpi) animateKpis(kpi, startAt);
    animateOverviewCharts(item, startAt + 80);

    const frame = now => {
      if (now < startAt) return requestAnimationFrame(frame);
      const progress = Math.min((now - startAt) / duration, 1);
      const eased = progress === 1 ? 1 : 1 - Math.pow(2, -10 * progress);
      item.style.opacity = String(eased);
      item.style.transform = `translate3d(0, ${26 * (1 - eased)}px, 0) scale(${0.985 + 0.015 * eased})`;
      if (progress < 1) return requestAnimationFrame(frame);
      item.style.removeProperty("opacity");
      item.style.removeProperty("transform");
      item.style.removeProperty("will-change");
    };
    requestAnimationFrame(frame);
  }

  function animateItems(root = document) {
    getMotionItems(root).forEach(animateItem);
  }

  const observer = new MutationObserver(records => {
    for (const record of records) {
      for (const node of record.addedNodes) {
        if (node.nodeType === Node.ELEMENT_NODE) animateItems(node);
      }
    }
  });

  function start() {
    animateItems();
    observer.observe(document.body, { childList: true, subtree: true });
  }

  if (document.readyState === "loading") document.addEventListener("DOMContentLoaded", start, { once: true });
  else start();
})();
