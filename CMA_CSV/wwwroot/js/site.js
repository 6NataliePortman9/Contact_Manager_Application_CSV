// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
<script>
    function editRecord(id, column, oldValue, button) {
            const newValue = prompt(`Edit ${column}:`, oldValue);
    if (newValue === null) return;

    fetch('/Home/EditRecord', {
        method: 'POST',
    headers: {
        'Content-Type': 'application/json',
    'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]').value
                },
    body: JSON.stringify({id: id, column: column, newValue: newValue })
            })
            .then(res => res.json())
            .then(data => {
                if (data.success) {
                    // Знаходимо клітинку, де натиснули кнопку
                    const cell = button.closest("td");
    // Оновлюємо текст у клітинці (перед кнопкою)
    cell.childNodes[0].nodeValue = " " + newValue + " ";
                } else {
        alert("Error updating record");
                }
            });
        }

</script>