$(document).ready(function () {

    // Handle locker selection
    $(".select-locker").on("change", function () {
        $(".approver-card .status-icon").empty();
    });

    // Handle Approve / Reject buttons
    $(".approve-btn, .reject-btn").on("click", function () {
        let button = $(this);
        let decision = button.hasClass("approve-btn") ? "Approved" : "Rejected";

        // Get lockerId from selected radio button
        let lockerId = $("input[name='selected-locker']:checked").data("locker-id");
        if (!lockerId) {
            alert("Please select a locker request first.");
            return;
        }

        // Get approver name from data attribute
        let approverName = button.closest(".approver-card").data("approver");
        if (!approverName) {
            alert("Approver information is missing.");
            return;
        }

        // Get Anti-forgery token
        let token = $('#approver-form input[name="__RequestVerificationToken"]').val();
        if (!token) {
            console.warn("Anti-forgery token missing. Make sure your form has @Html.AntiForgeryToken()");
        }

        $.ajax({
            url: '/LockerRequest/UpdateApproverDecision',
            type: 'POST',
            data: {
                id: lockerId,
                approverName: approverName,
                decision: decision,
                __RequestVerificationToken: token
            },
            success: function (response) {
                if (response.success) {
                    let card = button.closest(".approver-card");
                    card.find(".status-icon").html(
                        decision === "Approved"
                            ? '<span class="text-success fw-bold">✔ Approved</span>'
                            : '<span class="text-danger fw-bold">✘ Rejected</span>'
                    );

                    refreshLockerStatus(lockerId);
                } else {
                    // Show detailed server message if available
                    alert("Failed to update decision: " + (response.message || "Unknown error"));
                    console.error("Server response:", response);
                }
            },
            error: function (xhr) {
                console.error("AJAX error:", xhr.responseText);
                alert("An error occurred while saving. See console for details.");
            }
        });
    });

    // Refresh locker request status in table
    function refreshLockerStatus(lockerId) {
        $.ajax({
            url: '/LockerRequest/GetStatus',
            type: 'GET',
            data: { id: lockerId },
            success: function (status) {
                $(`tr[data-id='${lockerId}'] .status-cell`).text(status);
            },
            error: function () {
                console.error("Could not refresh status for lockerId:", lockerId);
            }
        });
    }
});
