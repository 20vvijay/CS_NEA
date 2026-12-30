
const itemForm = document.getElementById('item-form');

if (itemForm) {

    const item = document.getElementById('item');
    const price = document.getElementById('price');
    const discount = document.getElementById('discount');
    const tickBox = document.getElementsByClassName('form-check-input')[0];

    const editButtons = document.querySelectorAll('[data-edit]');
    const itemEditButton = document.getElementById('item');
  
    itemEditButton.addEventListener('click', itemEditClickHandler);

    itemForm.addEventListener("submit", saveClickHandler);
    
    editButtons.forEach(function (button) {
        addPerItemEventListener(button);
    });

    function addPerItemEventListener(editButton) {
    editButton.addEventListener('click', editRowClickHandler);
    console.log("Added Event Listener");
    }

    function editRowClickHandler(event) {
    const row = event.target.parentElement.parentElement;
    const itemId = row.dataset.itemId;
    // const label = event.target.ariaLabel.substring(5);
    const itemPrice = row.dataset.price;
    const itemDiscount = row.dataset.discount;

    item.value = itemId;
    price.value = itemPrice;
    discount.value = itemDiscount;
    }
    
    function itemEditClickHandler(){
        price.value = 0;
        discount.value = 0;
    }

    function saveClickHandler(event) {
        event.preventDefault();

            const data = {
            itemId: Number(item.value),
            price: price.valueAsNumber,
            discountPercent: discount.valueAsNumber,
            isRetailPricePrinted: tickBox.checked
        };

        sendToApi(data).then(() => {
           windows.location.reload();
        });
    }
}


async function sendToApi(data){
        
    const url = document.querySelector('[data-url]').dataset.url;
    console.log(url);
    await fetch(url, {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
        },
        body: JSON.stringify(data) // URL‑encoded string
    });
}
