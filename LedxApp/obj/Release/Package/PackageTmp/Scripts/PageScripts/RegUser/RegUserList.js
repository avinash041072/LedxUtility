var btnSearch = "#btnSearch", txtSearch = "#txtSearch", txtStatus = "#Status", grdController = "#grdController", table;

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
            url: "/RegisteredUsers/RegisteredUserList",
            data: function (d) {
                //return JSON.stringify({ parameters: d, search: $(txtSearch).val(), searchInFields: "" });
                return JSON.stringify({ parameters: d, search: $(txtSearch).val(), status: $(txtSearch).val() });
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

      
            { data: "Id" },
            { data: "UserId" },
            { data: "DisplayName" },
            { data: "UserEmail" },
            { data: "MobileNo", bSortable: false },
            
          
            {
                "targets": -1,
                "data": null,
                "render": function (data, type, row) {

                    var html = "";
                    html += "<a href='/MailModo/GetMailModoTransactionalListByuserid?UserId=" + row.UserId + "' class='Show-ControllerDetail' title='Edit Controller'>Mail Modo transaction </a>";
                  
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

