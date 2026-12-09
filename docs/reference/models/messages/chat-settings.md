<div class="vk-card">

# Объект ChatSettings (Настройки беседы)

Содержит метаданные, аватары, права доступа и настройки групповой беседы в объекте [Conversation](/reference/models/messages/conversation).

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **MembersCount** <br> `int` | Количество участников беседы (`members_count`). |
| **Title** <br> `string` | Название беседы (`title`). |
| **PinnedMessage** <br> [Message](/reference/models/messages/message) | Закрепленное сообщение беседы (`pinned_message`), если есть. |
| **State** <br> `string` | Статус участия текущего пользователя в беседе (`state`: `"in"`, `"left"`, `"kicked"`). |
| **Photo** <br> `Dictionary<string, string>` | Словарь URL-адресов аватара беседы разных размеров (`photo`, например `photo_50`, `photo_100`, `photo_200`). |
| **ActiveIds** <br> `List<long>` | Идентификаторы наиболее активных участников беседы (`active_ids`). |
| **AdminId** <br> `long?` | Идентификатор администратора/создателя беседы (`admin_id`). |
| **OwnerId** <br> `long?` | Идентификатор владельца беседы (`owner_id`). |
| **AdminIds** <br> `List<long>` | Список идентификаторов администраторов беседы (`admin_ids`). |
| **Members** <br> `List<long>` | Список идентификаторов участников беседы (`members`). |
| **Users** <br> `List<long>` | Список идентификаторов пользователей беседы (`users`). |
| **Acl** <br> [ChatSettingsAcl](/reference/models/messages/chat-settings-acl) | Фактические флаги прав доступа текущего пользователя в беседе (`acl`). |
| **Permissions** <br> [ChatSettingsPermissions](/reference/models/messages/chat-settings-permissions) | Настроенные ролевые права доступа в беседе (`permissions`). |
| **IsGroupChannel** <br> `bool` | Является ли беседа каналом сообщества (`is_group_channel`). |
| **IsService** <br> `bool` | Является ли беседа служебной (`is_service`). |
| **IsDisappearing** <br> `bool` | Используются ли в беседе исчезающие сообщения (`is_disappearing`). |
| **Photo50** <br> `string` | URL аватара беседы шириной 50px (`photo_50`). |
| **Photo100** <br> `string` | URL аватара беседы шириной 100px (`photo_100`). |
| **Photo200** <br> `string` | URL аватара беседы шириной 200px (`photo_200`). |
| **AvatarMax** <br> `string` | URL аватара беседы в максимальном разрешении (`avatar_max`). |

</div>
