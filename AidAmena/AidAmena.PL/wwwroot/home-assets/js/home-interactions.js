(() => {
  const navWrap = document.querySelector('.pubnav-wrap');
  const menuButton = document.querySelector('.menu-toggle');
  if (navWrap && menuButton) {
    menuButton.addEventListener('click', () => {
      const isOpen = menuButton.getAttribute('aria-expanded') === 'true';
      menuButton.setAttribute('aria-expanded', String(!isOpen));
      menuButton.setAttribute('aria-label', isOpen ? 'Open navigation' : 'Close navigation');
      navWrap.classList.toggle('nav-open', !isOpen);
    });
    navWrap.querySelectorAll('.links a').forEach(link => link.addEventListener('click', () => {
      navWrap.classList.remove('nav-open');
      menuButton.setAttribute('aria-expanded', 'false');
    }));
  }

  const form = document.querySelector('[data-home-search]');
  if (form) {
    const feedback = document.createElement('p');
    feedback.className = 'home-feedback';
    feedback.setAttribute('role', 'status');
    feedback.setAttribute('aria-live', 'polite');
    form.insertAdjacentElement('afterend', feedback);

    const setFeedback = (en, ar) => {
      const arabic = document.documentElement.lang === 'ar';
      feedback.textContent = arabic ? ar : en;
      feedback.classList.add('is-visible');
    };

    form.addEventListener('submit', event => {
      event.preventDefault();
      const query = (form.querySelector('[name="query"]')?.value || '').trim().toLocaleLowerCase();
      const selection = (form.querySelector('[name="category"]')?.value || '').toLocaleLowerCase();
      const cards = [...document.querySelectorAll('.cat-card[data-search-term]')];
      const chosen = cards.find(card => {
        const terms = [card.dataset.searchTerm, card.dataset.searchEn, card.dataset.searchAr].map(value => (value || '').toLocaleLowerCase());
        return (selection && terms.some(term => term.includes(selection) || selection.includes(term))) ||
          (query && terms.some(term => term.includes(query) || query.includes(term)));
      });
      cards.forEach(card => card.classList.toggle('is-highlighted', card === chosen));
      if (chosen) {
        chosen.scrollIntoView({ behavior: matchMedia('(prefers-reduced-motion: reduce)').matches ? 'auto' : 'smooth', block: 'center' });
        setFeedback('This service category is ready to explore. Customer booking pages are coming next.', 'التصنيف ده جاهز للاستعراض، وصفحات حجز العميل هنضيفها بعدين.');
      } else {
        document.querySelector('#categories')?.scrollIntoView({ behavior: 'smooth', block: 'start' });
        setFeedback('Choose a service category to get started.', 'اختار نوع الخدمة عشان تبدأ.');
      }
    });
  }

  document.querySelectorAll('[data-profile-preview]').forEach(link => link.addEventListener('click', event => {
    event.preventDefault();
    const arabic = document.documentElement.lang === 'ar';
    let feedback = document.querySelector('.artisan-feedback');
    if (!feedback) {
      feedback = document.createElement('p');
      feedback.className = 'home-feedback artisan-feedback is-visible';
      feedback.setAttribute('role', 'status');
      feedback.setAttribute('aria-live', 'polite');
      document.querySelector('#artisans .sec-head')?.append(feedback);
    }
    if (feedback) {
      feedback.textContent = arabic ? 'صفحات الملفات الشخصية للحرفيين هتتوصل قريبًا.' : 'Artisan profile pages will be connected soon.';
      feedback.classList.add('is-visible');
    }
  }));
})();
