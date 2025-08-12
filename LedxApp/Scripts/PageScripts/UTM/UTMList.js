var txtSearch = "#txtSearch", grdController = "#grdController", table;

 

$(document).ready(function () {

    //alert('Call');

    $(btnSearch).click(function () {
        table.draw();
    });
    $(txtSearch).keypress(function (e) {
        var key = e.which;
        if (key == 13) {
            table.draw();
        }
    });

    //$("#btnSaveDisplayData").click(function () {
    //    parent.$.colorbox.close();
    //    parent.location.reload();
    //})

    //$("#btnSave").click(function () {
    //    parent.$.colorbox.close();
    //    parent.location.reload();
    //})

    FillControllerGrid();
});

function FillControllerGrid() {

    table = $(grdController).DataTable({
        processing: true,
        serverSide: true,
        bDestroy: true,
        scrollX: true,
        //default order by
        order: [[0, "desc"]],
        sDom: Grid.sDom,
        ajax: {
            type: "POST",
            contentType: "application/json",
            //async: false,
            url: "/UTM/GetUTMList",
            data: function (d) {
                return JSON.stringify({ parameters: d, search: $(txtSearch).val(), searchInFields: ""});
            }
        },
        columns: [
          {
              "data": null,
              "className": 'hide',
              "render": function (data, type, row) {
                  return "";
              },
              visible: false
          },
            //{
            //    "targets": -1,
            //    "data": null,
            //    "render": function (data, type, row) {

            //        var html = "";
            //        html += "<a href='/Account/_UserDetails?UserId=" + row.Id + "' class='Show-UserDetail' title='View User Details'>" + row.UserName + "</a>";

            //        return html;
            //    },
            //    //To disable sorting for this column.
            //    // bSortable: false
            //}, WorkingMode, WorkingStatus, IsActive, CreatedDate, ModifiedDate
            { data: "UTMId"},
            { data: "Owner" },
            { data: "Campaign" },
            { data: "UTMCategory", bSortable: false },
            { data: "UTMSource", bSortable: false },
            { data: "UTMMedium", bSortable: false },
            //{ data: "status", bSortable: false },
            //{ data: "utm_date", bSortable: false },
            { data: "UTMDepartment" },
            //{ data: "CreatedDate" },
            //{ data: "utm_link" },
            {
                 "targets": -1,
                 "data": null,
                 "render": function (data, type, row) {

                     var html = "";
                     html += "<a href='/UTM/EditUTM?Id=" + row.Id + "' class='Show-ControllerDetail' title='Edit Controller'>Edit | </a>";
                     html += "<a href='/UTM/ViewUTM?UnitId=" + row.Id + "' class='fa fa-edit' title='Edit Display Data'>View</a>";
                     //html += " <a href='javascript:void(0);' onclick='ActiveOrInactiveController(\"" + row.Id + "\",\"" + row.IsActive + "\",\"" + row.UnitName + "\")'>";
                     //if (row.IsActive == true) {
                     //    html += "<span class='fa fa-ban' title='Deactivate Controller'></span>";
                     //}
                     //else if (row.IsActive == false) {
                     //    html += "<span class='fa fa-check' title='Activate Controller'></span>";
                     //}
                     //html += "</a>";
                     return html;
                 },
                 //To disable sorting for this column.
                 bSortable: false
             },
        ],
        searching: false,
        paging: true,
        lengthMenu: Grid.lengthMenu,
        //fnDrawCallback: function (oSettings) {
        //    $(".Show-ControllerDetail").colorbox({
        //        iframe: true,
        //        width: "60%",
        //        height: "50%",
        //        scrolling: true,
        //        fixed: true,
        //        rel: 'my_iframes'
        //    });
            //$(".Show-DisplayDataDetail").colorbox({
            //    iframe: true,
            //    width: "60%",
            //    height: "50%",
            //    scrolling: true,
            //    fixed: true,
            //    rel: 'my_iframes'
            //});
       // }
    });

}

//$("#btnSave").click(function () {
//    alert("T1");
//    $.ajax({
//        url: "/ListPages/EditController",
//        data: { 'Id': Id, 'IsActive': IsActive },
//        async: false,
//        type: "GET",
//        cache: false,
//        dataType: "JSON",
//        contentType: "application/json",
//        success: function (responseData) {
//            if (responseData.status == "Success") {
//                window.location.href = "/ListPages/ControllerList";
//            }

//            SetMessage(responseData.message, responseData.status);
//            //} else {
//            //    SetMessage(responseData.message, responseData.status);
//            //}
//        }
//    });
//})

//function ActiveOrInactiveController(Id, IsActive, FullName) {

//    var confirmMessge = "";
//    if (IsActive == 'true') {
//        confirmMessge = "Are you sure you want to deactivate " + FullName + " controller?";
//    }
//    else {
//        confirmMessge = "Are you sure you want to activate " + FullName + " controller?";
//    }
//    if (confirm(confirmMessge)) {
//        $.ajax({
//            url: "/ListPages/ActiveInactiveController",
//            data: { 'Id': Id, 'IsActive': IsActive },
//            async: false,
//            type: "GET",
//            cache: false,
//            dataType: "JSON",
//            contentType: "application/json",
//            success: function (responseData) {
//                if (responseData.status == "Success") {
//                    FillControllerGrid();
//                }

//                SetMessage(responseData.message, responseData.status);
//                //} else {
//                //    SetMessage(responseData.message, responseData.status);
//                //}
//            }
//        });
//    }
//}

//function DeleteUser(Id) {

//    if (confirm("Are you sure you want to delete user?")) {
//        $.ajax({
//            url: "/Account/DeleteUser",
//            data: { 'Id': Id },
//            type: "GET",
//            cache: false,
//            dataType: "JSON",
//            contentType: "application/json",

//            success: function (responseData) {
//                if (responseData.status == "Success") {
//                    FillControllerGrid();
//                }
//                SetMessage(responseData.message, responseData.status);
//            }
//        });
//    }
//}


