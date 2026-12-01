$(function () {
    const $body = $("#blog-body");
    const $form = $("#blog-post-form");
    const uploadUrl = $body.data("upload-url");
    const token = $form.find("input[name='__RequestVerificationToken']").val();

    function uploadImage(file) {
        const data = new FormData();
        data.append("file", file);
        data.append("__RequestVerificationToken", token);

        $.ajax({ url: uploadUrl, method: "POST", data: data, processData: false, contentType: false })
            .done(function (result) {
                $body.summernote("insertImage", result.url, function ($image) {
                    $image.attr("alt", "");
                });
            })
            .fail(function (xhr) {
                const message = xhr.responseJSON && xhr.responseJSON.error ? xhr.responseJSON.error : "The image couldn't be uploaded.";
                $.toast({ heading: "Image not uploaded", text: message, icon: "error", position: "top-right", loaderBg: "#bf441d", hideAfter: 5000, stack: 1 });
            });
    }

    $body.summernote({
        height: 420,
        dialogsInBody: true,
        styleTags: ["p", "h2", "h3", "h4", "blockquote", "pre"],
        toolbar: [
            ["style", ["style"]],
            ["font", ["bold", "italic", "underline", "strikethrough", "clear"]],
            ["para", ["ul", "ol"]],
            ["insert", ["link", "picture", "hr"]],
            ["history", ["undo", "redo"]]
        ],
        callbacks: {
            onImageUpload: function (files) {
                Array.prototype.forEach.call(files, uploadImage);
            }
        }
    });

    $(".dropify").dropify({
        messages: {
            default: "Drag and drop an image here or click",
            replace: "Drag and drop or click to replace",
            remove: "Remove",
            error: "This image can't be used."
        },
        error: {
            fileSize: "The image is too big ({{ value }} max).",
            fileExtension: "Use a JPG, PNG or WebP image."
        }
    });

    $form.on("submit", function () {
        $body.val($body.summernote("isEmpty") ? "" : $body.summernote("code"));
    });
});
