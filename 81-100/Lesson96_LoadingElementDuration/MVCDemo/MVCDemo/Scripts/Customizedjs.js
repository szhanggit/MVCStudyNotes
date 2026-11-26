function ClearResults() {
    $("#divStudents").empty();
}

function Validate() {
    if (condition) {
        return true;
    }
    else {
        return false;
    }
} 

function CountRows() {
    alert(($("#tableStudents tr").length - 1) + 'rows retrieved');
}