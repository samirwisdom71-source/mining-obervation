(function () {
  "use strict";

  document.documentElement.classList.add("js-enhanced");

  function initInquiryDrawer() {
    var wrap = document.querySelector(".fmo-inquiry-drawer-wrap");
    if (!wrap) return;
    var tab = wrap.querySelector(".fmo-inquiry-tab");
    if (tab) {
      tab.addEventListener("click", function () {
        wrap.classList.add("is-open");
      });
    }
    document.addEventListener("click", function (e) {
      if (!wrap.classList.contains("is-open")) return;
      if (!wrap.contains(e.target)) wrap.classList.remove("is-open");
    });
  }

  function initScrollAnimations() {
    var items = document.querySelectorAll(".animate-on-scroll");
    if (!items.length || !("IntersectionObserver" in window)) {
      items.forEach(function (el) {
        el.classList.add("is-visible");
      });
      return;
    }
    var observer = new IntersectionObserver(
      function (entries) {
        entries.forEach(function (entry) {
          if (entry.isIntersecting) {
            entry.target.classList.add("is-visible");
            observer.unobserve(entry.target);
          }
        });
      },
      { threshold: 0.12, rootMargin: "0px 0px -40px 0px" }
    );
    items.forEach(function (el) {
      observer.observe(el);
    });
  }

  function initHeroVideoFallback() {
    var video = document.querySelector(".fmo-hero-fullscreen .fmo-hero-video");
    if (!video) return;

    function showFallback() {
      video.style.display = "none";
      var fallback = video.parentElement.querySelector(".fmo-hero-fallback");
      if (fallback) fallback.style.display = "block";
    }

    video.addEventListener("error", showFallback);

    video.addEventListener("loadeddata", function () {
      var playPromise = video.play();
      if (playPromise && typeof playPromise.catch === "function") {
        playPromise.catch(function () {
          /* autoplay blocked or stream issue */
        });
      }
    });

    if (video.readyState >= 2) {
      video.play().catch(function () {});
    }
  }

  document.addEventListener("DOMContentLoaded", function () {
    initInquiryDrawer();
    initScrollAnimations();
    initHeroVideoFallback();
  });
})();
