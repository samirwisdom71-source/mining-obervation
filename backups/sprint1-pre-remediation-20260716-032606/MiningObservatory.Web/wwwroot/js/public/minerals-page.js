(function () {

  function syncDots(host, index, total, visible) {

    var dotsRoot = host.querySelector("[data-fmo-carousel-dots]");

    if (!dotsRoot) return;



    var pages = Math.max(1, total - visible + 1);

    if (dotsRoot.childElementCount !== pages) {

      dotsRoot.innerHTML = "";

      for (var i = 0; i < pages; i++) {

        var dot = document.createElement("span");

        dot.className = "fmo-carousel-dot" + (i === index ? " is-active" : "");

        dotsRoot.appendChild(dot);

      }

    } else {

      [...dotsRoot.children].forEach(function (dot, i) {

        dot.classList.toggle("is-active", i === index);

      });

    }

  }



  function initCarousel(host) {

    var track = host.querySelector(".fmo-carousel-track");

    var viewport = host.querySelector(".fmo-carousel-viewport");

    if (!track || !viewport) return;



    var prev = host.querySelector(".fmo-carousel-prev");

    var next = host.querySelector(".fmo-carousel-next");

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

      var items = track.children.length;

      return Math.max(0, items - visibleCount());

    }



    function stepWidth() {

      var first = track.querySelector(".fmo-carousel-item");

      if (!first) return 0;

      var gap = parseFloat(getComputedStyle(track).columnGap || getComputedStyle(track).gap || "20");

      return first.getBoundingClientRect().width + gap;

    }



    function apply() {

      var offset = stepWidth() * index;

      track.style.transform = "translateX(-" + offset + "px)";

      syncDots(host, index, track.children.length, visibleCount());

    }



    function go(delta) {

      var max = maxIndex();

      index = index + delta;

      if (index < 0) index = max;

      if (index > max) index = 0;

      apply();

    }



    function startAuto() {

      stopAuto();

      timer = window.setInterval(function () {

        go(1);

      }, interval);

    }



    function stopAuto() {

      if (timer) {

        window.clearInterval(timer);

        timer = null;

      }

    }



    if (prev) prev.addEventListener("click", function () { go(-1); startAuto(); });

    if (next) next.addEventListener("click", function () { go(1); startAuto(); });

    host.addEventListener("mouseenter", stopAuto);

    host.addEventListener("mouseleave", startAuto);

    window.addEventListener("resize", function () {

      if (index > maxIndex()) index = maxIndex();

      apply();

    });



    apply();

    startAuto();

  }



  document.querySelectorAll("[data-fmo-carousel]").forEach(initCarousel);

})();


