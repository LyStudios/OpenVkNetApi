<div class="vk-card">

# Объект MiniAppsCatalog (Каталог мини-приложений)

Представляет результат получения каталога мини-приложений в OpenVK.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Count** <br> `int` | Общее количество приложений в каталоге (`count`). |
| **Items** <br> `List<MiniAppItem>` | Список элементов каталога ([MiniAppItem](/reference/models/apps/mini-app-item)) (`items`). |
| **Apps** <br> `List<MiniAppItem>` | Список мини-приложений ([MiniAppItem](/reference/models/apps/mini-app-item)) (`apps`). |
| **Profiles** <br> `List<User>` | Список профилей пользователей ([User](/reference/models/users/user)), связанных с приложениями (`profiles`). |
| **Groups** <br> `List<Group>` | Список сообществ ([Group](/reference/models/groups/group)), связанных с приложениями (`groups`). |

</div>
