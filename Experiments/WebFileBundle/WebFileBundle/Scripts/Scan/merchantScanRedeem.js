var preview = document.getElementById('CameraPreview');
let scanner = new Instascan.Scanner({ video: preview });
scanner.addListener('scan', function (content) {
    processScan(content);
});

function processScan(content) {
    if (content != null && typeof (content) == "string"
        && content.trim().length > 0) {
        //content = "2935525293";
        $.ajax({
            type: "POST",
            url: $("#hUrlActionGetInfo").val(),
            data: { RelationListStr: $("#RelationListStr").val(), VoucherID: content, ShopCode: $("#ShopCode").val() },
            success: function (data) {
                close.click();
                if (data.IsSuccess === true) {
                    //process 
                    hideDiv($(".ReseemedShop"));
                    showDiv($(".ScanDetail"));
                    bindDataToTargetText($("#sdVoucherNumber"), data.VoucherNo);
                    bindDataToTargetText($("#sdProductName"), data.AccountInformation.ProductName);
                    bindDataToTargetText($("#sdShopName"), data.AccountInformation.SelectedShopName);
                    bindDataToTargetValue($("#hProductType"), data.AccountInformation.ProductType);
                    if (data.AccountInformation.ProductType === 2) {
                        //value based
                        bindDataToTargetText($("#sdBalance"), data.AccountInformation.BalanceAvailableDisplay);
                        $("#sdTransAmount").show();
                        $("#sdLabelBalance").show();
                        $("#sdBalance").show();
                    }
                    else {
                        bindDataToTargetText($("#sdBalance"), data.AccountInformation.BalanceAvailableDisplay);
                        if (data.AccountInformation.BalanceAvailable > 1) {
                            $("#sdTransAmount").show();
                            $("#sdLabelBalance").show();
                            $("#sdBalance").show();
                        }
                        else {
                            //product based
                            $("#sdTransAmount").hide();
                            $("#sdLabelBalance").hide();
                            $("#sdBalance").hide();
                        }
                    }
                }
                else {
                    //alert($("#hUrlActionGetInfo").val());
                    //alert(content);
                    alert(data.ResponseMessage);
                }
            }
        });
    }
}


function bindDataToTargetText(target, targetValue) {
    if ((target === undefined) === false && typeof (target) != "function") {
        target.text(targetValue);
    }
}

function bindDataToTargetValue(target, targetValue) {
    if ((target === undefined) === false && typeof (target) != "function") {
        target.val(targetValue);
    }
}

function ReloadVPage() {
    location.href = location.href;
}

var open = document.getElementById("btn_open");
var close = document.getElementById("btn_close");

open.addEventListener("click", function () {
    hideCameraSwitchOption(); //... hide buttons before detecting the number of cameras.
    $('.CameraFixed').addClass('Show');

    Instascan.Camera.getCameras().then(function (cameras) {
        if (cameras.length > 1) {
            var userAgent = navigator.userAgent || navigator.vendor || window.opera;
            if (/android/i.test(userAgent)) {
                scanner.start(cameras[1]);
                processCameraSwitchOption(cameras, 1);
            }
            else {
                scanner.start(cameras[0]);
            }
        }
        else if (cameras.length > 0) {
            scanner.start(cameras[0]);
        }
        else {
            console.error('No cameras found.');
        }
    }).catch(function (e) {
        console.error(e);
    });
    preview.style.display = 'block';
});

close.addEventListener("click", function () {
    $('.CameraFixed').removeClass('Show');
    scanner.stop();
    preview.style.display = 'none';
});


var initialized = false;
function hideCameraSwitchOption() {
    if (!initialized) {
        $(".BtnContent #sel_switch").css("display", "none");
        $(".BtnContent #btn_switch").css("display", "none");
    }
}

function processCameraSwitchOption(cameras, current) {
    var len = cameras.length;

    if (len > 2 && !initialized) {
        initialized = true;
        var dropdown = $(".BtnContent #sel_switch");
        var options = dropdown.find('option');
        for (var i = 0; i < cameras.length + 1; i++) {
            if (i == 0) {
                $(options[0]).val(current);
            } else if (options.length > i) {
                $(options[i]).val(i - 1);
            }
        };

        dropdown.find("option:not([value])").remove();
        dropdown.css("display", "block");
        dropdown.on('change', function () {
            scanner.stop();
            scanner.start(cameras[dropdown.val()]);
            dropdown.val(current); //... set the option back to selection option because of the mock UI
        });
    }
    else if (len == 2 && !initialized) {
        initialized = true;
        var button = $(".BtnContent #btn_switch");
        button.css("display", "block");
        button.on('click', function () {
            var oldvalue = button.val();
            var newvalue = (oldvalue == '0') ? '1' : '0';
            //alert($("#switchbutton").val());
            button.val(newvalue);
            scanner.stop();
            scanner.start(cameras[newvalue]);
        });
    }
}

var btnConfirm = document.getElementById("btnConfirm");
var btnCancel = document.getElementById("btnCancel");

btnConfirm.addEventListener("click", function () {
    if (validateInput() === true) {
        var transAmount;
        var item = $("#sdTransAmount");
        if ($("#sdTransAmount").is(":visible")) {
            transAmount = $("#sdTransAmount").val();
        }
        else {
            transAmount = 1;
        }
        $.ajax({
            type: "POST",
            url: $("#hUrlActionRedeem").val(),
            data: { RelationListStr: $("#RelationListStr").val(), VoucherID: $("#sdVoucherNumber").text(), ShopCode: $("#ShopCode").val(), ProductType: $("#hProductType").val(), TranAmount: transAmount },
            success: function (data) {
                hideDiv($(".ScanDetail"));
                showDiv($(".ScanResult"));
                if (data.TransResult.IsSuccess === true) {
                    bindSuccess(data);
                }
                else {
                    bindFail(data);
                }
            }
        });
    }
    else {
        return;
    }
});

btnCancel.addEventListener("click", function () {
    hideDiv($(".ScanDetail"));
    showDiv($(".ReseemedShop"));
});


function validateInput() {
    
    var target = $("sdTransAmount");
    if (target.is(":visible") != true) {
        return true;
    }
    if ((target === undefined) === false && typeof (target) != "function") {
        var targetValue = target.val();
        var regMap;
        if ($("#hProductType").val() == 1) regMap = pbRegMap;
        else regMap = vbRegMap;
        for (var [key, value] of regMap) {
            if (key.test(targetValue) === false) {
                alert(value);
                return false;
            }
        }
        return true;
    }
    else {
        return true;
    }
}

function setLayoutForSuccess(data) {
    var productType = $("#hProductType").val();
    if (productType == 2) {
        //value based
        $("#rdTransactionAmount").show();
        $("#rdTransactionCurrency").show();
        $("#rdLabelBalance").show();
        $("#rdBalance").show();
    }
    else {
        if (data.TransResult.Balance > 0
            || (data.TransResult.Balance == 0
                && data.TransResult.TransAmount > 1)) {
            //Here's a deffect while performing a redemption with balance = 1.
            $("#rdTransactionAmount").show();
            $("#rdTransactionCurrency").hide();
            $("#rdLabelBalance").show();
            $("#rdBalance").show();
        }
        else {
            //product based
            $("#rdTransactionAmount").hide();
            $("#rdTransactionCurrency").hide();
            $("#rdLabelBalance").hide();
            $("#rdBalance").hide();
        }
    }
}

function bindSuccess(data) {
    bindDataToTargetText($("#rdRedemptionTime"), data.TransResult.ServerTimeDisplay);
    bindDataToTargetText($("#rdProductName"), data.TransResult.ProductName);
    bindDataToTargetText($("#rdTransactionAmount"), data.TransResult.TransAmount);
    bindDataToTargetText($("#rdVoucherNumber"), data.TransResult.VoucherNo);
    bindDataToTargetText($("#rdShopName"), data.TransShopName);
    bindDataToTargetText($("#rdBalance"), data.TransResult.Balance);
    setLayoutForSuccess(data);
    $("form0").addClass("Hidden");
    $(".ScanResult").addClass("Success");
}

function setLayoutForFail(data) {

}

function bindFail(data) {
    bindDataToTargetText($("#rdfRedemptionTime"), data.TransResult.ServerTimeDisplay);
    bindDataToTargetText($("#rdfProductName"), data.TransResult.ProductName);
    bindDataToTargetText($("#rdfVoucherNumber"), data.TransResult.VoucherNo);
    bindDataToTargetText($("#rdfShopName"), data.TransShopName);
    bindDataToTargetText($("#rdfBalance"), data.TransResult.Balance);
    bindDataToTargetText($("#rdfResponseCode"), data.TransResult.ResponseCode);
    bindDataToTargetText($("#rdfResponseMessage"), data.TransResult.ResponseMessage);
    $("form0").addClass("Hidden");
    $(".ScanResult").addClass("Fail");
}

function hideDiv(divItem) {
    divItem.removeClass("Show");
    divItem.addClass("Hide");
}

function showDiv(divItem) {
    divItem.removeClass("Hide");
    divItem.addClass("Show");
}

function allHide() {
    $(".ReseemedShop").removeClass("Show");
    $(".ScanDetail").removeClass("Show");
    $(".ScanResult").removeClass("Show");
    $(".ScanResult").removeClass("Success");
    $(".ScanResult").removeClass("Fail");
}

function bindShopDropDown() {
    $('#ShopCode').bind('change', function () {
        var val = $(this).val();
        if (val != "") {
            $('#btn_open').removeAttr('disabled');
            $('.ErrorMsg').css('display', 'none');
        } else {
            $('#btn_open').attr('disabled', 'disabled');
            $('.ErrorMsg').css('display', 'block');
        }
        toggleButton();
    });
}

function toggleButton() {
    var shop = $('#ShopCode').val();
    var val = $('#txtvoucher').val();
    var KeyinInput = $('.GetVoucherByKeyin .form-control').val();
    if (shop != "" && KeyinInput !== "") { $('.GetVoucherByKeyin .box-footer').removeClass('HideBtn') }
    else if (KeyinInput == '') { $('.GetVoucherByKeyin .box-footer').addClass('HideBtn') }
}

function manageEvents() {
    $('.GetVoucherByKeyin .Title').click(function () {
        $(this).parent('.GetVoucherByKeyin').toggleClass('Open');
        $('.ScanForRedeem').toggleClass('KeyinMode');
        $('.GetVoucherByKeyin .Content').slideToggle();
    });

    $('.GetVoucherByKeyin .form-control').bind('input propertychange', function (event) {
        toggleButton();
    });

    $('.GetVoucherByKeyin #btn_redeem').click(function () {
        var shop = $('#ShopCode').val();
        if (shop == "") {
            return false;
        }
        var voucher = $('#txtvoucher').val();
        if ($.trim(voucher) == '') {
            return false;
        }
        processScan(voucher);
        return false; // disable submit event;
    });
}