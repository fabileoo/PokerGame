
// Функция для открытия модального окна
function openModal() {
    document.getElementById('gameModal').style.display = 'block';
}

// Функция для закрытия модального окна при клике вне окна
window.onclick = function(event) {
    if (event.target == document.getElementById('gameModal')) {
        document.getElementById('gameModal').style.display = 'none';
    }
}
