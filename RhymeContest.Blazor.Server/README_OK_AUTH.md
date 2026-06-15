# Регистрация/вход через Одноклассники

Добавлен блок OAuth-регистрации через OK:

- `GET /auth/ok/login` — начало входа/регистрации.
- `GET /auth/ok/login?returnUrl=/contests` — вход с возвратом на страницу.
- `GET /auth/ok/callback` — callback для приложения OK.

## Важно про Graph API

Страница `https://apiok.ru/dev/graph_api/` указывает, что Graph API сейчас поддержан только для групп. Для регистрации пользователя в RhymeContest используется рабочая схема OK OAuth + REST-метод `users.getCurrentUser`.

## Настройки

Заполнить в `RhymeContest.Blazor.Server/appsettings.json` или `appsettings.Development.json`:

```json
"OkAuth": {
  "ClientId": "OK_APP_ID",
  "PublicKey": "OK_APPLICATION_KEY",
  "ClientSecret": "OK_APP_SECRET",
  "RedirectUri": "https://localhost:7226/auth/ok/callback",
  "Scope": "VALUABLE_ACCESS;GET_EMAIL"
}
```

В кабинете приложения OK этот же адрес нужно указать как redirect/callback URL.

## Что создаётся

Если пользователь OK входит впервые:

1. По `uid` ищется внешний логин `OK.ru`.
2. Если его нет — создаётся `ApplicationUser`.
3. Создаётся `ApplicationUserLoginInfo` с `LoginProviderName = "Odnoklassniki"` и `ProviderUserKey = uid`.
4. Если есть роль `Reader` или `Reader (Judge)`, она назначается новому пользователю.
5. Пользователь сразу авторизуется через XAF `SignInManager.SignIn(user)`.

## Доработка регистрации

Добавлена публичная страница регистрации:

- `/register`
- `/registration`

На главной странице добавлена кнопка перехода на форму регистрации.
На форме регистрации добавлена кнопка:

- `Зарегистрироваться с помощью OK.ru`

После успешного OAuth callback:

1. Если пользователь OK.ru ещё не привязан, создаётся новый `ApplicationUser`.
2. Создаётся `ApplicationUserLoginInfo` для провайдера `OK.ru`.
3. Пользователю назначается стартовая XAF-роль `Читатель` / `Reader`.
4. Пользователю назначается роль сайта `Читатель` / `SystemRole.Reader`.
5. Выполняется автоматический вход через `SignInManager.SignIn(user)`.

`RhymeContest.Win` этим изменением не затрагивался.
