(() => {
  const videos = document.querySelectorAll('.auth-panel video');
  if (!videos.length) return;

  videos.forEach((video) => {
    video.muted = true;
    video.defaultMuted = true;
    video.autoplay = true;
    video.loop = true;
    video.playsInline = true;

    const startPlayback = () => {
      if (document.hidden || !video.paused) return;
      const playback = video.play();
      if (playback && typeof playback.catch === 'function') playback.catch(() => {});
    };

    let lastTime = video.currentTime;
    let lastAdvanceAt = Date.now();

    video.addEventListener('loadeddata', startPlayback, { once: true });
    video.addEventListener('canplay', startPlayback);
    video.addEventListener('ended', () => {
      video.currentTime = 0;
      startPlayback();
    });
    document.addEventListener('visibilitychange', startPlayback);
    document.addEventListener('pointerdown', startPlayback, { once: true, passive: true });
    document.addEventListener('keydown', startPlayback, { once: true });

    window.setInterval(() => {
      if (document.hidden || video.readyState < HTMLMediaElement.HAVE_CURRENT_DATA) return;
      if (video.paused) {
        startPlayback();
        return;
      }

      const now = video.currentTime;
      if (now > lastTime + 0.05 || now < lastTime - 0.05) {
        lastTime = now;
        lastAdvanceAt = Date.now();
      } else if (Date.now() - lastAdvanceAt > 3500) {
        video.currentTime = 0;
        lastTime = 0;
        lastAdvanceAt = Date.now();
        startPlayback();
      }
    }, 1000);

    startPlayback();
  });
})();
