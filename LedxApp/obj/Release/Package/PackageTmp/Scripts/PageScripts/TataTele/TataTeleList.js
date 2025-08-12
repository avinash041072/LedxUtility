var btnSearch = "#btnSearch", txtSearch = "#txtSearch",  grdController = "#grdController1", table;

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
            url: "/RegisteredUsers/GetRegUsersMasterList",
            data: function (d) {
                
                return JSON.stringify({ parameters: d, search: $(txtSearch).val() });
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
           
           // { data: "Id" },
            { data: "UserName" },
            //{ data: "userid" },
          
            //{ data: "registrationdate", index: "registrationdate", width: 80, formatter: "date", formatoptions: { newformat: "Y-m-d" } },

           { data: "Regdate" },
            { data: "useremail" },
            { data: "MobileNoForMatching" },
            { data: "DuplicateMobileNo" },
            { data: "Totaloutbounduser" },
            { data: "Totalinbounduser" },
           
            {
                "targets": -1,
                "data": null,
                "render": function (data, type, row) {

                    var html = "";
                   // html += "<a href='/RegisteredUsers/GetTataOutboundListbyUserid?userid=" + row.userid + "' class='Show-ControllerDetail' title='Edit Controller'>Tata outbound User </a>";

                    html += "<a href='/RegisteredUsers/GetTataOutboundListbyUserid?userid=" + row.userid + "' class='btn btn-primary' style = 'margin - top: 10px;' title='Edit Controller'>Tata outbound User </a>";
                  
                    return html;
                },
                //To disable sorting for this column.
                bSortable: false
            },
        ],
        searching: false,
        paging: true,
        lengthMenu: Grid.lengthMenu,
        
    });

}

