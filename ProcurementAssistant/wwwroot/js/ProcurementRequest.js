// // Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// // for details on configuring this project to bundle and minify static web assets.

const procurementGrid = document.getElementById('procurement-request-grid');
const rowTemplate = procurementGrid.querySelector('[data-request-row]').cloneNode(true);
const templateFields = rowTemplate.querySelectorAll('[data-field]');
templateFields.forEach(function (field) {

    console.log(field);
    console.log(field.value);
    field.value = "";

});


try {

    // The first row may have errors from the server, which new rows should not copy.
    
    document.getElementById('add-row').addEventListener('click', addRowClickHandler);
    const rows = procurementGrid.querySelectorAll('[data-request-row]');
    rows.forEach(function (row, index) {
        addPerItemEventListener(row);
    });

}
catch (error) {
    console.log(`Add event listener setup error: ${error}`);
}

function addRowClickHandler() {
    const newRow = rowTemplate.cloneNode(true);
    procurementGrid.appendChild(newRow);
    addPerItemEventListener(newRow);
    reIndexing();
}


function deleteRowClickHandler(event) {
    event.target.closest('[data-request-row]').remove();
    reIndexing();
}

function addPerItemEventListener(newRow) {
    newRow.querySelector('[data-delete-row]').addEventListener('click', deleteRowClickHandler);
}


function reIndexing() {
    const rows = procurementGrid.querySelectorAll('[data-request-row]');
    rows.forEach(function (row, index) {
        row.querySelectorAll('[data-field]').forEach(function (dataField) {
            const part = dataField.name.substring(dataField.name.indexOf(']'));
            dataField.name = `Items[${index.toString()}${part}`;
        })
    });
}