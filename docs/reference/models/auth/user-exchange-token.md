<div class="vk-card">

# Объект UserExchangeToken (Токен обмена пользователя)

Представляет отдельную запись токена обмена пользователя, возвращаемую методом `auth.getExchangeToken`.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **UserId** <br> `long` | Идентификатор пользователя, связанного с токеном обмена (`user_id`). |
| **CommonToken** <br> `string` | Строка общего токена обмена (`common_token`). |
| **TierTokens** <br> `JToken` | Необязательные данные токенов по уровням (tier), возвращаемые сервером (`tier_tokens`). |

</div>
