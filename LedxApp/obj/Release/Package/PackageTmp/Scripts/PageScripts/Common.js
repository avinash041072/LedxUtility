var ulMenu = "#ulMenu",
    wait = "#wait",
    dvMsg = "#dvMsg",
    parentHorizontalTab = "#parentHorizontalTab",
  hfMessageType = "#hfMessageType",
  hfMessage = "#hfMessage"  

var Grid = {
    //http://legacy.datatables.net/usage/callbacks
    //lengthMenu: [[2, 10, 25, 50, -1], [2, 10, 25, 50, "All"]],
    //lengthMenu: [[10, 20, 50, 100, 200, 500, -1], [10, 20, 50, 100, 200, 500, "All"]],
    lengthMenu: [[10, 20, 50, 100, 200, 500], [10, 20, 50, 100, 200, 500]],
    emptyTable: "No Records found.",
    sDom: "Rfrtlip" //for showing page dropdown in bottom
};

var h = 0; m = 0; s = 0; globalCurrentDate = ""; currentDay = "";

$(document).ready(function () {
    globalCurrentDate = $('#CurrentDate').val();
    currentDay = $('#CurrentDay').val();
    h = $('#CurrentHour').val();
    m = $('#CurrentMinute').val();
    s = parseInt($('#CurrentSecond').val());         
    startTime();

    if ($('#IsOpenLoginModel').val() == 'True') {
        $("#idLoginModel").trigger("click");
    }    
    if ($('#IsOpenResetPasswordModel').val() == 'True') {
        $("#idResetPasswordModel").trigger("click");
        $("#ResetBy").val("EMAIL");
        $('.dvEmail').show();
        $('.Email').attr('required', 'required');
    }    
    //------------------ For Notification ---------------------------    
    $(document).click(function () {
        $("#MessagesShow").removeClass("open");
    });
    $("#menu1").click(function (e) {
        e.stopPropagation();
    });

    $(".offMessage").hide();

    //if (getCookie("UnReadMessages") == "NONE") {
    //    $("#MessagesShow").hide();        
    //} else {
    //    $("#NotificationNo").text(getCookie("UnReadMessages"));
    //    $("#MessagesShow").show();
    //}
    
    $("#ShowNotification").click(function (e) {

        e.stopPropagation();
        if ($("#MessagesShow").hasClass("open")) {
            $("#MessagesShow").removeClass("open");
        }
        else {
            $("#MessagesShow").addClass("open");

            GetNotification();
        }
    });   

    
    $("#menu1").on("click", ".Title", function () {

        $(".onMessage").removeClass("onMessage").addClass("offMessage");
        var Id = $(this).attr('id');
        $("#Msg" + Id + "").removeClass("offMessage").addClass("onMessage");

        $(".onMessage").show();
        $(".offMessage").hide();

        $(".Title").removeClass("hide");
        $(this).addClass("hide");
        $(this).css('color', '#000000');
    });

    $("#menu1").on("click", ".back", function () {

        $(".Title").removeClass("hide");
        $(".onMessage").removeClass("onMessage").addClass("offMessage");
        $(".offMessage").hide();
    });  


   //------------------------------------------------------------ 
    
   

    if ($.trim($(hfMessageType).val()) !== "" && $.trim($(hfMessage).val()) !== "") {
        
        SetMessage($(hfMessage).val(), $(hfMessageType).val());
    }
    
    /*------ Start: For Tab-------*/
    try {
        $('#parentHorizontalTab').easyResponsiveTabs({
            type: 'default',
            width: 'auto',
            fit: true,
            tabidentify: 'hor_1',
            activate: function (event) {
                var $tab = $(this);
                var $info = $('#nested-tabInfo');
                var $name = $('span', $info);
                $name.text($tab.text());
                $info.show();
            }
        });
    } catch (e) { }
    /*------ End: For Tab-------*/

    BindMessageEvents();

    $('.search-panel .dropdown-menu').find('a').click(function (e) {
        e.preventDefault();
        var param = $(this).attr("href").replace("#", "");
        var concept = $(this).text();
        $('.search-panel span#search_concept').text(concept);
        $('.input-group #search_param').val(param);
    });

    $('#JobForMe').click(function () {
        $('#returnUrl').val('/Job/JobSearch');
        $("#idLoginModel").trigger("click");
    });
    $('#idLogin').click(function () {
        $('#returnUrl').val('');
        $("#idLoginModel").trigger("click");
    });
    //if ($("#NeedToRenewService").val() != null && $("#NeedToRenewService").val() != "") {
    //    $.colorbox({
    //        href: "/UserSubscription/RenewServices",
    //        width: "90%",
    //        height: "90%",
    //        title: function () {
    //            return 'Renew Services';
    //        }
    //    });
    //}
});

function CloseModel() {    
    $(".closeModel").trigger("click");
}

function CloseTermsConditonModek() {
    //alert("call");
    $("#idCloseTermsConditonsModel").trigger("click");
    $("#idtmpTermsConditionsModel").trigger("click");
}

function validateEmail(element, errormsg) {

    var Email = $('#' + element + '').val();

    if ($.trim(Email).length == 0) {
        $('#' + element + '').next('div.red').remove();
        $('#' + element + '').after('<div class="red">This field is required</div>');       
        return false;
    }
    
    var filter = /^([\w-\.]+)@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([\w-]+\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$/;
    if (filter.test(Email)) {
        $('#' + element + '').next(".red").remove();
        return true;
    }
    else {
        $('#' + element + '').next('div.red').remove();
        $('#' + element + '').after('<div class="red">' + errormsg + '</div>');        
    }
}

function validation(element, errormsg) {    
   
    if ($('#' + element + '').val().length == 0) {
        $('#' + element + '').next('div.red').remove();
        $('#' + element + '').after('<div class="red">' + errormsg + '</div>');
    }
    else {
        $('#' + element + '').next(".red").remove(); // *** this line have been added ***
        return true;
    }
}

function IsPhoneNumber(element, errormsg) {

    var mobNum = $('#' + element + '').val();   
    var filter = /^\d*(?:\.\d{1,2})?$/;

    if (filter.test(mobNum)) {
        if (mobNum.length == 10) {
            $('#' + element + '').next('div.red').remove();
            return true;
        } else {            
            $('#' + element + '').next('div.red').remove();
            $('#' + element + '').after('<div class="red">Please put 10  digit mobile number</div>');
        }
    } else {
        $('#' + element + '').next('div.red').remove();
        $('#' + element + '').after('<div class="red">' + errormsg + '</div>');
    }
}

function GetNotification() {
    
    $.ajax({
        url: "/Notification/GetUserNotification",
        type: "GET",
        cache: false,
        asnyc: false,
        dataType: "JSON",
        contentType: "application/json",
        success: function (responseData) {            
            $("#menu1").html(responseData.data);            
            if (getCookie("UnReadMessages") == "NONE") {
                $("#MessagesShow").hide();
            } else {
                //$("#NotificationNo").text(getCookie("UnReadMessages"));
                $("#MessagesShow").show();
            }
            
            $(".offMessage").hide();
        }
    });
}

function DeleteMessage(MsgId) {
    if (confirm("Are you sure you want to delete Message?")) {
        $.ajax({
            url: "/Notification/DeleteMessage",
            data: { 'Id': MsgId },
            type: "GET",
            cache: false,
            dataType: "JSON",
            contentType: "application/json",

            success: function (responseData) {
                if (responseData.status == "Success") {
                    GetNotification();
                    SetMessage("Message deleted successfully.", "Success");
                }
            }
        });
    }

}


function MenuSettings() {
    //Dashboard - Selected Top Menu
    var url = window.location.pathname.toLowerCase();

    if (url == "/" || url.indexOf("/admin/index") >= 0 || url == "/admin")
        $("#menu_home").addClass("k-state-hover");
    else if (url.indexOf("/product/products") >= 0) {
        $("#menu_products").addClass("k-state-hover");
    }
    else if (url.indexOf("/admin/stores") >= 0 || url.indexOf("/admin/managestore") >= 0) {
        $("#menu_Stores").addClass("k-state-hover");
    }
    else if (url.indexOf("/account/index") >= 0) {
        $("#menu_account").addClass("k-state-hover");
    }
    else if (url.indexOf("/admin/customers") >= 0) {
        $("#menu_customers").addClass("k-state-hover");
    }
    else if (url.indexOf("/order/orders") >= 0) {
        $("#menu_orders").addClass("k-state-hover");
    }
    else if (url.indexOf("/transaction/transactions") >= 0) {
        $("#menu_transactions").addClass("k-state-hover");
    }
    else if (url.indexOf("/report/reports") >= 0) {
        $("#menu_reports").addClass("k-state-hover");
    }
    else if (url.indexOf("/report/qbreport") >= 0) {
        $("#menu_qbreport").addClass("k-state-hover");
    }
}

function BindMessageEvents() {
    $(".Information, .Success, .Warning, .Error").click(function () {
        $(this).fadeOut();
    });
    $(dvMsg + " div").click(function () {
        $(this).fadeOut();
    });
}

function HideMessageNotification() {
    $(".Information, .Success, .Warning, .Error").fadeOut();
}

function ResetGrid(grd) {
    try {
        $(grd).empty().removeAttr("data-role").removeClass("k-grid").removeClass("k-widget");
    } catch (e) { }
}

$.fn.Enter = function (fn) {    
    return this.each(function () {
        $(this).bind('enterPress', fn);
        $(this).keyup(function (e) {
            if (e.keyCode === 13) {
                $(this).trigger("enterPress");
            }
        });
    });
};

//(function ($) {
//    var xhrPool = [];
//    $(document).ajaxSend(function (e, jqXHR, options) {
//        xhrPool.push(jqXHR);
//        $(wait).show();
//        //$(wait).center().css({ "display": "block", 'left': '50%', 'top': '45%' });
//    });
//    $(document).ajaxComplete(function (e, jqXHR, options) {
        
//        xhrPool = $.grep(xhrPool, function (x) { return x != jqXHR; });        
//        if (xhrPool === null || xhrPool.length <= 0) {
//            $(wait).hide();
//            //$(wait).center().css({ "display": "none", 'left': '50%', 'top': '45%' });
//        }
//    });
//})(jQuery);

$(document).ajaxSend(function (event, request, settings) {    
    
    var url = settings.url.substr(0, settings.url.indexOf('?'));    // resolve on ajax call timer for firefox
    if (url != "/Job/GetRemainingTime") {
        $('#wait').show();
    }
    
});

$(document).ajaxComplete(function (event, request, settings) {
    
    var url = settings.url.substr(0, settings.url.indexOf('?')); // resolve on ajax call timer for firefox
    
    if (url != "/Job/GetRemainingTime") {
        $('#wait').hide();
    }
});

function SetMessage(message, messageType) {
    //'danger', 'warning', 'info', 'success'
    var type = "success";
    if (messageType == "Success")
        type = "success";
    else if (messageType == "Warning")
        type = "warning";
    else if (messageType == "Information")
        type = "info";
    else if (messageType == "Error")
        type = "danger";

    Notify(message, null, null, type);
}
function ClearMessage() {
    $(dvMsg).empty("");
}

//-------------------------- Start: Notify ---------------------------------//
//Notify("Stop! Hammer time", null, null, type);

Notify = function (text, callback, close_callback, style) {
    //types : ['danger', 'warning', 'info', 'success']

    var time = '15000';
    var $container = $('#notifications');
    var icon = '<i class="fa fa-info-circle "></i>';

    if (style == "success")
        icon = '<i class="fa fa-check-circle"></i>';
    else if (style == "warning")
        icon = '<i class="fa fa-warning"></i>';
    else if (style == "info")
        icon = '<i class="fa fa-info-circle"></i>';
    else if (style == "danger")
        icon = '<i class="fa fa-times-circle"></i>';

    if (typeof style == 'undefined') style = 'warning'

    var html = $('<div class="alert alert-' + style + '  hide">' + icon + " " + text + '</div>');

    $('<a>', {
        text: '×',
        class: 'button close',
        style: 'padding-left: 10px;',
        href: '#',
        click: function (e) {
            e.preventDefault()
            close_callback && close_callback()
            remove_notice()
        }
    }).prependTo(html)

    $container.prepend(html)
    html.removeClass('hide').hide().fadeIn('slow')

    function remove_notice() {
        html.stop().fadeOut('slow').remove()
    }

    var timer = setInterval(remove_notice, time);

    $(html).hover(function () {
        clearInterval(timer);
    }, function () {
        timer = setInterval(remove_notice, time);
    });

    html.on('click', function () {
        clearInterval(timer)
        callback && callback()
        remove_notice()
    });
}

// ----------

var DropdownUtil = {
    GetGroupLabel: function (ctrl) {
        var val = $(ctrl + " :selected").parent('optgroup').attr("label");
        if (val === undefined)
            val = "";
        return val;
    },
    GetGroupLabelValue: function (ctrl) {
        var val = $(ctrl + " :selected").parent('optgroup').attr("value");
        if (val === undefined)
            val = "";
        return val;
    },
    GetText: function (ctrl) {
        var val = $(ctrl + " :selected").text();
        if (val === undefined)
            val = "";
        return val;
    },
    GetValue: function (ctrl) {
        var val = $(ctrl + " :selected").val();
        if (val === undefined)
            val = "";
        return val;
    },
    GetIndex: function (ctrl) {
        var val = $(ctrl + " :selected").index();
        if (val === undefined)
            val = 0;
        return val;
    },
    FillDropdown: function (ddlID, AjaxURL, requestParameters, DefaultLabel, callback) {
        //alert("dflkdlfk");
        $(ddlID).html("");
        $.ajax({
            url: AjaxURL,
            traditional: true,
            cache: false,
            //async: false,
            data: requestParameters,
            //dataType: "application/json",
            success: function (data) {
                //console.log(data);
                if (data != null) {

                    if (DefaultLabel != null) {
                        $(ddlID).html("<option value=''>" + DefaultLabel + "</option>");
                    }

                    var items = eval(data);
                    for (var i = 0; i < items.length ; i++) {
                        //console.log(items[i].Value + "-" + items[i].Text + "-" + items[i].Selected);
                        $(ddlID).append("<option value='" + items[i].Value + "' " + (items[i].Selected == true ? "selected='selected'" : "") + ">" + items[i].Text + "</option>");
                    }

                    if (callback && typeof (callback) === "function") {
                        callback();
                    }

                } else {
                    alert("Error occured while loading the data.");
                }
            }
        });

    }

};
//-------------------------- End: Notify ---------------------------------//


function BindStartDateAndEndDate(txtFromDate, txtToDate, minDate, maxDate) {    
    if (maxDate == "" || maxDate == undefined) {
        maxDate = GetDate("31-12-9918");
    } else {       
        maxDate = GetDate(maxDate);
    }
        
    if (minDate == "" || minDate == undefined) {
        minDate = GetDate("01-01-0001");
    } else {
        minDate = GetDate(minDate);
    }

    $(txtFromDate).daterangepicker({
        //daterangepicker: dateRange5,
        //daterangepickerFormat: 'MMMM YYYY',
        singleDatePicker: true,
        //showDropdowns: false,
        showDropdowns: true,
        calender_style: "picker_4",
        format: "DD-MM-YYYY",
        //format: "DD-MM-YYYY",
        //onSelect: function () {
        //    alert("call");
        //},
        maxDate: maxDate,
        minDate: minDate
    }, function (start, end, label) {
        console.log(start.toISOString(), end.toISOString(), label);
    });

    $(txtToDate).daterangepicker({
        //daterangepicker: dateRange5,
        //daterangepickerFormat: 'MMMM YYYY',
        singleDatePicker: true,
        //showDropdowns: false,
        showDropdowns: true,
        calender_style: "picker_4",
        format: "DD-MM-YYYY",
    //    onSelect: function () {
    //    alert("call1");
    //},
    }, function (start, end, label) {
        console.log(start.toISOString(), end.toISOString(), label);
    });  
   
}

function IsvalidDate(date) {

    var parts = date.split("-");

    if (new Date(parts[2], parts[1] - 1, parts[0]) != "Invalid Date") {
        if (parseInt(parts[0]) > 0 && parseInt(parts[0]) < 32) {
            if (parseInt(parts[1]) > 0 && parseInt(parts[1]) < 13) {
                if (parseInt(parts[2]) > 0 && parseInt(parts[2]) < 9999) {
                    return true;
                }
            }
        }
    }

    return false;

}

function IsValidDate(date, msg) {
    
    if (date != null && date != "") {

        if (IsvalidDate(date)) {
            $('#' + msg + '').hide();
            return true;
        } else {
            $('#' + msg + '').text('Please input valid date');
            $('#' + msg + '').show();
            return false;
        }        
        
    } else {
        $('#' + msg + '').hide();
        return true;
    }
}

function IsFutureDate(date, msg) {

    if (date != null && date != "") {       

        if (IsvalidDate(date)) {
            
            if (GetDate(date) > GetDate($('#CurrentDate').val())) {                
                $('#' + msg + '').text("This can not be future date");
                $('#' + msg + '').show();
                return true;
            } else {
                $('#' + msg + '').hide();
                return false;
            }

        } else {
            $('#' + msg + '').text('Please input valid date');
            $('#' + msg + '').show();
            return true;
        }
        
    } else {
        $('#' + msg + '').hide();
        return false;
    }

}

function IsPastDate(date, msg) {

    if (date != null && date != "") {

        if (IsvalidDate(date)) {

            if (GetDate(date) < GetDate($('#CurrentDate').val())) {
                $('#' + msg + '').text("This can not be past date");
                $('#' + msg + '').show();
                return true;
            } else {
                $('#' + msg + '').hide();
                return false;
            }

        } else {
            $('#' + msg + '').text('Please input valid date');
            $('#' + msg + '').show();
            return true;
        }

    } else {
        $('#' + msg + '').hide();
        return false;
    }

}

function GetDate(date) {
    var parts = date.split("-");
    return new Date(parts[2], parts[1] - 1, parts[0]);
}

var Expressions = {
    NumericOnly: /^\+?[0-9]+$/,
};
//var numericExpression = /^\+?[0-9]+$/;
(function ($) {

    $.fn.ValidationMaxLength = function (length) {
        var controlId = this;
        if ($(controlId) !== undefined) {
            $(controlId).attr("maxlength", length);
        }
        return controlId;
    };

    $.fn.ValidationNumeric = function () {
        var controlId = this;

        if ($(controlId) !== undefined) {
            $(controlId).bind("paste", function () {
                setTimeout(function () {
                    try {
                        var tempValue = $.trim($(controlId).val());

                        if (Expressions.NumericOnly.test($(controlId).val()) === false) {
                            $(controlId).val("").focus();
                            return false;
                        }
                    } catch (e) { }
                }, 10);

            }).bind("keydown blur", function (event) {
                //console.log('keyCode:' + event.keyCode + ' ctrlKey:' + event.ctrlKey);
                //paste event handle here
                if (event.keyCode == 86 && event.ctrlKey === true) {

                    setTimeout(function () {
                        try {
                            var tempValue = $.trim($(controlId).val());
                            if (Expressions.NumericOnly.test($(controlId).val()) === false) {
                                $(controlId).val("").focus();
                                return false;
                            }
                        } catch (e) { }
                    }, 10);
                }
                else {
                    if (event.keyCode == 46 || event.keyCode == 8 || event.keyCode == 9 || event.keyCode == 27 || event.keyCode == 13 ||
                        // Allow: Ctrl+A
                            (event.keyCode == 65 && event.ctrlKey === true) ||
                        //Cut
                         (event.keyCode == 88 && event.ctrlKey === true) ||
                        //Copy
                         (event.keyCode == 67 && event.ctrlKey === true) ||
                        // Allow: home, end, left, right
                            (event.keyCode >= 35 && event.keyCode <= 39)) {
                        // let it happen, don't do anything
                        return;
                    }
                    else {
                        // Ensure that it is a number and stop the keypress
                        if (event.shiftKey || (event.keyCode < 48 || event.keyCode > 57) && (event.keyCode < 96 || event.keyCode > 105)) {
                            event.preventDefault();
                        }
                    }
                }
            });
        }

        return controlId;
    };

    $.fn.ValidationNumericFloat = function () {
        var controlId = this;

        if ($(controlId) !== undefined) {
            $(controlId).bind("paste", function () {
                setTimeout(function () {
                    try {
                        var tempValue = $.trim($(controlId).val());

                        if (Expressions.NumericOnly.test($(controlId).val()) === false) {
                            $(controlId).val("").focus();
                            return false;
                        }
                    } catch (e) { }
                }, 10);

            }).bind("keydown blur", function (event) {
                //console.log('keyCode:' + event.keyCode + ' ctrlKey:' + event.ctrlKey);
                //paste event handle here
                if (event.keyCode == 86 && event.ctrlKey === true) {

                    setTimeout(function () {
                        try {
                            var tempValue = $.trim($(controlId).val());
                            if (Expressions.NumericOnly.test($(controlId).val()) === false) {
                                $(controlId).val("").focus();
                                return false;
                            }
                        } catch (e) { }
                    }, 10);
                }
                else {
                    if (event.keyCode == 46 || event.keyCode == 8 || event.keyCode == 9 || event.keyCode == 27 || event.keyCode == 13 ||
                        // Allow: Ctrl+A
                            (event.keyCode == 65 && event.ctrlKey === true) ||
                        //Cut
                         (event.keyCode == 88 && event.ctrlKey === true) ||
                        // Allow decimal point
                        (event.keyCode == 110) || (event.keyCode == 190) ||
                        //Copy
                         (event.keyCode == 67 && event.ctrlKey === true) ||
                        // Allow: home, end, left, right
                            (event.keyCode >= 35 && event.keyCode <= 39)) {
                        // let it happen, don't do anything
                        return;
                    }
                    else {
                        // Ensure that it is a number and stop the keypress
                        if (event.shiftKey || (event.keyCode < 48 || event.keyCode > 57) && (event.keyCode < 96 || event.keyCode > 105)) {
                            event.preventDefault();
                        }
                    }
                }
            });
        }

        return controlId;
    };

})(jQuery);



//function RefreshKendoChart(controlId) {
//    try {
//        $(controlId).data("kendoChart").dataSource.read().refresh();
//    } catch (e) { }
//}
//function RefreshKendoGrid(controlId) {
//    try {
//        $(controlId).data("kendoGrid").dataSource.read();

//    } catch (e) { }
//}

function TogglePopup(toggleOn, toggleTo) {
    $(toggleOn).click(function () {
        $(toggleTo).toggle();//"slow"
        if ($(this).hasClass("fa-plus-square-o")) {
            $(this).removeClass("fa-plus-square-o").addClass("fa-minus-square-o");
        }
        else {
            $(this).removeClass("fa-minus-square-o").addClass("fa-plus-square-o");
        }
    });
}



var windowId, timerWindow;
function openPopup(url) {//, windowId, timerWindow) {
    if (windowId && !windowId.closed) { //checks to see if window is open
        windowId.focus();
    } else {
        windowId = window.open(url, "_blank", "width=810,height=600,menubar=no,toolbar=no");
        windowId.focus();
        timerWindow = setInterval(function () {
            callback(windowId);
        }, 1000);
    }
}

function callback() {//windowId) {
    if (windowId && windowId.closed) {
        clearInterval(timerWindow);
        //alert('popup window is closed.');
        //window.location.reload();
    }
}

//function openPopupWindow(url, windowId, timerWindow) {
//    if (windowId && !windowId.closed) { //checks to see if window is open
//        windowId.focus();
//    } else {
//        windowId = window.open(url, "_blank", "width=810,height=600,menubar=no,toolbar=no");
//        windowId.focus();
//        timerWindow = setInterval('callback(windowId)', 1000);
//    }
//}

//function callbackWindow(windowId,timerWindow) {
//    if (windowId && windowId.closed) {
//        clearInterval(timerWindow);
//        //alert('popup window is closed.');
//        //window.location.reload();
//    }
//}

//-------------------------- Start: ENCODING RELATED CODE ---------------------------------//

try {
    var key = CryptoJS.enc.Utf8.parse('8080808080808080');
    var iv = CryptoJS.enc.Utf8.parse('8080808080808080');

    function Encrypt(value) {
        var encryptedData = CryptoJS.AES.encrypt(CryptoJS.enc.Utf8.parse(value), key,
        {
            keySize: 128 / 8,
            iv: iv,
            mode: CryptoJS.mode.CBC,
            padding: CryptoJS.pad.Pkcs7
        });

        return encryptedData;
    }
} catch (e) {

}

//--------------get cookie value ----------------
//function getCookie(cname) {
//    var name = cname + "=";
//    var ca = document.cookie.split(';');
//    for (var i = 0; i < ca.length; i++) {
//        var c = ca[i];
//        while (c.charAt(0) == ' ') c = c.substring(1);
//        if (c.indexOf(name) == 0) return c.substring(name.length, c.length);
//    }
//    return "";
//}

//--------------get current user role ----------------
function IsAdmin() {
    if ($("#hfAdminRole") !== undefined) {
        if ($("#hfAdminRole").val() == "Admin") {
            return true;
        }
    }
    return false;
}

function IsBusinessAssociate() {
    if ($("#hfBusinessAssociateRole") !== undefined) {
        if ($("#hfBusinessAssociateRole").val() == "BusinessAssociate") {
            return true;
        }
    }
    return false;
}
function IsManager() {
    if ($("#hfManagerRole") !== undefined) {
        if ($("#hfManagerRole").val() == "Manager") {
            return true;
        }
    }
    return false;
}
function IsCandidate() {
    if ($("#hfCandidateRole") !== undefined) {
        if ($("#hfCandidateRole").val() == "Candidate") {
            return true;
        }
    }
    return false;
}

function MultiSelectDropdown(arr, ddlIds) {

    var $target = $(event.currentTarget),
            val = $target.attr('data-value'),
            $inp = $target.find('input'),
            idx;

    if ((idx = arr.indexOf(val)) > -1) {
        arr.splice(idx, 1);
        setTimeout(function () { $inp.prop('checked', false) }, 0);
    } else {
        arr.push(val);
        setTimeout(function () { $inp.prop('checked', true) }, 0);
    }
    
    $(event.target).blur();

    $('#' + ddlIds + '').val(arr.join(","));
    //console.log(arr.join(","));
            
    return false;
}


$(document).ready(function () {      

    $('.callLoader').click(function (event) {        
        if (!event.ctrlKey) {
            $('#wait').show(); //this will be call when click without ctrl key
        }        
    });

    $(window).load(function () {
        // this code will run after all other $(document).ready() scripts
        // have completely finished, AND all page elements are fully loaded.        
        $('#wait').hide();
    });

    
});


function startTime() {    
    
    if (s >= 0) {       
        s++;
        if (s > 59) {
            s = 0;
            m++;            
        }
        if (m > 59) {
            m = 0;
            h++;
        }
        if (h > 23) {
            h = 0;
        }
        
        m = checkTime(parseInt(m));
        s = checkTime(s);        
        
        var time = h + ":" + m + ":" + s;
        
        var tmp = globalCurrentDate + " - " + currentDay + " - " + time;
        $('#digitalClock').text(tmp);
    }
    var t = setTimeout(startTime, 1000);   
}

function checkTime(i) {
    if (i < 10) { i = "0" + i };  // add zero in front of numbers < 10
    return i;
}


function ServiceGroup(tmpServicesGroup) {
    $('<form action="/Job/JobSearch?ServicesGroups=' + tmpServicesGroup + '" class="form-horizontal" enctype="multipart/form-data" method="post" role="form" novalidate="novalidate"></form>').appendTo('body').submit();
}