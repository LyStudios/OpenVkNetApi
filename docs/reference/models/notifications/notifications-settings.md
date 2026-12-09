<div class="vk-card">

# Объект NotificationsSettings (Настройки уведомлений)

Представляет настройки уведомлений и подписки пользователя на уведомления в OpenVK.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Apps** <br> `List<JToken>` | Список приложений, для которых настроены уведомления (`apps`). |
| **Groups** <br> `List<Group>` | Список сообществ ([Group](/reference/models/groups/group)), для которых включены уведомления (`groups`). |
| **Photos** <br> `List<Photo>` | Список фотографий ([Photo](/reference/models/photos/photo)), для которых включены уведомления (`photos`). |
| **Profiles** <br> `List<User>` | Список профилей пользователей ([User](/reference/models/users/user)), для которых включены уведомления (`profiles`). |
| **Items** <br> `JObject` | Дополнительный объект настроек уведомлений по категориям (`items`). |

</div>
