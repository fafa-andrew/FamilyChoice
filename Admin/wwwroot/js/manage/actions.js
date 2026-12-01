$(document).ready(function () {

    //Change api key flow
    $(".change-confirm").click(function () {
        window.location.href = "../manage/changeapikey/";
    });
    //End of api key change flow

    //Webhook remove flow
    $(".web-hook-remove-confirm").click(function () {
        window.location.href = "../manage/removewebhook/";
    });
    //End of api key change flow

    //Webhook submit flow
    $(".web-hook-submit").click(function () {
        $(this).addClass("disabled");
        $(this).html("Submitting...");

        let postData = {url: $("#web-hook-url").val()};
        $.post("../manage/changewebhook", postData, function(data){
            $(".web-hook-submit").removeClass("disabled");
            $(".web-hook-submit").html("Submit");

            if(!data.success){ $("#web-hook-error").html(data.message); return;}
            window.location.href = "../manage/webhookchangesuccess/";
        });
    });
    //End of api key change flow

    //Validate existing phone number flow
    const resetPhoneVerificationForm= () =>{
        $("#vCode").val('');
        $("#code-error").html('');
        $("#vCode").removeClass("parsley-error");
        $(".validate-phone").removeClass("disabled");
        $(".validate-phone").html("Submit");
    };

    $("#confirm-phone-number").click(function () {
        $.get("../manage/sendsmscode/");
    });

    $(".cancel-verification").click(function () {
        resetPhoneVerificationForm();
    });

    $(".validate-phone").click(function () {
        let vCode = $("#vCode").val();
        if (vCode === '' || isNaN(vCode) || !/^[0-9]+$/.test(vCode))
        {
            $("#vCode").addClass("parsley-error");
            return;
        }

        $("#vCode").removeClass("parsley-error");
        $(this).addClass("disabled");
        $(this).html("Submitting...");

        $.post("../manage/validatephone?vCode="+vCode, function (data){
            $(".validate-phone").removeClass("disabled");
            $(".validate-phone").html("Submit");

            if(!data.success){ $("#code-error").html(data.message);}
            else{ window.location.href = "../manage/phoneverificationsuccess/"; }
        });
    });
    //End of existing phone number validation flow

    //Add new phone number flow
    const resetAddPhoneForm= () =>{
        $("#phone-number").val('');
        $("#phone-number").removeClass("parsley-error");
        $("#phone-number-error").html('');

        $("#verification-code").val('');
        $("#verification-code").removeClass("parsley-error");
        $("#verification-code-error").html('');

        $(".add-phone").removeClass("disabled");
        $(".add-phone").html("Submit");

        $(".verify-phone").removeClass("disabled");
        $(".verify-phone").html("Verify");

        $("#add-phone-node").css("display", "block");
        $("#add-phone-actions").css("display", "block");
        $("#add-phone-title").css("display", "block");

        $("#verification-node").css("display", "none");
        $("#verification-actions").css("display", "none");
        $("#verification-title").css("display", "none");
    };

    $(".cancel-add-phone").click(function () {
        resetAddPhoneForm();
    });

    $(".cancel-verify-phone").click(function () {
        resetAddPhoneForm();
    });

    $(".add-phone").click(function () {
        let pNumber = $("#phone-number").val();
        if (pNumber === '' || !/^[0-9]+$/.test(pNumber))
        {
            $("#phone-number").addClass("parsley-error");
            return;
        }

        $("#phone-number").removeClass("parsley-error");
        $(this).addClass("disabled");
        $(this).html("Submitting...");

        $.post("../manage/addphone?phone="+pNumber, function (data){
            $(".add-phone").removeClass("disabled");
            $(".add-phone").html("Submit");

            if(!data.validPhoneNumber){ $("#phone-number-error").html(data.message); return}

            $("#add-phone-node").css("display", "none");
            $("#add-phone-actions").css("display", "none");
            $("#add-phone-title").css("display", "none");

            $("#verification-node").css("display", "block");
            $("#verification-actions").css("display", "block");
            $("#verification-title").css("display", "block");
        });
    });

    $(".verify-phone").click(function () {
        let vCode = $("#verification-code").val();
        if (vCode === '' || isNaN(vCode) || !/^[0-9]+$/.test(vCode))
        {
            $("#verification-code").addClass("parsley-error");
            return;
        }

        $("#verification-code").removeClass("parsley-error");
        $(this).addClass("disabled");
        $(this).html("Verifying...");

        $.post("../manage/addphoneverification?code="+vCode, function (data){
            $(".verify-phone").removeClass("disabled");
            $(".verify-phone").html("Verify");

            if(!data.success){ $("#verification-code-error").html(data.message);}
            else{ window.location.href = "../manage/phoneverificationsuccess/"; }
        });
    });
    //End of new phone number addition flow

    //Edit existing phone number flow
    const resetEditPhoneForm= () =>{
        $("#edit-phone-number-input").val('');
        $("#edit-phone-number-input").removeClass("parsley-error");
        $("#edit-phone-number-error").html('');

        $("#edit-verification-code").val('');
        $("#edit-verification-code").removeClass("parsley-error");
        $("#edit-verification-code-error").html('');

        $(".edit-phone").removeClass("disabled");
        $(".edit-phone").html("Submit");

        $(".edit-verify-phone").removeClass("disabled");
        $(".edit-verify-phone").html("Verify");

        $("#edit-phone-node").css("display", "block");
        $("#edit-phone-actions").css("display", "block");
        $("#edit-phone-title").css("display", "block");

        $("#edit-verification-node").css("display", "none");
        $("#edit-verification-actions").css("display", "none");
        $("#edit-verification-title").css("display", "none");
    };

    $(".cancel-edit-phone").click(function () {
        resetEditPhoneForm();
    });

    $(".cancel-edit-verify-phone").click(function () {
        resetEditPhoneForm();
    });

    $(".edit-phone").click(function () {
        let pNumber = $("#edit-phone-number-input").val();
        if (pNumber === '' || !/^[0-9]+$/.test(pNumber))
        {
            $("#edit-phone-number-input").addClass("parsley-error");
            return;
        }

        $("#edit-phone-number-input").removeClass("parsley-error");
        $(this).addClass("disabled");
        $(this).html("Submitting...");

        $.post("../manage/addphone?phone="+pNumber, function (data){
            $(".edit-phone").removeClass("disabled");
            $(".edit-phone").html("Submit");

            if(!data.validPhoneNumber){ $("#edit-phone-number-error").html(data.message); return}

            $("#edit-phone-node").css("display", "none");
            $("#edit-phone-actions").css("display", "none");
            $("#edit-phone-title").css("display", "none");

            $("#edit-verification-node").css("display", "block");
            $("#edit-verification-actions").css("display", "block");
            $("#edit-verification-title").css("display", "block");
        });
    });

    $(".edit-verify-phone").click(function () {
        let vCode = $("#edit-verification-code").val();
        if (vCode === '' || isNaN(vCode) || !/^[0-9]+$/.test(vCode))
        {
            $("#edit-verification-code").addClass("parsley-error");
            return;
        }

        $("#edit-verification-code").removeClass("parsley-error");
        $(this).addClass("disabled");
        $(this).html("Verifying...");

        $.post("../manage/addphoneverification?code="+vCode, function (data){
            $(".edit-verify-phone").removeClass("disabled");
            $(".edit-verify-phone").html("Verify");

            if(!data.success){ $("#edit-verification-code-error").html(data.message);}
            else{ window.location.href = "../manage/phoneverificationsuccess/"; }
        });
    });
    //End of new phone number addition flow

});
