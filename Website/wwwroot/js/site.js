function messageLength(len) {
    let smsLimit = 480;
    if (len <= 0) {
        $("#maxCharCheck").fadeOut(500);
    }
    if (len > 0 && len <= smsLimit) {
        $("#maxCharCheck").fadeIn(500);
        $("#charNum").attr("class", "badge badge-success");

        if (len <= 160) $("#charNum").text(len + " (one body message)");
        if (len > 160 && len <= 320) $("#charNum").text(len + " (two body message)");
        if (len > 320 && len <= 480) $("#charNum").text(len + " (three body message)");
    } else if (len > smsLimit) {
        $("#charNum").attr("class", "badge badge-danger");
        $("#charNum").text(len + " characters. Limit exceeded");
    }
}

function getLength(selector){
    let message = $(selector).val().replace(/\n/g, "\r\n");
    console.log("message length", message.length);
    messageLength(message.length);
}