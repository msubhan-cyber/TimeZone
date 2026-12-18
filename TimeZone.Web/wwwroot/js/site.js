(function () {
    var root = document.documentElement;

    function applyTheme(theme) {
        root.setAttribute("data-bs-theme", theme);
        try {
            localStorage.setItem("tz-theme", theme);
        } catch (e) {
        }
    }

    document.addEventListener("click", function (event) {
        var toggle = event.target.closest("[data-tz-theme-toggle]");
        if (toggle) {
            var current = root.getAttribute("data-bs-theme") === "dark" ? "dark" : "light";
            applyTheme(current === "dark" ? "light" : "dark");
            return;
        }

        var thumb = event.target.closest("[data-tz-thumb]");
        if (thumb) {
            var main = document.getElementById("tzMainImage");
            if (main) {
                main.src = thumb.getAttribute("data-tz-thumb");
            }
            document.querySelectorAll("[data-tz-thumb]").forEach(function (t) {
                t.classList.toggle("active", t === thumb);
            });
            return;
        }

        var sidebarToggle = event.target.closest("[data-tz-sidebar-toggle]");
        if (sidebarToggle) {
            var sidebar = document.querySelector(".tz-admin-sidebar");
            var backdrop = document.querySelector(".tz-admin-backdrop");
            if (sidebar) {
                var open = !sidebar.classList.contains("open");
                sidebar.classList.toggle("open", open);
                if (backdrop) {
                    backdrop.classList.toggle("show", open);
                }
            }
        }
    });

    document.addEventListener("change", function (event) {
        var field = event.target.closest("[data-tz-autosubmit]");
        if (field && field.form) {
            field.form.submit();
        }
    });

    var quickView = document.getElementById("tzQuickView");
    if (quickView) {
        quickView.addEventListener("show.bs.modal", function (event) {
            var trigger = event.relatedTarget;
            if (!trigger) {
                return;
            }

            function data(name) {
                return trigger.getAttribute("data-qv-" + name) || "";
            }

            var image = quickView.querySelector("[data-qv='image']");
            var noImage = quickView.querySelector("[data-qv='noimage']");
            if (data("image")) {
                image.src = data("image");
                image.alt = data("name");
                image.classList.remove("d-none");
                noImage.classList.add("d-none");
            } else {
                image.classList.add("d-none");
                noImage.classList.remove("d-none");
            }

            quickView.querySelector("[data-qv='brand']").textContent = data("brand");
            quickView.querySelector("[data-qv='name']").textContent = data("name");
            quickView.querySelector("[data-qv='category']").textContent = data("category");
            quickView.querySelector("[data-qv='price']").textContent = data("price");

            var oldPrice = quickView.querySelector("[data-qv='oldprice']");
            oldPrice.textContent = data("oldprice");
            oldPrice.classList.toggle("d-none", !data("oldprice"));

            var rating = quickView.querySelector("[data-qv='rating']");
            rating.textContent = data("rating") ? "★ " + data("rating") + " / 5" : "No ratings yet";

            var inStock = data("instock") === "true";
            var stock = quickView.querySelector("[data-qv='stock']");
            stock.textContent = inStock ? "In stock" : "Out of stock";
            stock.classList.toggle("in", inStock);
            stock.classList.toggle("out", !inStock);

            quickView.querySelector("[data-qv='details']").href = data("url");

            quickView.querySelectorAll("[data-qv='productid']").forEach(function (input) {
                input.value = data("id");
            });

            var cartForm = quickView.querySelector("[data-qv='cartform']");
            if (cartForm) {
                cartForm.classList.toggle("d-none", !inStock);
            }
        });
    }
})();
