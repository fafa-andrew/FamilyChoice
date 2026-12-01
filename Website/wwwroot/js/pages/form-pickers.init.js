$(document).ready(function() {
    $("#timepicker").timepicker({
        defaultTIme: !1,
        icons: {
            up: "fa fa-angle-up",
            down: "fa fa-angle-down"
        }
    }), $("#timepicker2").timepicker({
        showMeridian: !1,
        icons: {
            up: "fa fa-angle-up",
            down: "fa fa-angle-down"
        }
    }), $("#timepicker3").timepicker({
        minuteStep: 15,
        icons: {
            up: "fa fa-angle-up",
            down: "fa fa-angle-down"
        }
    }), $(".colorpicker-default").colorpicker({
        format: "hex"
    }), $(".colorpicker-rgba").colorpicker(), $(".clockpicker").clockpicker({
        donetext: "Done"
    }), $("#single-input").clockpicker({
        placement: "bottom",
        align: "left",
        autoclose: !0,
        default: "now"
    }), $("#check-minutes").click(function(e) {
        e.stopPropagation(), $("#single-input").clockpicker("show").clockpicker("toggleView", "minutes")
    }), $(".input-daterange-datepicker").daterangepicker({
        buttonClasses: ["btn", "btn-sm"],
        applyClass: "btn-success",
        cancelClass: "btn-secondary"
    }), $(".input-daterange-timepicker").daterangepicker({
        timePicker: !0,
        timePickerIncrement: 30,
        locale: {
            format: "DD/MM/YYYY h:mm A"
        },
        buttonClasses: ["btn", "btn-sm"],
        applyClass: "btn-success",
        cancelClass: "btn-secondary"
    }), $(".input-limit-datepicker").daterangepicker({
        format: "DD/MM/YYYY",
        minDate: "01/06/2021",
        maxDate: "30/06/2021",
        buttonClasses: ["btn", "btn-sm"],
        applyClass: "btn-success",
        cancelClass: "btn-secondary",
        dateLimit: {
            days: 6
        }
    }), $("#reportrange span").html(moment().subtract(89, "days").format("DD MMMM, YYYY") + " - " + moment().format("DD MMMM, YYYY")), $("#reportrange").daterangepicker({
        format: "DD/MM/YYYY",
        startDate: moment().subtract(29, "days"),
        endDate: moment(),
        minDate: "01/01/2020",
        maxDate: "31/12/2030",
        maxSpan: {
            "days": 365
        },
        dateLimit: {
            days: 120
        },
        showDropdowns: !0,
        showWeekNumbers: !0,
        timePicker: !1,
        timePickerIncrement: 1,
        timePicker12Hour: !0,
        ranges: {
            Today: [moment(), moment()],
            Yesterday: [moment().subtract(1, "days"), moment().subtract(1, "days")],
            "Last 7 Days": [moment().subtract(6, "days"), moment()],
            "Last 30 Days": [moment().subtract(29, "days"), moment()],
            "This Month": [moment().startOf("month"), moment().endOf("month")],
            "Last Month": [moment().subtract(1, "month").startOf("month"), moment().subtract(1, "month").endOf("month")]
        },
        opens: "left",
        drops: "down",
        buttonClasses: ["btn", "btn-sm"],
        applyClass: "btn-success",
        cancelClass: "btn-secondary",
        separator: " to ",
        locale: {
            format: "DD/MM/YYYY",
            applyLabel: "Submit",
            cancelLabel: "Cancel",
            fromLabel: "From",
            toLabel: "To",
            customRangeLabel: "Custom",
            daysOfWeek: ["Su", "Mo", "Tu", "We", "Th", "Fr", "Sa"],
            monthNames: ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"],
            firstDay: 1
        }
    }, function(e, t, a) {
        console.log(e.toISOString(), t.toISOString(), a), $("#reportrange span").html(e.format("DD MMMM, YYYY") + " - " + t.format("DD MMMM, YYYY"))
    })
});