// // Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// // for details on configuring this project to bundle and minify static web assets.

// // Write your JavaScript code.

// const requestGrid = document.getElementById("procurement-request-grid");
// const rowTemplate = requestGrid.querySelector("[data-request-row]").cloneNode(true);

// function validateRowInput(row) {
//     const item = row.querySelector("select");
//     const quantity = row.querySelector("input");

//     if (!item.reportValidity() || !quantity.reportValidity()) {
//         return;
//     }

//     item.disabled = true;
//     quantity.readOnly = true;
//     row.querySelector("[data-commit-row]").disabled = true;
// }

// document.getElementById("add-row").addEventListener("click", function () {
//     const row = rowTemplate.cloneNode(true);
//     const item = row.querySelector("select");
//     const quantity = row.querySelector("input");
//     const enterButton = row.querySelector("[data-commit-row]");

//     item.disabled = false;
//     item.value = "";
//     quantity.readOnly = false;
//     quantity.value = "";
//     enterButton.disabled = false;
//     row.querySelector("[data-delete-row]").disabled = false;

//     requestGrid.appendChild(row);
//     item.focus();
// });

// requestGrid.addEventListener("click", function (event) {
//     const deleteButton = event.target.closest("[data-delete-row]");
//     if (deleteButton) {
//         deleteButton.closest("[data-request-row]").remove();
//         return;
//     }

//     const button = event.target.closest("[data-commit-row]");
//     if (button) {
//         commitRow(button.closest("[data-request-row]"));
//     }
// });

// requestGrid.addEventListener("keydown", function (event) {
//     if (event.key === "Enter" && event.target.matches("input")) {
//         event.preventDefault();
//         commitRow(event.target.closest("[data-request-row]"));
//     }
// });