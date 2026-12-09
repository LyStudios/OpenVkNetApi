<div class="vk-card">

# Объект ExchangeTokenResult (Результат получения токена обмена)

Представляет результат вызова метода `auth.getExchangeToken`.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Token** <br> `string` | Сгенерированный токен обмена (`token`); если не передан на верхнем уровне, автоматически возвращает `CommonToken` первого элемента из `UsersExchangeTokens`. |
| **UsersExchangeTokens** <br> `List<UserExchangeToken>` | Список записей токенов обмена по пользователям ([UserExchangeToken](/reference/models/auth/user-exchange-token)), возвращаемых методом `auth.getExchangeToken` в OpenVK (`users_exchange_tokens`). |

</div>
