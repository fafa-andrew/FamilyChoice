$(document).ready(function () {
    const $form = $("#bulk-status-form");
    const $rows = $(".bulk-select");
    const $selectAll = $("#bulk-select-all");
    const $actions = $(".bulk-action");

    const updateSelection = () => {
        const count = $rows.filter(":checked").length;
        const noun = count === 1 ? $form.data("singular") : $form.data("plural");

        $("#bulk-selected-count").text(`${count} selected`);
        $actions.prop("disabled", count === 0);
        $actions.each(function () {
            const verb = $(this).data("verb") || ($(this).data("activate") ? "Activate" : "Deactivate");
            $(this).attr("data-confirm-message", `${verb} ${count} ${noun}?`);
        });

        $selectAll.prop("checked", count > 0 && count === $rows.length);
        $selectAll.prop("indeterminate", count > 0 && count < $rows.length);
    };

    $selectAll.on("change", function () {
        $rows.prop("checked", this.checked);
        updateSelection();
    });

    $rows.on("change", updateSelection);

    $actions.on("click", function () {
        $("#bulk-activate").val($(this).data("activate"));
    });

    updateSelection();
});
