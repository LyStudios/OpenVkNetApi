<div class="vk-card">

# Объект Chat (Групповая беседа)

Представляет собой информацию о многопользовательской беседе в классическом (legacy) формате VK / OpenVK.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Id** <br> `long` | Идентификатор беседы (`id`). |
| **Type** <br> `string` | Тип диалога (`type`, всегда `"chat"`). |
| **Title** <br> `string` | Название беседы (`title`). |
| **AdminId** <br> `long` | Идентификатор создателя (администратора) беседы (`admin_id`). |
| **Users** <br> `List<long>` | Идентификаторы участников беседы (заполняются автоматически из поля `users`, даже если при переданном параметре `fields` сервер вернул объекты профилей). |
| **UserProfiles** <br> `List<User>` | Расширенные профили участников [User](/reference/models/users/user), заполняемые из поля `users`, если в запросе был указан параметр `fields`. |
| **MembersCount** <br> `int` | Количество участников беседы (`members_count`). |
| **PushSettings** <br> [ConversationPushSettings](/reference/models/messages/conversation-push-settings) | Настройки push-уведомлений беседы (`push_settings`). |
| **Photo50** <br> `string` | URL аватара беседы шириной 50px (`photo_50`). |
| **Photo100** <br> `string` | URL аватара беседы шириной 100px (`photo_100`). |
| **Photo200** <br> `string` | URL аватара беседы шириной 200px (`photo_200`). |
| **Left** <br> `int` | Покинул ли текущий пользователь беседу (`left`: `1` — да, `0` — нет). |
| **Kicked** <br> `int` | Был ли текущий пользователь исключен из беседы (`kicked`: `1` — да, `0` — нет). |
| **OwnerId** <br> `long?` | Идентификатор владельца беседы (`owner_id`). |
| **AdminIds** <br> `List<long>` | Список идентификаторов администраторов беседы (`admin_ids`). |
| **Description** <br> `string` | Описание беседы (`description`). |
| **LocalId** <br> `long?` | Локальный идентификатор беседы (`local_id`). |
| **ChatId** <br> `long?` | Устаревший идентификатор беседы (`chat_id`). |
| **AvatarMax** <br> `string` | URL аватара беседы в максимальном разрешении (`avatar_max`). |
| **PhotoId** <br> `long?` | Идентификатор текущей фотографии беседы (`photo_id`). |
| **Members** <br> `List<long>` | Список идентификаторов участников, когда сервер возвращает их в поле `members`. |
| **Acl** <br> [ChatSettingsAcl](/reference/models/messages/chat-settings-acl) | Фактические флаги прав доступа текущего пользователя в беседе (`acl`). |
| **Permissions** <br> [ChatSettingsPermissions](/reference/models/messages/chat-settings-permissions) | Настроенные ролевые права доступа в беседе (`permissions`). |

</div>
