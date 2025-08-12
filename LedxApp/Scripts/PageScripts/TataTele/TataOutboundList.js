var btnSearch = "#btnSearch", txtSearch = "#txtSearch", grdController = "#grdController3", table;
var UserId = "#UserId";

$(document).ready(function () {

    //alert('Call');

    //alert($(UserId).val());
    

    $(btnSearch).click(function () {
        table.draw();
    });
    $(txtSearch).keypress(function (e) {
        var key = e.which;
        if (key == 13) {
            table.draw();
        }
    });
   
    FillControllerGrid();
});

function FillControllerGrid() {
   // alert($(UserId).val());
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
            url: "/RegisteredUsers/GetTataOutboundListbyUserid1",
            data: function (d) {
               
                return JSON.stringify({ parameters: d, search: $(txtSearch).val(), userid: $(UserId).val() });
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
        
            { data: "calltype" },
            { data: "Status" },
            { data: "CallDateTime" },
            { data: "CallDuration" },
            { data: "InboundDuration" },
            { data: "OutboundDuration" },
           
        ],
        searching: false,
        paging: true,
        lengthMenu: Grid.lengthMenu,

    });

}

