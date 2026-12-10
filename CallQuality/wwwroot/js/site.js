window.AppLoader = {
    show: function (text) {
        const loader = document.getElementById("globalLoader");
        if (!loader) return;

        const textElement = loader.querySelector(".global-loader-text");

        if (textElement) {
            textElement.textContent = text || "Loading...";
        }

        loader.classList.remove("d-none");
    },

    hide: function () {
        const loader = document.getElementById("globalLoader");
        if (!loader) return;

        loader.classList.add("d-none");
    }
};

document.addEventListener("DOMContentLoaded", function () {
    document.querySelectorAll(".js-show-loader").forEach(function (element) {
        element.addEventListener("click", function () {
            const text = element.dataset.loaderText || "Loading...";
            AppLoader.show(text);
        });
    });

    document.querySelectorAll("form.js-loader-form").forEach(function (form) {
        form.addEventListener("submit", function () {
            const text = form.dataset.loaderText || "Loading...";
            AppLoader.show(text);
        });
    });
});

window.addEventListener("pageshow", function () {
    AppLoader.hide();
});
(function () {
    const tracker = document.querySelector('[data-header-kpi-url]');
    if (!tracker) return;

    let refreshing = false;

    async function refreshTracker() {
        if (document.hidden || refreshing) return;

        refreshing = true;
        try {
            const response = await fetch(tracker.dataset.headerKpiUrl, { cache: 'no-store' });
            if (response.redirected || response.status === 401 || response.status === 403) {
                tracker.replaceChildren();
                window.clearInterval(refreshInterval);
                document.removeEventListener('visibilitychange', refreshTracker);
                return;
            }

            if (response.ok) {
                tracker.innerHTML = await response.text();
            }
        } catch {
            // Keep the current counts and retry at the next refresh.
        } finally {
            refreshing = false;
        }
    }

    const refreshInterval = window.setInterval(refreshTracker, 15000);
    document.addEventListener('visibilitychange', refreshTracker);
})();
