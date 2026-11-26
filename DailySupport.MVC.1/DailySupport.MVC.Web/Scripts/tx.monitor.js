$(document).ready(function () {
    $("input[id='bu']").click(function () {
        var SelectedMenuId = $('#smid').val();
        const id = $("input[id='bu']:checked").val();
        if (SelectedMenuId == 0) {            
            window.location = "/Home/Index/" + id + "/0";
        }
        else if (SelectedMenuId == 1)
        {
            window.location = "/CQProjectCode/Index/" + id + "/1";
        }
        else {
            var SelectedBusinessUnitId = $("input[id='bu']:checked").val();
            $('#suid').val(SelectedBusinessUnitId);
            $('form #suid').val(SelectedBusinessUnitId);
        }
    });
});

function ChangeMoveJobSelection() {
    var jobname = $('#mjob').val();
    var SelectedBusinessUnitId = $("input[id='bu']:checked").val(); 
    $.get('/Home/GetTheMoveJobLog/' + jobname + '/' + SelectedBusinessUnitId)
        .done(function (data) {
            $("#moveJobLog").html(""); // clear before appending new list 
            $("#moveJobLog").append("<table border='1'><tr><th>Id</th><th>BatchName</th><th>ProgramId</th><th>DataCount</th><th>ExecuteStartTime</th><th>ExecuteEndTime</th><th>Status</th></tr>");
            $.each(data, function (key, value) {
                //console.log(key + ' ' + value.BatchName);
                $("#moveJobLog").append("<tr><td>"
                    + value.Id + "</td><td>"
                    + value.BatchName + "</td><td>"
                    + value.ProgramId + "</td><td>"
                    + value.DataCount + "</td><td>"
                    + value.ExecuteStartTime + "</td><td>"
                    + value.ExecuteEndTime + "</td><td>"
                    + value.Status + "</td></tr>");
            });
            $("#moveJobLog").append("</table>");
        })
        .fail(function (data) {
            alert(data);
        });
}



function ChangeAdoraJobSelection() {
    var JobTypeId = $('#ajob').val();
    var SelectedBusinessUnitId = $("input[id='bu']:checked").val(); 
    $.get('/Home/GetTheAdoraJobLog/' + JobTypeId + '/' + SelectedBusinessUnitId)
        .done(function (data) {
            $("#adoraJobLog").html(""); // clear before appending new list 
            $.each(data, function (key, value) {
                $("#adoraJobLog").append("<tr><td>"
                    + value.StartTime + "</td><td>"
                    + value.EndTime + "</td><td>"
                    + value.BatchType + "</td><td>"
                    + value.Status + "</td></tr>");
            });
        })
        .fail(function (data) {
            alert(data);
        });
}