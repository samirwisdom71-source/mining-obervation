(function () {
  "use strict";

  function initMobileNav() {
    var collapse = document.getElementById("mainNav");
    var toggler = document.querySelector(".fmo-nav-toggle");
    if (!collapse || !toggler) return;

    var backdrop = document.createElement("div");
    backdrop.className = "fmo-mobile-nav-backdrop";
    backdrop.setAttribute("aria-hidden", "true");
    document.body.appendChild(backdrop);

    function close() {
      collapse.classList.remove("show");
      toggler.classList.remove("is-open");
      toggler.setAttribute("aria-expanded", "false");
      backdrop.classList.remove("is-open");
    }

    function open() {
      collapse.classList.add("show");
      toggler.classList.add("is-open");
      toggler.setAttribute("aria-expanded", "true");
      backdrop.classList.add("is-open");
    }

    toggler.addEventListener("click", function () {
      if (collapse.classList.contains("show")) close();
      else open();
    });

    backdrop.addEventListener("click", close);

    collapse.querySelectorAll(".nav-link").forEach(function (link) {
      link.addEventListener("click", function () {
        if (window.innerWidth < 992) close();
      });
    });

    window.addEventListener("resize", function () {
      if (window.innerWidth >= 992) close();
    });
  }

  document.addEventListener("DOMContentLoaded", initMobileNav);
})();
