function onClickBox(id, status) {
    if (status !== "Available") {
        alert("This slot is already booked!");
        return;
    }

    // 1. Remove 'active' class from all boxes
    //document.querySelectorAll('.box-sch').forEach(box => {
    //    box.classList.remove('active-selection');
    //});

    //// 2. Add 'active' class to the clicked box
    //element.classList.add('active-selection');

    // 3. Save the ID to the hidden input
    //document.getElementById(id).value = id;

    //console.log("Selected Slot ID:", id);
}