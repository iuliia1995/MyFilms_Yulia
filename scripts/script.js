document.addEventListener("DOMContentLoaded", function () {
    const themeButton = document.getElementById('themeToggle');
    if (!themeButton) {
        console.warn("Кнопка смены темы не найдена");
        return;
    }

    // Загружаем сохранённую тему
    const savedTheme = localStorage.getItem('theme');
    if (savedTheme === 'dark') {
        document.body.classList.add('dark');
        themeButton.textContent = 'Светлая тема';
    } else {
        document.body.classList.remove('dark');
        themeButton.textContent = 'Тёмная тема';
    }

    // Обработчик нажатия
    themeButton.addEventListener('click', function () {
        const isDark = document.body.classList.toggle('dark');
        if (isDark) {
            localStorage.setItem('theme', 'dark');
            themeButton.textContent = 'Светлая тема';
        } else {
            localStorage.setItem('theme', 'light');
            themeButton.textContent = 'Тёмная тема';
        }
    });
});