// // Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// // for details on configuring this project to bundle and minify static web assets.

// // Write your JavaScript code.

// const requestGrid = document.getElementById("procurement-request-grid");

// // The grid is missing when there are no items to choose from.
// if (requestGrid) {
//     const rowTemplate = requestGrid.querySelector("[data-request-row]").cloneNode(true);
//     // The first row may have errors from the server, which new rows should not copy.
//     rowTemplate.querySelectorAll(".field-validation-error").forEach(message => message.remove());
//     rowTemplate.querySelectorAll(".input-validation-error").forEach(field => field.classList.remove("input-validation-error"));
//     const addRowButton = document.getElementById("add-row");

//     // Numbers the rows from 0 with no gaps, which MVC needs to read them back as a list.
//     function updateRowIndices() {
//         const rows = requestGrid.querySelectorAll("[data-request-row]");
//         rows.forEach((row, index) => {
//             row.querySelectorAll("[data-field]").forEach(field => {
//                 field.name = `Items[${index}].${field.dataset.field}`;
//             });
//         });
//     }

//     // Stops an item that is chosen in one row from being chosen in another.
//     function updateItemOptions() {
//         const selects = [...requestGrid.querySelectorAll("select")];
//         const chosen = selects.map(select => select.value);
//         selects.forEach(select => {
//             for (const option of select.options) {
//                 option.disabled = option.value !== "" && option.value !== select.value && chosen.includes(option.value);
//             }
//         });

//         const itemCount = rowTemplate.querySelectorAll("optgroup option").length;
//         addRowButton.disabled = selects.length >= itemCount;
//     }

//     addRowButton.addEventListener("click", function () {
//         const row = rowTemplate.cloneNode(true);
//         row.querySelectorAll("[data-field]").forEach(field => field.value = "");

//         requestGrid.appendChild(row);
//         updateRowIndices();
//         updateItemOptions();
//         row.querySelector("select").focus();
//     });

//     requestGrid.addEventListener("click", function (event) {
//         const deleteButton = event.target.closest("[data-delete-row]");
//         if (deleteButton) {
//             deleteButton.closest("[data-request-row]").remove();
//             updateRowIndices();
//             updateItemOptions();
//         }
//     });

//     requestGrid.addEventListener("change", updateItemOptions);
//     updateItemOptions();
// }