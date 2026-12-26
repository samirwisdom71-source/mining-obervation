(function () {
  "use strict";

  /**
   * Shared public-site widgets. Each initializer is isolated so one failure
   * does not prevent the rest of the page from working.
   */
  var FmoPublicWidgets = {
    safe: function (name, fn) {
      try {
        fn();
      } catch (err) {
        if (typeof console !== "undefined" && console.warn) {
          console.warn("[fmo-widgets] " + name + " failed:", err);
        }
      }
    },

    initBootstrapTabs: function () {
      if (typeof window.bootstrap === "undefined" || !window.bootstrap.Tab) return;
      document.querySelectorAll('[data-bs-toggle="tab"], [data-bs-toggle="pill"], [data-bs-toggle="list"]').forEach(function (el) {
        if (!el.getAttribute("role")) el.setAttribute("role", "tab");
        el.addEventListener("shown.bs.tab", function () {
          document.querySelectorAll(el.getAttribute("data-bs-target") || el.getAttribute("href") || "").forEach(function () {});
        });
      });
    },

    initInquiryDrawer: function () {
      var wrap = document.querySelector(".fmo-inquiry-drawer-wrap");
      if (!wrap) return;
      var tab = wrap.querySelector(".fmo-inquiry-tab");
      var panel = wrap.querySelector(".fmo-inquiry-panel");
      if (!tab || !panel) return;

      tab.setAttribute("type", "button");
      tab.setAttribute("aria-expanded", "false");
      if (!panel.id) panel.id = "fmo-inquiry-panel";
      tab.setAttribute("aria-controls", panel.id);
      panel.setAttribute("role", "region");

      function setOpen(open) {
        wrap.classList.toggle("is-open", open);
        tab.setAttribute("aria-expanded", open ? "true" : "false");
      }

      tab.addEventListener("click", function (e) {
        e.stopPropagation();
        setOpen(!wrap.classList.contains("is-open"));
      });

      tab.addEventListener("keydown", function (e) {
        if (e.key === "Enter" || e.key === " ") {
          e.preventDefault();
          setOpen(!wrap.classList.contains("is-open"));
        } else if (e.key === "Escape") {
          setOpen(false);
        }
      });

      document.addEventListener("click", function (e) {
        if (!wrap.classList.contains("is-open")) return;
        if (!wrap.contains(e.target)) setOpen(false);
      });

      document.addEventListener("keydown", function (e) {
        if (e.key === "Escape") setOpen(false);
      });
    },

    initCarousel: function (host) {
      var track = host.querySelector(".fmo-carousel-track");
      var viewport = host.querySelector(".fmo-carousel-viewport");
      if (!track || !viewport) return;

      var prev = host.querySelector(".fmo-carousel-prev");
      var next = host.querySelector(".fmo-carousel-next");
      var dotsRoot = host.querySelector("[data-fmo-carousel-dots]");
      var interval = parseInt(host.getAttribute("data-interval") || "3000", 10);
      var index = 0;
      var timer = null;

      function visibleCount() {
        var w = window.innerWidth;
        if (w < 768) return 1;
        if (w < 992) return 2;
        return 3;
      }

      function maxIndex() {
        return Math.max(0, track.children.length - visibleCount());
      }

      function stepWidth() {
        var first = track.querySelector(".fmo-carousel-item");
        if (!first) return 0;
        var gap = parseFloat(getComputedStyle(track).columnGap || getComputedStyle(track).gap || "20") || 20;
        return first.getBoundingClientRect().width + gap;
      }

      function syncDots() {
        if (!dotsRoot) return;
        var pages = Math.max(1, maxIndex() + 1);
        if (dotsRoot.childElementCount !== pages) {
          dotsRoot.innerHTML = "";
          for (var i = 0; i < pages; i++) {
            var btn = document.createElement("button");
            btn.type = "button";
            btn.className = "fmo-carousel-dot" + (i === index ? " is-active" : "");
            btn.setAttribute("aria-label", "Slide " + (i + 1));
            (function (page) {
              btn.addEventListener("click", function () {
                index = page;
                go();
              });
            })(i);
            dotsRoot.appendChild(btn);
          }
        } else {
          Array.prototype.forEach.call(dotsRoot.children, function (dot, i) {
            dot.classList.toggle("is-active", i === index);
          });
        }
      }

      function go() {
        index = Math.max(0, Math.min(index, maxIndex()));
        track.style.transform = "translateX(" + -(index * stepWidth()) + "px)";
        syncDots();
      }

      function start() {
        stop();
        if (interval <= 0 || maxIndex() <= 0) return;
        timer = window.setInterval(function () {
          index = index >= maxIndex() ? 0 : index + 1;
          go();
        }, interval);
      }

      function stop() {
        if (timer) window.clearInterval(timer);
        timer = null;
      }

      if (prev) {
        prev.addEventListener("click", function () {
          index = index <= 0 ? maxIndex() : index - 1;
          go();
          start();
        });
      }
      if (next) {
        next.addEventListener("click", function () {
          index = index >= maxIndex() ? 0 : index + 1;
          go();
          start();
        });
      }

      host.addEventListener("mouseenter", stop);
      host.addEventListener("mouseleave", start);
      host.addEventListener("focusin", stop);
      host.addEventListener("focusout", start);
      window.addEventListener("resize", function () {
        go();
      }, { passive: true });

      host.setAttribute("role", "region");
      host.setAttribute("data-fmo-carousel-ready", "1");
      go();
      start();
    },

    initCarousels: function () {
      document.querySelectorAll("[data-fmo-carousel]:not([data-fmo-carousel-ready])").forEach(function (host) {
        FmoPublicWidgets.safe("carousel", function () {
          FmoPublicWidgets.initCarousel(host);
        });
      });
    },

    initScrollAnimations: function () {
      var items = document.querySelectorAll(".animate-on-scroll");
      if (!items.length) return;
      if (!("IntersectionObserver" in window)) {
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
    },

    initHeroVideoFallback: function () {
      var video = document.querySelector(".fmo-hero-fullscreen .fmo-hero-video");
      if (!video) return;

      function showFallback() {
        video.style.display = "none";
        var fallback = video.parentElement && video.parentElement.querySelector(".fmo-hero-fallback");
        if (fallback) fallback.style.display = "block";
      }

      video.addEventListener("error", showFallback);
      video.addEventListener("loadeddata", function () {
        var playPromise = video.play();
        if (playPromise && typeof playPromise.catch === "function") {
          playPromise.catch(function () {});
        }
      });
      if (video.readyState >= 2) {
        video.play().catch(function () {});
      }
    },

    boot: function () {
      FmoPublicWidgets.safe("bootstrap-tabs", FmoPublicWidgets.initBootstrapTabs);
      FmoPublicWidgets.safe("inquiry-drawer", FmoPublicWidgets.initInquiryDrawer);
      FmoPublicWidgets.safe("carousels", FmoPublicWidgets.initCarousels);
      FmoPublicWidgets.safe("scroll-animations", FmoPublicWidgets.initScrollAnimations);
      FmoPublicWidgets.safe("hero-video", FmoPublicWidgets.initHeroVideoFallback);
    }
  };

  window.FmoPublicWidgets = FmoPublicWidgets;

  if (document.readyState === "loading") {
    document.addEventListener("DOMContentLoaded", FmoPublicWidgets.boot);
  } else {
    FmoPublicWidgets.boot();
  }
})();
