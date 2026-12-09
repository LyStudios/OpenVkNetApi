<div class="vk-card">

# Объект ExchangeTokenInfo (Информация о токене обмена)

Представляет информацию о токене обмена аккаунта для мультиаккаунтной авторизации (`auth.getExchangeTokensInfo`).

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **NotificationCounter** <br> `int` | Счётчик уведомлений для аккаунта (`notification_counter`). |
| **Profile** <br> [`User`](/reference/models/users/user) | Информация о профиле пользователя (`profile`). |
| **Error** <br> `JToken` | Объект ошибки, связанной с данным токеном обмена, если имеется (`error`). |
| **Tier** <br> `int` | Уровень (tier) токена, возвращаемый методом `auth.getExchangeTokensInfo` (`tier`). |

</div>
