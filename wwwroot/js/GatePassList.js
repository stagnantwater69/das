$(document).ready(function () {

    // Handle gate pass selection
    $(".select-gatepass").on("change", function () {
        // Reset all approver cards when switching gate pass
        $(".approver-card .status-icon").empty();
    });

    // Handle Approve / Reject buttons
    $(".approve-btn, .reject-btn").on("click", function () {
        let button = $(this);
        let decision = button.hasClass("approve-btn") ? "Approved" : "Rejected";

        // Get gatePassId from selected radio button
        let gatePassId = $("input[name='selected-gatepass']:checked").data("gatepass-id");
        if (!gatePassId) {
            alert("Please select a gate pass first.");
            return;
        }

        // Get approver name from data attribute
        let approverName = button.closest(".approver-card").data("approver");

        // Get Anti-forgery token
        let token = $('#approver-form input[name="__RequestVerificationToken"]').val();

        $.ajax({
            url: '/GatePass/UpdateApproverDecision',
            type: 'POST',
            data: {
                id: gatePassId,
                approverName: approverName,
                decision: decision,
                __RequestVerificationToken: token
            },
            success: function (response) {
                if (response.success) {
                    // ✅ Update approver card
                    let card = button.closest(".approver-card");
                    card.find(".status-icon").html(
                        decision === "Approved"
                            ? '<span class="text-success fw-bold">✔ Approved</span>'
                            : '<span class="text-danger fw-bold">✘ Rejected</span>'
                    );

                    // ✅ Refresh gate pass status in table
                    refreshGatePassStatus(gatePassId);
                } else {
                    alert("Failed to update decision.");
                }
            },
            error: function (xhr) {
                console.error("Error:", xhr.responseText);
                alert("An error occurred while saving.");
            }
        });
    });

    // Function to refresh gate pass status in table
    function refreshGatePassStatus(gatePassId) {
        $.ajax({
            url: '/GatePass/GetStatus',
            type: 'GET',
            data: { id: gatePassId },
            success: function (status) {
                $(`tr[data-id='${gatePassId}'] .status-cell`).text(status);
            },
            error: function () {
                console.error("Could not refresh status.");
            }
        });
    }
});
