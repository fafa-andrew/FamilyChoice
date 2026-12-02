$(function () {
    const $shell = $("#cart-drawer-shell");
    if (!$shell.length) return;

    const $drawer = $("#cart-drawer");
    const $content = $("#cart-drawer-content");
    const $error = $("#cart-drawer-error");
    const $notification = $("#cart-notification");
    const $page = $("#site-content");
    const $pageCart = $page.find("main [data-cart-content]");
    const $pageContainer = $pageCart.parent();
    const $triggers = $("[data-cart-open]");
    const contentUrl = $content.attr("data-content-url");
    const stepperUrl = $content.attr("data-stepper-url");
    let $returnFocus = $triggers.first();
    let isOpen = false;
    let saving = false;
    let loadRequest = null;
    let closeTimer;
    let notificationTimer;

    function updateCount($summary) {
        const count = $summary.attr("data-cart-item-count");
        const itemLabel = count === "1" ? "item" : "items";
        $("[data-cart-count]").text(count);
        $triggers.attr("aria-label", "Basket, " + count + " " + itemLabel);
    }

    function notify(message) {
        clearTimeout(notificationTimer);
        $notification.text(message).removeClass("opacity-0");
        notificationTimer = setTimeout(function () {
            $notification.addClass("opacity-0");
        }, 4000);
    }

    function renderCart(html) {
        let $target = $content;
        if (!isOpen && $pageContainer.length) {
            $pageContainer.children("[data-cart-content]").remove();
            $pageContainer.append(html);
            $target = $pageContainer;
        } else {
            $content.html(html);
        }

        const $summary = $target.children("[data-cart-content]");
        updateCount($summary);
        if (isOpen && !$drawer.find(":focus").length) {
            $drawer.find("[data-cart-close]").trigger("focus");
        }
    }

    function refreshCart() {
        if (loadRequest) loadRequest.abort();
        $error.addClass("hidden");
        $content.attr("aria-busy", "true");

        const request = $.ajax({ url: contentUrl, dataType: "html", cache: false });
        loadRequest = request;
        request.done(renderCart).fail(function (xhr, status) {
            if (status === "abort") return;
            $error.removeClass("hidden");
            if (saving) notify("Your basket was saved, but the display couldn't refresh. Open the basket to try again.");
        }).always(function () {
            if (loadRequest === request) {
                loadRequest = null;
                $content.attr("aria-busy", "false");
            }
        });
        return request;
    }

    function replaceStepper($stepper, focusAction) {
        const productVariantId = $stepper.attr("data-cart-stepper");
        const hadFocus = $stepper.find(":focus").length > 0;

        $.ajax({ url: stepperUrl, data: { productVariantId: productVariantId }, dataType: "html", cache: false })
            .done(function (html) {
                const $replacement = $(html);
                $stepper.replaceWith($replacement);
                if (!hadFocus) return;

                const $sameButton = $replacement.find("form[action='" + focusAction + "'] button");
                const $button = $sameButton.length ? $sameButton : $replacement.find("button").first();
                $button.trigger("focus");
            });
    }

    function refreshSteppers(productVariantId, focusAction) {
        const $pageSteppers = $("[data-cart-stepper]").not("[data-cart-content] [data-cart-stepper]");
        const $steppers = productVariantId
            ? $pageSteppers.filter("[data-cart-stepper='" + productVariantId + "']")
            : $pageSteppers.filter(function () { return $(this).find("form").length > 1; });

        $steppers.each(function () {
            const $stepper = $(this);
            replaceStepper($stepper, focusAction);
        });
    }

    function openCart($trigger) {
        clearTimeout(closeTimer);
        $returnFocus = $trigger;
        isOpen = true;
        if ($pageContainer.length) {
            const $existing = $pageContainer.children("[data-cart-content]").detach();
            $content.empty().append($existing);
        }

        $shell.removeClass("invisible pointer-events-none").attr("aria-hidden", "false").prop("inert", false);
        $drawer.removeClass("translate-x-full");
        $triggers.attr("aria-expanded", "true");
        $("body").addClass("overflow-hidden");
        $drawer.find("[data-cart-close]").trigger("focus");
        $page.prop("inert", true).attr("aria-hidden", "true");
        refreshCart();
    }

    function closeCart() {
        if (!isOpen) return;
        isOpen = false;
        $drawer.addClass("translate-x-full");
        $triggers.attr("aria-expanded", "false");
        $page.prop("inert", false).removeAttr("aria-hidden");
        $("body").removeClass("overflow-hidden");
        $returnFocus.trigger("focus");
        $shell.attr("aria-hidden", "true").prop("inert", true).addClass("pointer-events-none");

        if ($pageContainer.length) {
            const $summary = $content.children("[data-cart-content]").detach();
            $pageContainer.append($summary);
        }
        closeTimer = setTimeout(function () {
            $shell.addClass("invisible");
        }, 300);
    }

    $triggers.on("click", function (event) {
        event.preventDefault();
        const $trigger = $(this);
        openCart($trigger);
    });
    $shell.on("click", "[data-cart-close]", closeCart);
    $shell.on("click", "[data-cart-retry]", refreshCart);

    $drawer.on("keydown", function (event) {
        if (event.key === "Escape") {
            event.preventDefault();
            closeCart();
        }
        if (event.key !== "Tab") return;

        const $focusable = $drawer.find("a[href], button, input, select, textarea, [tabindex]")
            .filter(":visible").not(":disabled, [tabindex='-1']");
        const $first = $focusable.first();
        const $last = $focusable.last();
        const $focused = $drawer.find(":focus");
        if (!$focusable.length) {
            event.preventDefault();
            $drawer.trigger("focus");
        } else if (event.shiftKey && ($focused.is($first) || !$focused.length)) {
            event.preventDefault();
            $last.trigger("focus");
        } else if (!event.shiftKey && ($focused.is($last) || !$focused.length)) {
            event.preventDefault();
            $first.trigger("focus");
        }
    });

    $("body").on("submit", "[data-cart-form]", function (event) {
        event.preventDefault();
        if (saving) return;

        const $form = $(this);
        const actionUrl = $form.attr("action");
        const formData = $form.serialize();
        const productVariantId = $form.find("[name='ProductVariantId']").val();
        const isDrawerStepper = $form.closest("#cart-drawer [data-cart-stepper]").length > 0;
        const $buttons = $("[data-cart-form] button[type='submit']");
        saving = true;
        if (loadRequest) loadRequest.abort();
        $buttons.prop("disabled", true);
        $form.attr("aria-busy", "true");

        $.ajax({ url: actionUrl, method: "POST", data: formData, dataType: "json" })
            .then(function (response) {
                if (!isDrawerStepper) notify(response.message);
                refreshSteppers(productVariantId, actionUrl);
                return refreshCart();
            }, function (xhr) {
                const message = xhr.responseJSON?.message || "We couldn't update your basket. Please try again.";
                notify(message);
            }).always(function () {
                saving = false;
                $buttons.prop("disabled", false);
                $form.removeAttr("aria-busy");
            });
    });

    if ($pageCart.length) updateCount($pageCart);
    else refreshCart();
});
