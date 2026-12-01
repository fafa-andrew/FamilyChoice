!function ($) {
    "use strict";

    var DashboardChart = function () {};

    DashboardChart.prototype.formatCedis = function (value, decimals) {
        return "GHS " + Number(value).toLocaleString("en-GH", {
            minimumFractionDigits: decimals,
            maximumFractionDigits: decimals
        });
    };

    DashboardChart.prototype.init = function () {
        var self = this;
        var $chart = $("#money-received-chart");
        if (!$chart.length) return;

        c3.generate({
            bindto: "#money-received-chart",
            size: { height: $chart.data("height") || 260 },
            data: {
                columns: [["Received"].concat($chart.data("amounts"))],
                type: "area-spline",
                colors: { "Received": "#1baf7a" }
            },
            point: { r: 3 },
            axis: {
                x: { type: "category", categories: $chart.data("labels"), tick: { multiline: false, culling: { max: 7 } } },
                y: { min: 0, padding: { bottom: 0 }, tick: { format: function (d) { return self.formatCedis(d, 0); } } }
            },
            tooltip: { format: { value: function (value) { return self.formatCedis(value, 2); } } },
            grid: { y: { show: true } },
            legend: { show: false }
        });
    };

    $.DashboardChart = new DashboardChart();
    $.DashboardChart.Constructor = DashboardChart;
}(window.jQuery),
function ($) {
    "use strict";
    $.DashboardChart.init();
}(window.jQuery);
