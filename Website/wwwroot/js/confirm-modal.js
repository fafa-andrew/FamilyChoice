
$(document).ready(function () {
    $(".action").click(function () {
        const dataActionUrl = $(this).attr("data-action-url");
        const dataConfirmForm = $(this).attr("data-confirm-form");
        const dataConfirmMessage = $(this).attr("data-confirm-message");
        const dataConfirmIcon = $(this).attr("data-confirm-icon");
        const dataConfirmHeaderColor = $(this).attr("data-confirm-header-color");

        $("#confirm-message").html(dataConfirmMessage);
        $("#confirm-icon").removeClass().addClass(dataConfirmIcon);
        $("#confirm-header-color").attr("class", "card-header").addClass(dataConfirmHeaderColor);
        $("#confirm-button").attr("action-url", dataActionUrl || "");
        $("#confirm-button").attr("confirm-form", dataConfirmForm || "");
    });

    $("#confirm-button").click(function () {
        const formId = $(this).attr("confirm-form");
        if (formId) {
            document.getElementById(formId).submit();
            return;
        }
        window.location.href = $(this).attr("action-url");
    });
})