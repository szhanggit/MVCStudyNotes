var myTimer;
var elem = document.getElementById("myBar");

var close = document.getElementsByClassName("closebtn");
var i;

for (i = 0; i < close.length; i++) {
    close[i].onclick = function () {
        var div = this.parentElement;
        div.style.opacity = "0";
        setTimeout(function () { div.style.display = "none"; }, 600);
    }
}

document.getElementById("Files").onclick = function () {
    $("#myBar").css('width', '0%');
    $(".alert, .success").css('display', 'none');
    $(".alert, .success").css('opacity', 0);
}

document.getElementById("Files").onchange = function () {
    OnButtonClick('/Upload/UploadPost', '/Upload/Progress');
}

function OnButtonClick(startUrl, progressUrl) {
    StartActionOnServer(startUrl);
    StartTimer(progressUrl);
}

function StartActionOnServer(startUrl) {
    var fileUpload = $("#Files").get(0);
    var files = fileUpload.files;
    // Create FormData object  
    var fileData = new FormData();
    // Looping over all files and add it to FormData object  
    for (var i = 0; i < files.length; i++) {
        fileData.append(files[i].name, files[i]);
    }
    $.ajax({
        url: startUrl,
        type: "POST",
        contentType: false, // Not to set any content header  
        processData: false, // Not to process data  
        data: fileData,
        async: false
    }).done(TimerCallbackComplete).fail(CallbackError);
}

function StartTimer(progressUrl) {
    var processGUID = $("#processingGUID").val(); 
    myTimer = setInterval(function () {
        $.ajax({
            type: 'POST',
            url: progressUrl,
            data: { "pGuid": processGUID},
            dataType: 'json'
        }).done(TimerCallbackComplete).fail(CallbackError);
    }, 1000);
}
function StopTimer() {
    elem.style.width = "100%";
    if (myTimer) {
        clearInterval(myTimer);
        myTimer = null;
    }
}
function TimerCallbackComplete(data) {
    $("#processingGUID").val(data.ProcessGuid);
    elem.style.width = data.progress + "%";

    if (data.progress == '100') {
        StopTimer();
        ShowMessage($(".alert.success"), $(".alert.success #warningText"), "Uploading Complete!");        
    }
}
function CallbackError() {
    StopTimer();
    alert('Callback error');
}

function ShowMessage(MessageBlock, MessageSubBlock, Message) {    
    MessageBlock.css('opacity', '100');
    MessageBlock.fadeIn(600);
    MessageSubBlock.text(Message);
}


