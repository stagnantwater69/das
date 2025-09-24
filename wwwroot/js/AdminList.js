$(document).ready(function () {

    // Handle reservation selection
    $(".select-reservation").on("change", function () {
        // Reset all approver cards when switching reservations
        $(".approver-card .status-icon").empty();
    });

    // Handle Approve / Reject buttons
    $(".approve-btn, .reject-btn").on("click", function () {
        let button = $(this);
        let decision = button.hasClass("approve-btn") ? "Approved" : "Rejected";

        // Get reservationId from selected radio button
        let reservationId = $("input[name='selected-reservation']:checked").data("reservation-id");
        if (!reservationId) {
            alert("Please select a reservation first.");
            return;
        }

        // Get approver name from data attribute
        let approverName = button.closest(".approver-card").data("approver");

        // Get Anti-forgery token
        let token = $('#approver-form input[name="__RequestVerificationToken"]').val();

        $.ajax({
            url: '/Reservation/UpdateApproverDecision',
            type: 'POST',
            data: {
                id: reservationId,
                approverName: approverName,
                decision: decision,
                __RequestVerificationToken: token
            },
            success: function (response) {
                if (response.success) {
                    // ✅ Update button states
                    let card = button.closest(".approver-card");
                    card.find(".status-icon").html(
                        decision === "Approved"
                            ? '<span class="text-success fw-bold">✔ Approved</span>'
                            : '<span class="text-danger fw-bold">✘ Rejected</span>'
                    );

                    // ✅ Refresh reservation status in table
                    refreshReservationStatus(reservationId);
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

    // Function to refresh reservation status cell in table
    function refreshReservationStatus(reservationId) {
        $.ajax({
            url: '/Reservation/GetStatus',
            type: 'GET',
            data: { id: reservationId },
            success: function (status) {
                $(`tr[data-id='${reservationId}'] .status-cell`).text(status);
            },
            error: function () {
                console.error("Could not refresh status.");
            }
        });
    }
});
