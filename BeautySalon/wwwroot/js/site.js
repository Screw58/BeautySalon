document.addEventListener("DOMContentLoaded", () => {

    const dateInput =
        document.querySelector("#ReservationDate");

    if (dateInput) {
        const today =
            new Date().toISOString().split("T")[0];

        dateInput.min = today;
    }
});