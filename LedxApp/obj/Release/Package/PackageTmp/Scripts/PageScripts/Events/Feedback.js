var btnSearch ="#btnSearch", txtSearch = "#Search", grdController = "#grdController", table;

 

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
   /* alert('Call');*/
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
            url: "/Events/GetFeedbackList",
            data: function (d) {
                //return JSON.stringify({ parameters: d, search: $(txtSearch).val(), searchInFields: ""});
                return JSON.stringify({ parameters: d, search: "", searchInFields: "" });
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
            { data: "FinalStatus"},
            { data: "FBITP" },
            { data: "FBITE" },
            { data: "FullName", bSortable: false },
            { data: "Email", bSortable: false },
            { data: "Phone", bSortable: false },
            { data: "College", bSortable: false },
            { data: "EventName", bSortable: false },
            { data: "Notes" },
            //{
            //     "targets": -1,
            //     "data": null,
                
            //     //To disable sorting for this column.
            //     bSortable: false
            // },
        ],
        fnRowCallback: function (nRow, aData, iDisplayIndex, iDisplayIndexFull) {
            //alert(aData.FinalStatus);
            if (aData.FinalStatus > 7) {
                $('td', nRow).css('background-color', '#8AFF8A');
            } 
            else if (aData.FinalStatus > 4 && aData.FinalStatus < 8) {
                $('td', nRow).css('background-color', '#FFFF8A');
            } 
            else if (aData.FinalStatus > 1 && aData.FinalStatus < 5) {
                $('td', nRow).css('background-color', '#8A8AFF');
            } 
            else {
                $('td', nRow).css('background-color', '#FF9A8A');
            } 
        },
        searching: false,
        paging: true,
        lengthMenu: Grid.lengthMenu,
    });

}
