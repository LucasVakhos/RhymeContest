// RhymeContest logon/register UI patch
// Исправляет тексты XAF-формы входа и добавляет корректную кнопку регистрации после рендера DevExpress Toolbar.
(function () {
    const registerUrl = '/register';

    function setButtonText(button, text) {
        const span = button.querySelector('span');
        if (span) {
            span.textContent = text;
        } else {
            button.textContent = text;
        }
        button.setAttribute('title', text);
        button.setAttribute('data-action-name', text);
    }

    const applyText = () => {
        document.querySelectorAll('label.xaf-static-text, .xaf-static-text').forEach(e => {
            const text = (e.textContent || '').trim();
            if (text === 'Введите имя пользователя и пароль.' || text === 'Введите имя пользователя и пароль') {
                e.textContent = 'Введите логин пользователя и пароль';
            }
        });

        document.querySelectorAll('label').forEach(e => {
            const text = (e.textContent || '').trim();
            if (text === 'Имя пользователя' || text === 'User Name') {
                e.textContent = 'Логин пользователя';
            }
        });

        document.querySelectorAll('input[type="text"]').forEach(e => {
            const label = e.closest('.dxbl-fl-item')?.querySelector('label')?.textContent?.trim();
            const itemName = e.closest('.dxbl-fl-ctrl')?.querySelector('[data-item-name]')?.getAttribute('data-item-name');
            if (label === 'Логин пользователя' || itemName === 'User Name') {
                e.setAttribute('placeholder', 'телефон или е-мэйл');
                e.setAttribute('autocomplete', 'username');
            }
        });

        document.querySelectorAll('button[data-action-name="Войти"], button[data-action-name="Log In"]').forEach(button => {
            setButtonText(button, 'Войти через OK');
        });

        document.querySelectorAll('dxbl-toolbar-item[text="Войти"], dxbl-toolbar-item[text="Log In"]').forEach(item => {
            item.setAttribute('text', 'Войти через OK');
        });

        const toolbarGroup = document.querySelector('.logon-toolbar .dxbl-btn-group');
        if (toolbarGroup && !toolbarGroup.querySelector('[data-rc-register-button="true"]')) {
            const a = document.createElement('a');
            a.href = registerUrl;
            a.setAttribute('data-rc-register-button', 'true');
            a.className = 'dxbl-btn dxbl-btn-secondary dxbl-toolbar-layout-block-item dxbl-toolbar-btn dxbl-toolbar-item xaf-action rc-register-button';
            a.style.marginLeft = '8px';
            a.style.textDecoration = 'none';
            a.innerHTML = '<span>Регистрация</span>';
            toolbarGroup.appendChild(a);
        }

        document.querySelectorAll('[data-rc-register-button="true"], .rc-register-button').forEach(e => {
            e.setAttribute('href', registerUrl);
            e.onclick = function (event) {
                event.preventDefault();
                window.location.href = registerUrl;
            };
            const span = e.querySelector('span');
            if (span) span.textContent = 'Регистрация';
            else e.textContent = 'Регистрация';
        });
    };

    applyText();
    const observer = new MutationObserver(applyText);
    observer.observe(document.documentElement, { childList: true, subtree: true });
})();
