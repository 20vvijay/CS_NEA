
const itemForm = document.getElementById('item-form');


if (itemForm) {

    const editButtons = document.querySelectorAll('[data-edit]');
    const itemEditButton = document.getElementById('item');
    const saveButton = document.getElementsByClassName('btn btn-primary align-self-start');

    itemEditButton.addEventListener('click', itemEditClickHandler);
    saveButton[0].addEventListener('click', saveClickHandler);
    editButtons.forEach(function (button) {
        addPerItemEventListener(button);
    });

    // aka, after an item is chosen on the form at the bottom of the page
    const item = document.getElementById("item");
    const price = document.getElementById("price");
    const discount = document.getElementById("discount");
    const printed = document.getElementById("printed");
    const error = document.getElementById("save-error");

}

function addPerItemEventListener(editButton) {
    editButton.addEventListener('click', editRowClickHandler);
    console.log("Added Event Listener");
}

function editRowClickHandler(event) {
    const row = event.target.parentElement.parentElement;
    console.log(row);


    const itemId = row.dataset.itemId;
    // const label = event.target.ariaLabel.substring(5);
    const itemPrice = row.dataset.price;
    const itemDiscount = row.dataset.discount;
    console.log(discount);

    item.value = itemId;
    price.value = itemPrice;
    discount.value = itemDiscount;
}

function itemEditClickHandler(event){
    price.value = 0;
    discount.value = 0;
}

function saveClickHandler(event) {
    console.log(item.value);
    console.log(price.value);
    console.log(discount.value);
}

