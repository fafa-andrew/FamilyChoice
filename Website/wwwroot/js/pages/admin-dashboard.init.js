!function ($) {
    "use strict";

    var AdminDashboard = function () {};

    AdminDashboard.prototype.init = function () {
        var $chart = $("#new-jobs-per-day-chart");
        if (!$chart.length) return;

        c3.generate({
            bindto: "#new-jobs-per-day-chart",
            size: { height: $chart.data("height") || 240 },
            data: {
                columns: [["New jobs"].concat($chart.data("counts"))],
                type: "bar",
                colors: { "New jobs": "#348cd4" }
            },
            bar: { width: { ratio: 0.6 } },
            axis: {
                x: { type: "category", categories: $chart.data("labels"), tick: { multiline: false, culling: { max: $chart.data("ticks") || 10 } } },
                y: { min: 0, padding: { bottom: 0 }, tick: { format: function (d) { return Number.isInteger(d) ? d : ""; } } }
            },
            grid: { y: { show: true } },
            legend: { show: false }
        });
    };

    $.AdminDashboard = new AdminDashboard();
    $.AdminDashboard.Constructor = AdminDashboard;
}(window.jQuery),
function ($) {
    "use strict";
    $.AdminDashboard.init();
}(window.jQuery);
