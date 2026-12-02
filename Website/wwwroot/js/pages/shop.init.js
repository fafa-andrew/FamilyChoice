$(function () {
    const $results = $("#shop-results");
    if (!$results.length) return;

    const resultsUrl = $results.attr("data-results-url");
    const $form = $("[data-shop-form]");
    const $search = $("#shop-search");
    const $categoryInput = $form.find("input[name='category']");
    const activeClasses = "bg-green text-white border-green";
    const inactiveClasses = "bg-card border-line hover:border-green";
    let state = { search: ($search.val() || "").trim(), category: $categoryInput.val() || "" };
    let request = null;

    function buildUrl(search, category) {
        const params = new URLSearchParams();
        if (search) params.set("search", search);
        if (category) params.set("category", category);
        const query = params.toString();
        return window.location.pathname + (query ? "?" + query : "") + "#shop";
    }

    function markCategory(category) {
        $("[data-shop-category]").each(function () {
            const $link = $(this);
            const isSelected = ($link.attr("data-shop-category") || "") === category;
            $link.toggleClass(activeClasses, isSelected).toggleClass(inactiveClasses, !isSelected);
            if (isSelected) $link.attr("aria-current", "page");
            else $link.removeAttr("aria-current");
        });
    }

    function keepResultsInView() {
        const top = $results[0].getBoundingClientRect().top;
        if (top < 0) document.getElementById("shop").scrollIntoView({ block: "start" });
    }

    function load(search, category, historyMode) {
        if (request) request.abort();
        markCategory(category);
        $categoryInput.val(category);
        $results.attr("aria-busy", "true").addClass("opacity-60");

        const current = $.ajax({ url: resultsUrl, data: { search: search, category: category }, dataType: "html", cache: false });
        request = current;
        current.done(function (html) {
            $results.html(html);
            state = { search: search, category: category };
            const url = buildUrl(search, category);
            if (historyMode === "push") history.pushState(state, "", url);
            else if (historyMode === "replace") history.replaceState(state, "", url);
            keepResultsInView();
        }).fail(function (xhr, status) {
            if (status === "abort") return;
            window.location.href = buildUrl(search, category);
        }).always(function () {
            if (request !== current) return;
            request = null;
            $results.attr("aria-busy", "false").removeClass("opacity-60");
        });
    }

    function isPlainClick(event) {
        return event.button === 0 && !event.metaKey && !event.ctrlKey && !event.shiftKey && !event.altKey;
    }

    $(document).on("click", "[data-shop-category]", function (event) {
        if (!isPlainClick(event)) return;
        event.preventDefault();
        const category = $(this).attr("data-shop-category") || "";
        if (category === state.category) return;
        load(state.search, category, "push");
    });

    $(document).on("click", "[data-shop-clear]", function (event) {
        if (!isPlainClick(event)) return;
        event.preventDefault();
        $search.val("");
        load("", "", "push");
    });

    $form.on("submit", function (event) {
        event.preventDefault();
        const search = ($search.val() || "").trim();
        if (search === state.search) return;
        load(search, state.category, "push");
    });

    window.addEventListener("popstate", function () {
        const params = new URLSearchParams(window.location.search);
        const search = params.get("search") || "";
        const category = params.get("category") || "";
        $search.val(search);
        load(search, category, null);
    });

    history.replaceState(state, "", window.location.href);
});
