var preview = document.getElementById('CameraPreview');
let scanner = new Instascan.Scanner({ video: preview });
scanner.addListener('scan', function (content) {
    processScan(content);
});

function processScan(content) {
    if (content != null && typeof (content) == "string"
        && content.trim().length > 0) {
        $.ajax({
            type: "POST",
            url: $("#hUrlActionGetInfo").val(),
            data: { RelationListStr: $("#RelationListStr").val(), VoucherID: content, ShopCode: $("#ShopCode").val() },
            success: function (data) {
                close.click();
                if (data.IsSuccess === true) {
                    //process 
                    if (data.TransationInfo != null && data.TransationInfo.length > 0) {
                        hideDiv($(".ReseemedShop"));
                        showDiv($(".ScanDetail"));
                        bindDataToTargetText($("#sdVoucherNumber"), data.VoucherNo);
                        bindDataToTargetText($("#sdProductName"), data.AccountInformation.ProductName);
                        bindDataToTargetText($("#sdShopName"), data.AccountInformation.SelectedShopName);
                        bindDataToTargetValue($("#hProductType"), data.AccountInformation.ProductType);

                        if (data.AccountInformation.ProductType === 1 && data.TransationInfo.length === 1) {
                            //product based
                            bindDataToTargetValue($("#hTransAmountRef"), data.TransationInfo[0].TranCode + "," + data.TransationInfo[0].TranAmount);
                        }
                        else {
                            //value based and multiple usages
                            for (var transItem of data.TransationInfo) {
                                var ref;
                                if (data.AccountInformation.ProductType === 1) {
                                    ref = transItem.TranCode + "," + transItem.TranAmount;
                                }
                                else {
                                    ref = transItem.TranCode + "," + transItem.TranAmountCent;
                                }
                                var liItem = $("<li></li>");
                                liItem.append(createSelectNode(ref));
                                liItem.append(createInfoContent(transItem.ShopName, transItem.TranDateTimeDisplay, transItem.TranAmountDisplay));
                                $(".RedeemedList ul").append(liItem);
                            }
                        }
                    }
                    else {
                        alert($("#hMessageNoTrans").val());
                        return;
                    }
                }
                else {
                    alert(data.ResponseMessage);
                    return;
                }
            }
        });
    }
}

function getDateTimeStr(pTimeStamp) {
    var dateTime = new Date(getDateFromJson(pTimeStamp));
    //CULTURE
    var result = dateTime.toLocaleString();
    return result;
}

function getDateFromJson(dateStr) {
    const re = /-?\d+/;
    const middleStr = re.exec(dateStr);
    return parseInt(middleStr[0], 10);
}

function createSelectNode(value) {
    var nodeItem = $("<div></div>");
    nodeItem.addClass("Select");

    var selectItem = $("<input />");
    selectItem.addClass("SelectBtn");
    selectItem.attr("type", "radio");
    selectItem.attr("name", "ReverseRadioBtn");
    selectItem.val(value);
    nodeItem.append(selectItem);

    return nodeItem;
}

function createInfoContent(pShopName, pTransTime, pTransAmount) {
    var infoContent = $("<div></div>");
    infoContent.addClass("InfoContent");
    infoContent.append(createNodeOfInfoContent("ShopName", $("#hTitleShopName").val(), pShopName));
    infoContent.append(createNodeOfInfoContent("TransactionTime", $("#hTitleTranTime").val(), pTransTime));
    infoContent.append(createNodeOfInfoContent("TransactionAmount", $("#hTitleTranAmount").val(), pTransAmount));

    return infoContent;
}

function createNodeOfInfoContent(className, textOfTitle, textOfContent) {
    var wrapperItem = $("<div></div>");
    wrapperItem.addClass(className);

    var labelTitle = $("<label></label>");
    labelTitle.addClass("ListTitle");
    labelTitle.text(textOfTitle + ": ");
    wrapperItem.append(labelTitle);

    var divContent = $("<div></div>");
    divContent.addClass("ListContent");
    divContent.text(textOfContent);
    wrapperItem.append(divContent);

    return wrapperItem;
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
        var refItem = getRefItem();
        $.ajax({
            type: "POST",
            url: $("#hUrlActionReverseRedeem").val(),
            data: { RelationListStr: $("#RelationListStr").val(), VoucherID: $("#sdVoucherNumber").text(), ShopCode: $("#ShopCode").val(), ProductType: $("#hProductType").val(), TranAmount: $("#sdTransAmount").val(), SelectedTranCodeTranAmount: refItem},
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
    clearContent();
    hideDiv($(".ScanDetail"));
    showDiv($(".ReseemedShop"));
});

function clearContent() {
    $(".RedeemedList ul").empty();
    $("#hTransAmountRef").val("");
}

function validateInput() {
    var result = false;

    result = true;
    return result;
}

function getRefItem() {
    var result = "";
    if ($("#hProductType").val() == 1) {
        if ($("#hTransAmountRef").val() != null && $("#hTransAmountRef").val() != "") {
            result = $("#hTransAmountRef").val();
        }
        else {
            result = $(".RedeemedList input[type='radio']:checked").val();
        }
    }
    else {
        result = $(".RedeemedList input[type='radio']:checked").val();
    }
    return result;
}

function setLayoutForSuccess(data) {
    var productType = $("#hProductType").val();
    if (productType == 2) {
        //value based
        $("#rdLabelTransactionAmount").show();
        $("#rdTransactionAmount").show();
        $("#rdLabelBalance").show();
        $("#rdBalance").show();
    }
    else {
        if (data.TransResult.Balance > 0
            || (data.TransResult.Balance == 0
                && data.TransResult.TransAmount > 1)) {
            //Here's a deffect while performing a redemption with balance = 1.
            $("#rdLabelTransactionAmount").show();
            $("#rdTransactionAmount").show();
            $("#rdLabelBalance").show();
            $("#rdBalance").show();
        }
        else {
            //product based
            $("#rdLabelTransactionAmount").hide();
            $("#rdTransactionAmount").hide();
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
    $("form0").addClass("Hidden");
    $(".ScanResult").addClass("Success");
}

function bindFail(data) {
    bindDataToTargetText($("#rdfRedemptionTime"), data.TransResult.ServerTimeDisplay);
    bindDataToTargetText($("#rdfProductName"), data.TransResult.ProductName);
    bindDataToTargetText($("#rdfTransactionAmount"), data.TransResult.TransAmount);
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
        $('.ScanForReverse').toggleClass('KeyinMode');
        $('.GetVoucherByKeyin .Content').slideToggle();
    });

    $('.GetVoucherByKeyin .form-control').bind('input propertychange', function (event) {
        toggleButton();
    });

    $('.GetVoucherByKeyin #btn_reverse').click(function () {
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