<div class="vk-card">

# Объект CallsHistory (История звонков)

Представляет данные ответа истории звонков текущего пользователя.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Items** <br> `List<CallItem>` | Список записей звонков ([CallItem](/reference/models/calls/call-item)) (`items`). |
| **Profiles** <br> `List<User>` | Список профилей пользователей ([User](/reference/models/users/user)), связанных со звонками (`profiles`). |
| **Groups** <br> `List<Group>` | Список сообществ ([Group](/reference/models/groups/group)), связанных со звонками (`groups`). |
| **Contacts** <br> `List<User>` | Список пользователей-контактов ([User](/reference/models/users/user)) (`contacts`). |
| **HasMore** <br> `bool` | Признак наличия дополнительных звонков для пагинации (`has_more`). |

</div>
