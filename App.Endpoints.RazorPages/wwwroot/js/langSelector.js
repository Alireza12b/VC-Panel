let container = document.getElementById('select-container');
let items = container.getElementsByTagName('ul')[0].getElementsByTagName('li');
let selectedItem = items[0];
var langform = document.getElementById('langForm');
var cultInput = document.getElementById('cultInput');


for (let i = 0; i < items.length; i++) {
    if (i != 0) {
        items[i].addEventListener('click', function (event) {
            let selectedLangCode = event.currentTarget.getAttribute('lang-selection');
            cultInput.value = selectedLangCode;
            langform.submit();
        });
    }
}


hideSelected();

function onSelect(item) {
    showUnselected();
    selectedItem.innerHTML = item.innerHTML;
    selectedItem.setAttribute('lang-selection', item.getAttribute('lang-selection'))
    selectedItem.setAttribute('tooltip', item.getAttribute('tooltip'))
    hideSelected();
    unwrapSelector();
}

function unwrapSelector() {
    container.style.pointerEvents = "none";
    setTimeout(() => container.style.pointerEvents = "auto", 200)
}

function showUnselected() {
    let selectedLangCode = selectedItem.getAttribute('lang-selection')

    for (let i = 1; i < items.length; i++) {
        if (items[i].getAttribute('lang-selection') == selectedLangCode) {
            items[i].style.opacity = '1';
            items[i].style.display = '';
            break;
        }
    }
}

function hideSelected() {
    let selectedLangCode = selectedItem.getAttribute('lang-selection')

    for (let i = 1; i < items.length; i++) {
        if (items[i].getAttribute('lang-selection') == selectedLangCode) {
            items[i].style.opacity = '0';
            setTimeout(() => items[i].style.display = 'none', 200)
            break;
        }
    }
}
