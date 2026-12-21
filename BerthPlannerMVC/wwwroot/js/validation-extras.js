// Extra client side validation for the berth request and the process request forms.
/*
The same rules are also checked in the C# code (RequestViewModel and ProcessRequestViewModel),
so the user gets the message before the form is sent, and the server still protects the data.
*/



$(function () {
    if (!$.validator) { return; }        

    // departure must be after arrival
    $.validator.addMethod("afterarrival", function (value, element) {
        var arrival = $("#ArrivalTime").val();
        if (!value || !arrival) { return true; }       
        return new Date(value) > new Date(arrival);
    }, "Departure must be after arrival.");

    // arrival must be in the future
    $.validator.addMethod("futuredate", function (value, element) {
        if (!value) { return true; }
        return new Date(value) > new Date();
    }, "Arrival must be in the future.");

    // a reason is needed when the supervisor rejects a request
    $.validator.addMethod("rejectnote", function (value, element) {
        if ($("#Decision").val() !== "2") { return true; }    
        return value.trim().length >= 5;
    }, "Please enter a rejection reason (at least 5 characters).");

    // berth request form
    if ($("#ArrivalTime").length && $("#DepartureTime").length) {
        $("#ArrivalTime").rules("add", { futuredate: true });
        $("#DepartureTime").rules("add", { afterarrival: true });

        // check the departure again when the arrival changes
        $("#ArrivalTime").on("change", function () {
            if ($("#DepartureTime").val()) { $("#DepartureTime").valid(); }
        });
    }

    // approve / reject form
    if ($("#Decision").length && $("#Note").length) {
        $("#Note").rules("add", { rejectnote: true });

        // check the note again when the decision changes
        $("#Decision").on("change", function () { $("#Note").valid(); });
    }
});
