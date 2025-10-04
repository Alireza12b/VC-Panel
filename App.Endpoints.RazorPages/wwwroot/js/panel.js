
document.addEventListener('DOMContentLoaded', () => {
    const darkModeToggle = document.getElementById('darkModeToggle');
    const body = document.body;
    const savedDarkModePreference = localStorage.getItem('darkModePreference');
    const prefersDarkMode = window.matchMedia('(prefers-color-scheme: dark)').matches;

    darkModeToggle.checked = savedDarkModePreference === 'dark' || (savedDarkModePreference === null && prefersDarkMode);

    function updateDarkMode() {
        const selectedMode = darkModeToggle.checked ? 'dark' : 'light';

        body.classList.toggle('layout-dark', selectedMode === 'dark');
        body.classList.toggle('layout-light', selectedMode === 'light');

        localStorage.setItem('darkModePreference', selectedMode);
    }

    darkModeToggle.addEventListener('change', updateDarkMode);
    updateDarkMode();


});


document.addEventListener('DOMContentLoaded', function () {
    const dollarRadio = document.getElementById('radio-hl1');
    const rialRadio = document.getElementById('radio-hl2');
    const currencySymbol = document.getElementById('currency-symbol');

    function updateCurrencySymbol() {
        if (dollarRadio.checked) {
            currencySymbol.textContent = '$';
        } else if (rialRadio.checked) {
            currencySymbol.textContent = 'ریال';
        }
    }

    dollarRadio.addEventListener('change', updateCurrencySymbol);
    rialRadio.addEventListener('change', updateCurrencySymbol);

    updateCurrencySymbol();
});



document.getElementById('exampleInputEmail1').addEventListener('input', function (e) {
    if (this.value.length > 8) {
        this.value = this.value.slice(0, 8);
    }
});